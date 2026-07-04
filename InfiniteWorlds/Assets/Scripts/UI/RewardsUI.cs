// Infinite Worlds - Tela de recompensas: diária (ciclo de 7 dias) + conquistas.
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Progression;

namespace InfiniteWorlds.UI
{
    public static class RewardsUI
    {
        public static void Show(Transform canvas)
        {
            var content = OverlayUI.Create(canvas, "RECOMPENSAS");

            // ----- Recompensa diária -----
            UIFactory.Label(content, "RECOMPENSA DIÁRIA", 30, Palette.Gold,
                new Vector2(0, 0.9f), new Vector2(1, 1), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            int today = DailyRewardSystem.CurrentCycleDay();
            for (int i = 0; i < 7; i++)
            {
                var (coins, crystals) = DailyRewardSystem.Cycle[i];
                bool isToday = i == today && DailyRewardSystem.CanClaim();
                Color c = isToday ? Palette.Play : i < today ? new Color(0.2f, 0.25f, 0.4f, 1f) : Palette.UICard;

                float xMin = 0.02f + i * 0.14f;
                var day = UIFactory.Panel(content, new Vector2(xMin, 0.62f), new Vector2(xMin + 0.13f, 0.88f), c);
                string txt = $"DIA {i + 1}\n{coins} moedas" + (crystals > 0 ? $"\n{crystals} cristais" : "");
                UIFactory.Label(day, txt, 22, Color.white, Vector2.zero, Vector2.one);
            }

            if (DailyRewardSystem.CanClaim())
            {
                UIFactory.ButtonRect(content, "RESGATAR RECOMPENSA DE HOJE",
                    new Vector2(0.25f, 0.5f), new Vector2(0.75f, 0.6f), Palette.Play, () =>
                    {
                        var (coins, crystals) = DailyRewardSystem.Claim();
                        Toast.Show($"Você ganhou {coins} moedas" + (crystals > 0 ? $" e {crystals} cristais!" : "!"));
                        Object.Destroy(content.parent.parent.gameObject);
                        Show(canvas);
                    }, 24);
            }
            else
            {
                UIFactory.Label(content, "Você já resgatou hoje. Volte amanhã!", 24, Palette.TextDim,
                    new Vector2(0, 0.5f), new Vector2(1, 0.6f));
            }

            // ----- Conquistas -----
            UIFactory.Label(content, "CONQUISTAS", 30, Palette.UIAccent,
                new Vector2(0, 0.42f), new Vector2(1, 0.5f), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            var list = UIFactory.ScrollList(content, new Vector2(0, 0), new Vector2(1, 0.42f), 70);
            foreach (var a in AchievementSystem.All)
            {
                bool unlocked = AchievementSystem.IsUnlocked(a.id);
                var item = UIFactory.ListItem(list, 70, unlocked ? Palette.UICard : new Color(0.12f, 0.15f, 0.28f, 1f));
                UIFactory.Label(item, (unlocked ? "[OK] " : "[Bloqueado] ") + a.title, 24, Color.white,
                    new Vector2(0.02f, 0.5f), new Vector2(0.7f, 1f), TextAnchor.MiddleLeft);
                UIFactory.Label(item, a.description, 20, Palette.TextDim,
                    new Vector2(0.02f, 0f), new Vector2(0.7f, 0.5f), TextAnchor.MiddleLeft);
                UIFactory.Label(item, $"+{a.rewardCrystals} cristais", 22, Palette.Crystal,
                    new Vector2(0.72f, 0f), new Vector2(1f, 1f));
            }
        }
    }
}
