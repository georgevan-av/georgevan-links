// Infinite Worlds - Gerenciador de fase: objetivos, estrelas, recompensas, respawn.
// Estrelas: 1 = terminou | 2 = terminou + 2 objetivos secundários | 3 = tudo.
// Em chefes: 3 = sem levar dano, 2 = até 3 hits, 1 = venceu.
using UnityEngine;
using InfiniteWorlds.Combat;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Pets;
using InfiniteWorlds.Player;
using InfiniteWorlds.Progression;
using InfiniteWorlds.Save;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.Levels
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager I { get; private set; }

        public LevelDef Def { get; private set; }
        public int CoinsCollected { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public bool SecretChestFound { get; private set; }
        public int PlayerHitsTaken { get; private set; }
        public bool Completed { get; private set; }
        public BossBase Boss { get; private set; }

        GameObject _player;
        PlayerController _playerController;
        Health _playerHealth;
        LevelHUD _hud;

        /// <summary>Monta a fase inteira (chamado pelo GameBootstrap ao carregar a cena).</summary>
        public static LevelManager Launch(LevelDef def)
        {
            var go = new GameObject("[LevelManager]");
            var lm = go.AddComponent<LevelManager>();
            lm.Def = def;
            I = lm;
            lm.BuildLevel();
            return lm;
        }

        void BuildLevel()
        {
            PetPerks.Recompute();

            LevelBuilder.BuildResult built = Def.isBoss
                ? LevelBuilder.BuildBossArena(Def)
                : LevelBuilder.Build(Def);

            _player = PlayerFactory.Create(built.playerStart);
            _playerController = _player.GetComponent<PlayerController>();
            _playerHealth = _player.GetComponent<Health>();
            _playerHealth.OnDamaged += (dmg, hp) => { if (dmg > 0) PlayerHitsTaken++; };
            _playerHealth.OnDeath += OnPlayerDeath;

            if (Def.isBoss)
            {
                Boss = FindObjectOfType<BossBase>();
                if (Boss != null) Boss.OnDefeated += b => CompleteLevel();
            }

            _hud = LevelHUD.Create(this);

            GameEvents.EnemyDefeated += OnEnemyDefeatedEvent;
        }

        void OnDestroy()
        {
            GameEvents.EnemyDefeated -= OnEnemyDefeatedEvent;
            if (I == this) I = null;
        }

        void OnEnemyDefeatedEvent() => EnemiesDefeated++;

        void Update()
        {
            // Caiu no vazio → volta ao último chão pisado (custa 1 coração)
            if (_player != null && _player.transform.position.y < -15f)
                Respawn(loseHeart: true);
        }

        // ---------- Callbacks de gameplay ----------

        public void OnCoinCollected(int value)
        {
            float mult = PetPerks.CoinMultiplier;
            if (Def.biome == Biome.Gelo) mult *= PetPerks.IceCoinMultiplier;
            int final = Mathf.Max(1, Mathf.RoundToInt(value * mult));
            CoinsCollected += final;
            CurrencyManager.AddCoins(final);
        }

        public void OnChestOpened(bool secret)
        {
            if (secret) SecretChestFound = true;
        }

        public void OnPortalReached()
        {
            if (!Completed && !Def.isBoss) CompleteLevel();
        }

        void OnPlayerDeath()
        {
            // Sem punição pesada (jogo casual): renasce no início com vida cheia
            _playerHealth.ResetHP();
            Respawn(loseHeart: false);
        }

        void Respawn(bool loseHeart)
        {
            if (_playerController == null) return;
            if (loseHeart && _playerHealth != null) _playerHealth.Damage(1);
            Vector3 safe = _playerController.lastGroundedPosition + Vector3.up * 1.5f;
            _playerController.TeleportTo(safe);
        }

        // ---------- Conclusão ----------

        int CountSecondaries()
        {
            int done = 0;
            if (CoinsCollected >= Def.targetCoins) done++;
            if (SecretChestFound) done++;
            if (EnemiesDefeated >= Def.enemiesToDefeat) done++;
            return done;
        }

        public int ComputeStars()
        {
            if (Def.isBoss)
                return PlayerHitsTaken == 0 ? 3 : PlayerHitsTaken <= 3 ? 2 : 1;
            int sec = CountSecondaries();
            return sec >= 3 ? 3 : sec >= 2 ? 2 : 1;
        }

        void CompleteLevel()
        {
            if (Completed) return;
            Completed = true;
            Sfx.Win();

            int stars = ComputeStars();
            var d = SaveSystem.Data;
            var progress = d.GetOrCreateLevel(Def.id);
            bool firstTime = !progress.completed;
            progress.completed = true;
            progress.stars = Mathf.Max(progress.stars, stars);
            progress.bestCoins = Mathf.Max(progress.bestCoins, CoinsCollected);

            // Recompensas
            int bonusCoins = Def.rewardCoins + stars * 25;
            if (!firstTime) bonusCoins /= 2; // replay dá metade do bônus
            CurrencyManager.AddCoins(bonusCoins);

            int xp = Mathf.RoundToInt(Def.rewardXP * PetPerks.XpMultiplier);
            ProgressionSystem.AddAccountXP(xp);
            ProgressionSystem.AddCharacterXP(xp / 2);
            PetSystem.AddPetXP(20 + stars * 5);
            SeasonPassSystem.AddSeasonXP(50 + stars * 10);

            // Chefes dão cristais na primeira vitória (recompensa especial)
            int bonusCrystals = 0;
            if (Def.isBoss && firstTime)
            {
                bonusCrystals = 25;
                CurrencyManager.AddCrystals(bonusCrystals);
            }

            GameEvents.RaiseLevelCompleted(Def.id, stars);
            SaveSystem.SaveNow();

            // Congela o jogador e mostra os resultados
            if (_playerController != null) _playerController.InputEnabled = false;
            LevelResultsUI.Show(this, stars, bonusCoins, xp, bonusCrystals, firstTime);
        }
    }
}
