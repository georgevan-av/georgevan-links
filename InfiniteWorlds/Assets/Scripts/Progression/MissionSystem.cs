// Infinite Worlds - Missões diárias.
// Progresso rastreado via GameEvents; recompensas em moedas/cristais.
using System;
using System.Collections.Generic;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Progression
{
    public class MissionDef
    {
        public string id;
        public string description;
        public MissionType type;
        public int target;
        public int rewardCoins;
        public int rewardCrystals;
    }

    public static class MissionSystem
    {
        public static readonly List<MissionDef> Daily = new List<MissionDef>
        {
            new MissionDef { id = "moedas_150",  description = "Colete 150 moedas",      type = MissionType.ColetarMoedas,   target = 150, rewardCoins = 100, rewardCrystals = 0 },
            new MissionDef { id = "inimigos_10", description = "Derrote 10 inimigos",    type = MissionType.DerrotarInimigos, target = 10,  rewardCoins = 80,  rewardCrystals = 2 },
            new MissionDef { id = "fases_2",     description = "Complete 2 fases",       type = MissionType.CompletarFases,   target = 2,   rewardCoins = 120, rewardCrystals = 3 },
            new MissionDef { id = "baus_2",      description = "Abra 2 baús",            type = MissionType.AbrirBaus,        target = 2,   rewardCoins = 60,  rewardCrystals = 2 },
        };

        static bool _initialized;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            EnsureToday();
            GameEvents.CoinsCollected += q => Progress(MissionType.ColetarMoedas, q);
            GameEvents.EnemyDefeated += () => Progress(MissionType.DerrotarInimigos, 1);
            GameEvents.LevelCompleted += (id, stars) => Progress(MissionType.CompletarFases, 1);
            GameEvents.ChestOpened += () => Progress(MissionType.AbrirBaus, 1);
        }

        /// <summary>Reinicia as missões quando muda o dia.</summary>
        public static void EnsureToday()
        {
            var d = SaveSystem.Data;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (d.missionDate != today)
            {
                d.missionDate = today;
                d.missions.Clear();
                foreach (var m in Daily)
                    d.missions.Add(new MissionSave { id = m.id });
            }
        }

        static void Progress(MissionType type, int amount)
        {
            EnsureToday();
            var d = SaveSystem.Data;
            foreach (var def in Daily)
            {
                if (def.type != type) continue;
                var save = d.missions.Find(m => m.id == def.id);
                if (save == null || save.claimed || save.progress >= def.target) continue;
                save.progress = Math.Min(def.target, save.progress + amount);
                GameEvents.RaiseMissionsChanged();
            }
        }

        public static MissionSave GetSave(string id) => SaveSystem.Data.missions.Find(m => m.id == id);

        public static bool CanClaim(MissionDef def)
        {
            var s = GetSave(def.id);
            return s != null && !s.claimed && s.progress >= def.target;
        }

        public static bool Claim(MissionDef def)
        {
            if (!CanClaim(def)) return false;
            GetSave(def.id).claimed = true;
            CurrencyManager.AddCoins(def.rewardCoins);
            CurrencyManager.AddCrystals(def.rewardCrystals);
            SeasonPassSystem.AddSeasonXP(25);
            SaveSystem.SaveNow();
            GameEvents.RaiseMissionsChanged();
            return true;
        }

        /// <summary>Existe missão pronta para resgatar? (usado para o "!" no menu)</summary>
        public static bool HasClaimable()
        {
            foreach (var def in Daily) if (CanClaim(def)) return true;
            return false;
        }
    }
}
