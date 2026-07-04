// Infinite Worlds - Tela de configurações: volumes, qualidade, controles e apagar save.
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.UI
{
    public static class SettingsUI
    {
        public static void Show(Transform canvas)
        {
            var content = OverlayUI.Create(canvas, "CONFIGURAÇÕES");
            var d = SaveSystem.Data;

            // Volume de efeitos
            UIFactory.Label(content, "Volume de efeitos", 26, Color.white,
                new Vector2(0.05f, 0.86f), new Vector2(0.45f, 0.94f), TextAnchor.MiddleLeft);
            UIFactory.SliderBar(content, new Vector2(0.5f, 0.87f), new Vector2(0.95f, 0.93f),
                d.sfxVolume, v => { d.sfxVolume = v; });

            // Volume de música (reservado — música entra na próxima versão)
            UIFactory.Label(content, "Volume de música", 26, Color.white,
                new Vector2(0.05f, 0.74f), new Vector2(0.45f, 0.82f), TextAnchor.MiddleLeft);
            UIFactory.SliderBar(content, new Vector2(0.5f, 0.75f), new Vector2(0.95f, 0.81f),
                d.musicVolume, v => { d.musicVolume = v; });

            // Qualidade gráfica
            UIFactory.Label(content, "Qualidade gráfica", 26, Color.white,
                new Vector2(0.05f, 0.60f), new Vector2(0.45f, 0.68f), TextAnchor.MiddleLeft);
            string[] names = { "BAIXA", "MÉDIA", "ALTA" };
            for (int i = 0; i < 3; i++)
            {
                int q = i;
                Color c = d.qualityLevel == i ? Palette.UIAccent : Palette.UICard;
                UIFactory.ButtonRect(content, names[i],
                    new Vector2(0.5f + i * 0.155f, 0.60f), new Vector2(0.64f + i * 0.155f, 0.68f), c, () =>
                    {
                        d.qualityLevel = q;
                        // Mapeia para os níveis de qualidade do Unity (proporcional)
                        int uq = Mathf.RoundToInt(q * (QualitySettings.names.Length - 1) / 2f);
                        QualitySettings.SetQualityLevel(uq, true);
                        SaveSystem.SaveNow();
                        Toast.Show("Qualidade: " + names[q]);
                    }, 22);
            }

            // Forçar controles de toque (para testar no PC)
            UIFactory.Label(content, "Controles de toque no PC", 26, Color.white,
                new Vector2(0.05f, 0.46f), new Vector2(0.45f, 0.54f), TextAnchor.MiddleLeft);
            UIFactory.ButtonRect(content, d.forceMobileControls ? "ATIVADO" : "DESATIVADO",
                new Vector2(0.5f, 0.46f), new Vector2(0.75f, 0.54f),
                d.forceMobileControls ? Palette.Play : Palette.UICard, () =>
                {
                    d.forceMobileControls = !d.forceMobileControls;
                    SaveSystem.SaveNow();
                    Toast.Show("Controles de toque: " + (d.forceMobileControls ? "ativados" : "desativados"));
                }, 22);

            // Como jogar
            UIFactory.Label(content,
                "PC: WASD move • Espaço pula (2x = pulo duplo) • Shift corre\n" +
                "Botão direito do mouse gira a câmera • Clique esquerdo ataca • E interage • Q habilidade",
                20, Palette.TextDim, new Vector2(0.05f, 0.26f), new Vector2(0.95f, 0.42f), TextAnchor.UpperLeft);

            // Apagar save (com confirmação)
            UIFactory.ButtonRect(content, "APAGAR TODO O PROGRESSO",
                new Vector2(0.25f, 0.05f), new Vector2(0.75f, 0.14f), Palette.Danger, () =>
                {
                    UIFactory.ButtonRect(content, "TEM CERTEZA? TOQUE PARA CONFIRMAR",
                        new Vector2(0.15f, 0.16f), new Vector2(0.85f, 0.24f),
                        new Color(0.6f, 0.1f, 0.1f, 1f), () =>
                        {
                            SaveSystem.DeleteSave();
                            SceneLoader.Load(SceneLoader.Boot);
                        }, 22);
                }, 24);
        }
    }
}
