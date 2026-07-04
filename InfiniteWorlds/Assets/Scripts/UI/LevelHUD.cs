// Infinite Worlds - HUD dentro das fases: objetivos, corações, barra do chefe, pausa e controles mobile.
using UnityEngine;
using UnityEngine.UI;
using InfiniteWorlds.Combat;
using InfiniteWorlds.Core;
using InfiniteWorlds.Levels;
using InfiniteWorlds.Multiplayer;
using InfiniteWorlds.Player;

namespace InfiniteWorlds.UI
{
    public class LevelHUD : MonoBehaviour
    {
        LevelManager _lm;
        Text _objectives;
        Text _hearts;
        RectTransform _bossBarFill;
        Text _bossName;
        Health _playerHealth;
        float _bossBarWidth;

        public static LevelHUD Create(LevelManager lm)
        {
            var canvas = UIFactory.CreateCanvas("LevelHUD", sortOrder: 10);
            var hud = canvas.gameObject.AddComponent<LevelHUD>();
            hud._lm = lm;
            hud.Build();
            return hud;
        }

        void Build()
        {
            // Objetivos (canto superior esquerdo)
            var panel = UIFactory.Panel(transform, new Vector2(0, 1), new Vector2(0, 1),
                new Color(0, 0, 0, 0.45f));
            panel.sizeDelta = new Vector2(430, 170);
            panel.pivot = new Vector2(0, 1);
            panel.anchoredPosition = new Vector2(16, -16);
            _objectives = UIFactory.Label(panel, "", 24, Color.white,
                Vector2.zero, Vector2.one, TextAnchor.UpperLeft, new Vector2(14, 10), new Vector2(-14, -10));

            // Corações (embaixo dos objetivos)
            _hearts = UIFactory.Label(transform, "", 34, Palette.Danger,
                new Vector2(0, 1), new Vector2(0, 1), TextAnchor.UpperLeft);
            var heartsRt = _hearts.rectTransform;
            heartsRt.sizeDelta = new Vector2(400, 50);
            heartsRt.pivot = new Vector2(0, 1);
            heartsRt.anchoredPosition = new Vector2(20, -196);

            // Botão de pausa/sair (canto superior direito)
            var exitBtn = UIFactory.ButtonRect(transform, "SAIR", new Vector2(1, 1), new Vector2(1, 1),
                Palette.Danger, () => LobbyManager.ReturnToHub(), 24);
            var exitRt = (RectTransform)exitBtn.transform;
            exitRt.sizeDelta = new Vector2(120, 56);
            exitRt.pivot = new Vector2(1, 1);
            exitRt.anchoredPosition = new Vector2(-16, -16);

            // Emotes rápidos (para o social/multiplayer)
            for (int i = 0; i < EmoteController.Emotes.Length; i++)
            {
                string emote = EmoteController.Emotes[i];
                var eBtn = UIFactory.ButtonRect(transform, emote, new Vector2(1, 1), new Vector2(1, 1),
                    Palette.UICard, () => NetworkHub.Service.SendEmote(emote), 20);
                var eRt = (RectTransform)eBtn.transform;
                eRt.sizeDelta = new Vector2(80, 46);
                eRt.pivot = new Vector2(1, 1);
                eRt.anchoredPosition = new Vector2(-16 - (i * 88), -84);
            }

            // Barra do chefe (topo central) — só em fases de chefe
            if (_lm.Def.isBoss)
            {
                var bossPanel = UIFactory.Panel(transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                    new Color(0, 0, 0, 0.55f));
                bossPanel.sizeDelta = new Vector2(700, 84);
                bossPanel.pivot = new Vector2(0.5f, 1);
                bossPanel.anchoredPosition = new Vector2(0, -14);

                _bossName = UIFactory.Label(bossPanel, "", 26, Color.white,
                    new Vector2(0, 0.5f), new Vector2(1, 1));

                var barBg = UIFactory.Panel(bossPanel, new Vector2(0, 0), new Vector2(1, 0.5f),
                    new Color(0.2f, 0.05f, 0.05f, 1f), new Vector2(14, 8), new Vector2(-14, -4));
                _bossBarFill = UIFactory.Panel(barBg, Vector2.zero, Vector2.one, Palette.Danger);
                _bossBarWidth = 0f; // preenchido via anchors
            }

            // Controles mobile por cima de tudo
            MobileControlsUI.CreateIfNeeded(transform);

            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) _playerHealth = player.GetComponent<Health>();
        }

        void Update()
        {
            var d = _lm.Def;
            if (d.isBoss)
            {
                var boss = _lm.Boss;
                if (boss != null && _bossName != null)
                {
                    _bossName.text = boss.displayName + (boss.Enraged ? "  (FÚRIA!)" : "");
                    float pct = boss.maxHP > 0 ? (float)boss.Current / boss.maxHP : 0f;
                    _bossBarFill.anchorMax = new Vector2(Mathf.Clamp01(pct), 1f);
                    _bossBarFill.offsetMin = Vector2.zero;
                    _bossBarFill.offsetMax = Vector2.zero;
                }
                _objectives.text = "OBJETIVO\n• Derrote o chefe!\n• Bônus: não leve dano (3 estrelas)";
            }
            else
            {
                _objectives.text =
                    "OBJETIVOS\n" +
                    $"• Chegue ao portal final\n" +
                    Check(_lm.CoinsCollected >= d.targetCoins) + $" Moedas: {_lm.CoinsCollected}/{d.targetCoins}\n" +
                    Check(_lm.SecretChestFound) + " Baú secreto\n" +
                    Check(_lm.EnemiesDefeated >= d.enemiesToDefeat) + $" Inimigos: {_lm.EnemiesDefeated}/{d.enemiesToDefeat}";
            }

            if (_playerHealth != null)
            {
                string hearts = "";
                for (int i = 0; i < _playerHealth.maxHP; i++)
                    hearts += i < _playerHealth.Current ? "♥ " : "♡ ";
                _hearts.text = hearts;
            }
        }

        static string Check(bool done) => done ? "✓" : "•";
    }
}
