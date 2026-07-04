// Infinite Worlds - Tela de resultados da fase (estrelas + recompensas).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Levels;
using InfiniteWorlds.Multiplayer;

namespace InfiniteWorlds.UI
{
    public static class LevelResultsUI
    {
        public static void Show(LevelManager lm, int stars, int bonusCoins, int xp, int crystals, bool firstTime)
        {
            var canvas = UIFactory.CreateCanvas("ResultsCanvas", sortOrder: 60);

            // Fundo escurecido
            UIFactory.Panel(canvas.transform, Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.7f));

            var panel = UIFactory.Panel(canvas.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Palette.UIPanel);
            panel.sizeDelta = new Vector2(680, 620);

            UIFactory.Label(panel, "FASE CONCLUÍDA!", 44, Palette.Gold,
                new Vector2(0, 0.86f), new Vector2(1, 1), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            UIFactory.Label(panel, lm.Def.displayName, 28, Palette.TextDim,
                new Vector2(0, 0.78f), new Vector2(1, 0.86f));

            // Estrelas grandes
            string starsTxt = "";
            for (int i = 0; i < 3; i++) starsTxt += i < stars ? "★ " : "☆ ";
            UIFactory.Label(panel, starsTxt, 72, Palette.Gold,
                new Vector2(0, 0.60f), new Vector2(1, 0.78f));

            // Recompensas
            string rewards =
                $"Moedas coletadas: {lm.CoinsCollected}\n" +
                $"Bônus de conclusão: +{bonusCoins} moedas\n" +
                $"XP ganho: +{xp}\n";
            if (crystals > 0) rewards += $"Recompensa do chefe: +{crystals} cristais\n";
            if (firstTime) rewards += "Primeira vez! Recompensa completa!";
            UIFactory.Label(panel, rewards, 26, Color.white,
                new Vector2(0.08f, 0.28f), new Vector2(0.92f, 0.58f), TextAnchor.UpperLeft);

            // Botões
            UIFactory.ButtonRect(panel, "JOGAR DE NOVO", new Vector2(0.06f, 0.06f), new Vector2(0.48f, 0.20f),
                Palette.UIAccent, () => LobbyManager.StartLevel(lm.Def), 26);
            UIFactory.ButtonRect(panel, "VOLTAR AO HUB", new Vector2(0.52f, 0.06f), new Vector2(0.94f, 0.20f),
                Palette.Play, () => LobbyManager.ReturnToHub(), 26);
        }
    }
}
