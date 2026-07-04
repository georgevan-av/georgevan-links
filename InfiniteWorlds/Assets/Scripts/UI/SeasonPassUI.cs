// Infinite Worlds - Tela do Passe de Temporada (trilha gratuita no MVP).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Progression;

namespace InfiniteWorlds.UI
{
    public static class SeasonPassUI
    {
        public static void Show(Transform canvas)
        {
            var content = OverlayUI.Create(canvas, SeasonPassSystem.SeasonName.ToUpper());

            int tier = SeasonPassSystem.CurrentTier;
            int xpIntoTier = SeasonPassSystem.SeasonXP - tier * SeasonPassSystem.XPPerTier;

            UIFactory.Label(content,
                $"Nível do passe: {tier}/{SeasonPassSystem.TierCount}   •   " +
                $"XP: {xpIntoTier}/{SeasonPassSystem.XPPerTier}   •   " +
                "Ganhe XP completando fases e missões!",
                24, Palette.TextDim, new Vector2(0, 0.92f), new Vector2(1, 1));

            var list = UIFactory.ScrollList(content, new Vector2(0, 0), new Vector2(1, 0.9f), 80);

            foreach (var reward in SeasonPassSystem.Rewards)
            {
                var item = UIFactory.ListItem(list, 80, reward.tier <= tier ? Palette.UICard : new Color(0.12f, 0.15f, 0.28f, 1f));

                UIFactory.Label(item, $"NÍVEL {reward.tier}", 26, reward.tier <= tier ? Palette.UIAccent : Palette.TextDim,
                    new Vector2(0.02f, 0), new Vector2(0.2f, 1), TextAnchor.MiddleLeft, style: FontStyle.Bold);
                UIFactory.Label(item, reward.description, 26, Color.white,
                    new Vector2(0.22f, 0), new Vector2(0.7f, 1), TextAnchor.MiddleLeft);

                if (SeasonPassSystem.IsClaimed(reward.tier))
                {
                    UIFactory.Label(item, "RESGATADO ✓", 22, Palette.Play,
                        new Vector2(0.78f, 0), new Vector2(1, 1));
                }
                else if (SeasonPassSystem.CanClaim(reward.tier))
                {
                    int t = reward.tier;
                    UIFactory.ButtonRect(item, "RESGATAR",
                        new Vector2(0.78f, 0.15f), new Vector2(0.98f, 0.85f), Palette.Play, () =>
                        {
                            if (SeasonPassSystem.Claim(t))
                            {
                                Toast.Show("Recompensa do passe resgatada!");
                                Object.Destroy(content.parent.parent.gameObject);
                                Show(canvas);
                            }
                        }, 20);
                }
                else
                {
                    UIFactory.Label(item, "BLOQUEADO", 22, Palette.TextDim,
                        new Vector2(0.78f, 0), new Vector2(1, 1));
                }
            }
        }
    }
}
