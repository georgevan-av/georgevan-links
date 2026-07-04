// Infinite Worlds - Paleta de cores central (visual colorido, amigável e premium).
using UnityEngine;

namespace InfiniteWorlds.Core
{
    public static class Palette
    {
        // UI
        public static readonly Color UIBg = new Color(0.10f, 0.14f, 0.28f, 0.92f);
        public static readonly Color UIPanel = new Color(0.14f, 0.20f, 0.38f, 0.95f);
        public static readonly Color UICard = new Color(0.20f, 0.28f, 0.50f, 1f);
        public static readonly Color UIAccent = new Color(0.32f, 0.78f, 1f, 1f);
        public static readonly Color Play = new Color(0.30f, 0.85f, 0.35f, 1f);
        public static readonly Color Danger = new Color(0.95f, 0.35f, 0.30f, 1f);
        public static readonly Color Gold = new Color(1f, 0.82f, 0.20f, 1f);
        public static readonly Color Crystal = new Color(0.55f, 0.45f, 1f, 1f);
        public static readonly Color Energy = new Color(0.35f, 0.95f, 0.75f, 1f);
        public static readonly Color TextMain = Color.white;
        public static readonly Color TextDim = new Color(0.75f, 0.80f, 0.92f, 1f);

        // Biomas
        public static readonly Color Forest = new Color(0.30f, 0.72f, 0.34f, 1f);
        public static readonly Color ForestDark = new Color(0.20f, 0.50f, 0.25f, 1f);
        public static readonly Color Desert = new Color(0.93f, 0.78f, 0.42f, 1f);
        public static readonly Color DesertDark = new Color(0.78f, 0.60f, 0.30f, 1f);
        public static readonly Color Ice = new Color(0.62f, 0.85f, 0.98f, 1f);
        public static readonly Color IceDark = new Color(0.40f, 0.65f, 0.88f, 1f);

        public static Color BiomeColor(Biome b) =>
            b == Biome.Floresta ? Forest : b == Biome.Deserto ? Desert : Ice;
        public static Color BiomeDark(Biome b) =>
            b == Biome.Floresta ? ForestDark : b == Biome.Deserto ? DesertDark : IceDark;

        // Raridades
        public static Color RarityColor(Rarity r)
        {
            switch (r)
            {
                case Rarity.Comum: return new Color(0.70f, 0.75f, 0.80f, 1f);
                case Rarity.Rara: return new Color(0.30f, 0.65f, 1f, 1f);
                case Rarity.Epica: return new Color(0.72f, 0.40f, 1f, 1f);
                case Rarity.Lendaria: return new Color(1f, 0.65f, 0.15f, 1f);
                default: return new Color(1f, 0.35f, 0.65f, 1f); // Evento
            }
        }

        public static string RarityName(Rarity r)
        {
            switch (r)
            {
                case Rarity.Comum: return "Comum";
                case Rarity.Rara: return "Rara";
                case Rarity.Epica: return "Épica";
                case Rarity.Lendaria: return "Lendária";
                default: return "Evento";
            }
        }
    }
}
