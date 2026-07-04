// Infinite Worlds - Helper para telas sobrepostas (loja, missões, passe, etc.).
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.UI
{
    public static class OverlayUI
    {
        /// <summary>Cria um overlay em tela cheia com título e botão fechar. Retorna a área de conteúdo.</summary>
        public static RectTransform Create(Transform canvas, string title)
        {
            var overlay = UIFactory.Panel(canvas, Vector2.zero, Vector2.one,
                new Color(0f, 0f, 0f, 0.75f), name: "Overlay_" + title);

            var panel = UIFactory.Panel(overlay, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Palette.UIPanel);
            panel.sizeDelta = new Vector2(1100, 800);

            UIFactory.Label(panel, title, 40, Palette.TextMain,
                new Vector2(0, 0.9f), new Vector2(1, 1), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            var close = UIFactory.ButtonRect(panel, "X", new Vector2(1, 1), new Vector2(1, 1),
                Palette.Danger, () => Object.Destroy(overlay.gameObject), 30);
            var closeRt = (RectTransform)close.transform;
            closeRt.sizeDelta = new Vector2(60, 60);
            closeRt.pivot = new Vector2(1, 1);
            closeRt.anchoredPosition = new Vector2(-10, -10);

            var content = UIFactory.Panel(panel, new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.88f),
                new Color(0, 0, 0, 0f), name: "Content");
            return content;
        }
    }
}
