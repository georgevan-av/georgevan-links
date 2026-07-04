// Infinite Worlds - Banco de fases: 3 biomas x 5 fases + 3 chefes.
// Cada fase tem objetivo principal (portal) e secundários (moedas, baú, inimigos).
using System.Collections.Generic;
using InfiniteWorlds.Core;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Levels
{
    public class LevelDef
    {
        public string id;
        public string displayName;
        public Biome biome;
        public int index;          // 1-5 (0 para chefe)
        public bool isBoss;
        public int targetCoins;    // objetivo secundário: coletar moedas
        public int enemiesToDefeat;// objetivo secundário: derrotar inimigos
        public int seed;           // semente da geração procedural
        public int rewardCoins;    // bônus de conclusão
        public int rewardXP;
        public string sceneName;
    }

    public static class LevelDatabase
    {
        public static readonly List<LevelDef> All = new List<LevelDef>();

        static LevelDatabase()
        {
            BuildBiome(Biome.Floresta, "Floresta", SceneLoader.LevelForest, baseSeed: 100);
            BuildBiome(Biome.Deserto, "Deserto", SceneLoader.LevelDesert, baseSeed: 200);
            BuildBiome(Biome.Gelo, "Gelo", SceneLoader.LevelIce, baseSeed: 300);

            All.Add(new LevelDef
            {
                id = "boss_floresta", displayName = "Chefe: Guardião Raiz", biome = Biome.Floresta,
                isBoss = true, rewardCoins = 300, rewardXP = 150, sceneName = SceneLoader.BossForest
            });
            All.Add(new LevelDef
            {
                id = "boss_deserto", displayName = "Chefe: Escorpião Colossal", biome = Biome.Deserto,
                isBoss = true, rewardCoins = 400, rewardXP = 200, sceneName = SceneLoader.BossDesert
            });
            All.Add(new LevelDef
            {
                id = "boss_gelo", displayName = "Chefe: Rei Cristalino", biome = Biome.Gelo,
                isBoss = true, rewardCoins = 500, rewardXP = 250, sceneName = SceneLoader.BossIce
            });
        }

        static void BuildBiome(Biome biome, string biomeName, string scene, int baseSeed)
        {
            string prefix = biome == Biome.Floresta ? "floresta" : biome == Biome.Deserto ? "deserto" : "gelo";
            for (int i = 1; i <= 5; i++)
            {
                All.Add(new LevelDef
                {
                    id = $"{prefix}_{i}",
                    displayName = $"{biomeName} {i}",
                    biome = biome,
                    index = i,
                    targetCoins = 40 + i * 10,       // ex.: Floresta 1 pede 50 moedas
                    enemiesToDefeat = 3 + i,          // ex.: Floresta 1 pede... ajustado abaixo
                    seed = baseSeed + i,
                    rewardCoins = 50 + i * 20,
                    rewardXP = 40 + i * 15,
                    sceneName = scene
                });
            }
            // Fase 1 da Floresta segue o exemplo do design: 50 moedas, 1 baú, 5 inimigos
            if (biome == Biome.Floresta)
            {
                var f1 = All.Find(l => l.id == "floresta_1");
                f1.targetCoins = 50;
                f1.enemiesToDefeat = 5;
            }
        }

        public static LevelDef Get(string id) => All.Find(l => l.id == id);

        public static List<LevelDef> ByBiome(Biome b) => All.FindAll(l => l.biome == b);

        /// <summary>Estrelas totais necessárias para liberar cada bioma.</summary>
        public static int StarsRequired(Biome b) =>
            b == Biome.Floresta ? 0 : b == Biome.Deserto ? 6 : 14;

        public static bool IsBiomeUnlocked(Biome b) =>
            SaveSystem.Data.TotalStars() >= StarsRequired(b);

        /// <summary>Fase liberada se: bioma aberto + fase anterior completa (chefe pede a fase 5).</summary>
        public static bool IsLevelUnlocked(LevelDef def)
        {
            if (!IsBiomeUnlocked(def.biome)) return false;
            var d = SaveSystem.Data;
            string prefix = def.biome == Biome.Floresta ? "floresta" : def.biome == Biome.Deserto ? "deserto" : "gelo";
            if (def.isBoss)
            {
                var last = d.GetLevel($"{prefix}_5");
                return last != null && last.completed;
            }
            if (def.index <= 1) return true;
            var prev = d.GetLevel($"{prefix}_{def.index - 1}");
            return prev != null && prev.completed;
        }
    }
}
