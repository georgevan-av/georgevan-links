// Infinite Worlds - Tela de missões diárias.
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Progression;

namespace InfiniteWorlds.UI
{
    public static class MissionsUI
    {
        public static void Show(Transform canvas)
        {
            MissionSystem.EnsureToday();
            var content = OverlayUI.Create(canvas, "MISSÕES DIÁRIAS");
            var list = UIFactory.ScrollList(content, Vector2.zero, Vector2.one, 110);

            foreach (var def in MissionSystem.Daily)
            {
                var save = MissionSystem.GetSave(def.id);
                int progress = save?.progress ?? 0;
                bool claimed = save?.claimed ?? false;

                var item = UIFactory.ListItem(list, 110, Palette.UICard);

                UIFactory.Label(item, def.description, 28, Color.white,
                    new Vector2(0.02f, 0.5f), new Vector2(0.6f, 1f), TextAnchor.MiddleLeft);
                UIFactory.Label(item, $"Progresso: {progress}/{def.target}", 24, Palette.TextDim,
                    new Vector2(0.02f, 0f), new Vector2(0.6f, 0.5f), TextAnchor.MiddleLeft);

                string rewardTxt = $"+{def.rewardCoins} moedas" +
                    (def.rewardCrystals > 0 ? $"  +{def.rewardCrystals} cristais" : "");
                UIFactory.Label(item, rewardTxt, 22, Palette.Gold,
                    new Vector2(0.6f, 0.5f), new Vector2(0.85f, 1f), TextAnchor.MiddleLeft);

                if (claimed)
                {
                    UIFactory.Label(item, "RESGATADO ✓", 24, Palette.Play,
                        new Vector2(0.85f, 0f), new Vector2(1f, 1f));
                }
                else if (MissionSystem.CanClaim(def))
                {
                    var captured = def;
                    UIFactory.ButtonRect(item, "RESGATAR",
                        new Vector2(0.85f, 0.2f), new Vector2(0.99f, 0.8f), Palette.Play, () =>
                        {
                            if (MissionSystem.Claim(captured))
                            {
                                Toast.Show("Recompensa resgatada!");
                                // Reabre para atualizar
                                Object.Destroy(content.parent.parent.gameObject);
                                Show(canvas);
                            }
                        }, 22);
                }
                else
                {
                    UIFactory.Label(item, "EM ANDAMENTO", 22, Palette.TextDim,
                        new Vector2(0.85f, 0f), new Vector2(1f, 1f));
                }
            }
        }
    }
}
