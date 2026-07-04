// Infinite Worlds - Tela de seleção de mundos e fases (cards por bioma).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Levels;
using InfiniteWorlds.Multiplayer;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.UI
{
    public class WorldSelectUI : MonoBehaviour
    {
        /// <summary>Bioma pré-selecionado ao abrir (definido pelos cards do menu).</summary>
        public static Biome SelectedBiome = Biome.Floresta;

        Canvas _canvas;

        public static WorldSelectUI Create()
        {
            var go = new GameObject("[WorldSelect]");
            var ui = go.AddComponent<WorldSelectUI>();
            ui.Build();
            return ui;
        }

        void Build()
        {
            var cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Palette.BiomeDark(SelectedBiome) * 0.5f;
            }

            _canvas = UIFactory.CreateCanvas("WorldSelectCanvas");
            TopBarUI.Create(_canvas.transform);

            UIFactory.Label(_canvas.transform, "ESCOLHA SUA AVENTURA", 42, Color.white,
                new Vector2(0, 0.86f), new Vector2(1, 0.93f), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            // Abas de bioma
            BuildBiomeTab(Biome.Floresta, 0.16f);
            BuildBiomeTab(Biome.Deserto, 0.42f);
            BuildBiomeTab(Biome.Gelo, 0.68f);

            // Cards das fases do bioma selecionado
            var levels = LevelDatabase.ByBiome(SelectedBiome);
            for (int i = 0; i < levels.Count; i++)
                BuildLevelCard(levels[i], i);

            // Voltar
            UIFactory.ButtonRect(_canvas.transform, "← VOLTAR", new Vector2(0, 1), new Vector2(0, 1),
                Palette.UICard, () => SceneLoader.Load(SceneLoader.MainMenu), 24)
                .GetComponent<RectTransform>().Set(new Vector2(0, 1), new Vector2(160, 56), new Vector2(16, -90));
        }

        void BuildBiomeTab(Biome biome, float xMin)
        {
            bool unlocked = LevelDatabase.IsBiomeUnlocked(biome);
            bool selected = SelectedBiome == biome;
            string name = biome == Biome.Floresta ? "FLORESTA" : biome == Biome.Deserto ? "DESERTO" : "GELO";
            Color c = !unlocked ? new Color(0.3f, 0.3f, 0.35f, 1f)
                    : selected ? Palette.BiomeColor(biome) : Palette.BiomeDark(biome);

            UIFactory.ButtonRect(_canvas.transform, unlocked ? name : name + " [Bloqueado]",
                new Vector2(xMin, 0.76f), new Vector2(xMin + 0.16f, 0.84f), c, () =>
                {
                    if (!unlocked)
                    {
                        Toast.Show($"Consiga {LevelDatabase.StarsRequired(biome)} estrelas para desbloquear!");
                        Sfx.Error();
                        return;
                    }
                    SelectedBiome = biome;
                    SceneLoader.Load(SceneLoader.WorldSelect);
                }, 26);
        }

        void BuildLevelCard(LevelDef def, int index)
        {
            bool unlocked = LevelDatabase.IsLevelUnlocked(def);
            var progress = SaveSystem.Data.GetLevel(def.id);
            int stars = progress?.stars ?? 0;

            // Grade 3x2
            int col = index % 3;
            int row = index / 3;
            float xMin = 0.14f + col * 0.25f;
            float yMax = 0.68f - row * 0.30f;

            Color color = !unlocked ? new Color(0.25f, 0.25f, 0.3f, 1f)
                        : def.isBoss ? Palette.Danger : Palette.UICard;

            var card = UIFactory.ButtonRect(_canvas.transform, "",
                new Vector2(xMin, yMax - 0.26f), new Vector2(xMin + 0.22f, yMax), color, () =>
                {
                    if (!unlocked)
                    {
                        Toast.Show(def.isBoss
                            ? "Complete a fase 5 deste bioma para enfrentar o chefe!"
                            : "Complete a fase anterior primeiro!");
                        Sfx.Error();
                        return;
                    }
                    LobbyManager.StartLevel(def);
                }, 24);
            var rt = (RectTransform)card.transform;

            string starsTxt = "";
            for (int s = 0; s < 3; s++) starsTxt += s < stars ? "★" : "☆";

            string body = def.isBoss
                ? $"CHEFE: {def.displayName}\n{starsTxt}\nRecompensa especial!"
                : $"{def.displayName}\n{starsTxt}\n" +
                  $"Objetivos: portal, {def.targetCoins} moedas,\nbaú secreto, {def.enemiesToDefeat} inimigos";
            if (!unlocked) body = "[Bloqueado]\n" + def.displayName;

            UIFactory.Label(rt, body, 22, Color.white, Vector2.zero, Vector2.one);
        }
    }

    /// <summary>Extensão utilitária para posicionar RectTransforms com pivô no canto.</summary>
    public static class RectExtensions
    {
        public static void Set(this RectTransform rt, Vector2 pivot, Vector2 size, Vector2 pos)
        {
            rt.pivot = pivot;
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
        }
    }
}
