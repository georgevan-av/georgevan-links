// Infinite Worlds - Construtor procedural de fases.
// Gera plataformas flutuantes, moedas, inimigos, baú secreto, plataforma móvel e portal
// a partir da semente da fase (mesma semente = mesma fase sempre).
using System.Collections.Generic;
using UnityEngine;
using InfiniteWorlds.Combat;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Levels
{
    public static class LevelBuilder
    {
        public class BuildResult
        {
            public Vector3 playerStart;
            public int totalCoins;
            public int totalEnemies;
        }

        static Material _platformMat;

        static Material PlatformMat(Color c)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = c;
            return m;
        }

        /// <summary>Configura céu/luz/névoa de acordo com o bioma.</summary>
        public static void ApplyAmbience(Biome biome)
        {
            Color sky = biome == Biome.Floresta ? new Color(0.55f, 0.80f, 0.95f)
                      : biome == Biome.Deserto ? new Color(0.98f, 0.85f, 0.60f)
                      : new Color(0.75f, 0.88f, 1f);
            var cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = sky;
            }
            RenderSettings.fog = true;
            RenderSettings.fogColor = sky;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 40f;
            RenderSettings.fogEndDistance = 90f;
            RenderSettings.ambientLight = sky * 0.7f;
        }

        /// <summary>Constrói a fase completa e retorna dados para o LevelManager.</summary>
        public static BuildResult Build(LevelDef def)
        {
            ApplyAmbience(def.biome);
            var rnd = new System.Random(def.seed);
            var result = new BuildResult();

            Color platColor = Palette.BiomeColor(def.biome);
            Color platDark = Palette.BiomeDark(def.biome);
            _platformMat = PlatformMat(platColor);

            var root = new GameObject("Fase_" + def.id);

            // Plataforma inicial (ilha maior)
            Vector3 cursor = Vector3.zero;
            CreateIsland(root.transform, cursor, new Vector3(8, 1, 8), platColor, platDark, def.biome, rnd, decorate: true);
            result.playerStart = cursor + Vector3.up * 1.5f;

            int platformCount = 10 + def.index * 2;
            int coinsPlaced = 0;
            int enemiesPlaced = 0;
            int movingPlatformAt = platformCount / 2;
            int secretAt = Mathf.Max(3, (int)(platformCount * 0.6f));

            for (int i = 0; i < platformCount; i++)
            {
                // Avança em Z com variação lateral e de altura (parkour leve)
                float gap = 2.5f + (float)rnd.NextDouble() * 2f;
                float dx = ((float)rnd.NextDouble() - 0.5f) * 6f;
                float dy = ((float)rnd.NextDouble() - 0.5f) * 2.5f;
                cursor += new Vector3(dx, dy, 6f + gap);
                // Mantém as ilhas numa faixa segura de altura (o vazio fica em y < -15)
                cursor.y = Mathf.Clamp(cursor.y, -4f, 10f);

                if (i == movingPlatformAt)
                {
                    // Trecho com plataforma móvel
                    Vector3 a = cursor + new Vector3(-3, 0, 0);
                    Vector3 b = cursor + new Vector3(3, 0, 0);
                    MovingPlatform.Create(a, b, new Vector3(3f, 0.5f, 3f), platDark);
                    // Moedas no caminho da plataforma móvel
                    for (int c = -1; c <= 1; c++)
                    {
                        Coin.Spawn(cursor + new Vector3(c * 2f, 1.2f, 0));
                        coinsPlaced++;
                    }
                    continue;
                }

                float size = 3.5f + (float)rnd.NextDouble() * 3f;
                CreateIsland(root.transform, cursor, new Vector3(size, 1, size), platColor, platDark, def.biome, rnd,
                    decorate: rnd.Next(0, 3) == 0);

                // Moedas: linha ou arco sobre a plataforma
                int coinCount = 3 + rnd.Next(0, 4);
                for (int c = 0; c < coinCount; c++)
                {
                    float off = (c - coinCount / 2f) * 0.9f;
                    Coin.Spawn(cursor + new Vector3(off, 1.3f + Mathf.Abs(off) * 0.15f, 0));
                    coinsPlaced++;
                }

                // Inimigos em plataformas médias/grandes
                if (size > 4.2f && enemiesPlaced < def.enemiesToDefeat + 3 && i > 0)
                {
                    EnemyAI.Spawn(cursor + Vector3.up * 1.2f, platDark);
                    enemiesPlaced++;
                }

                // Área secreta: plataforma escondida ao lado com baú
                if (i == secretAt)
                {
                    Vector3 secretPos = cursor + new Vector3(rnd.Next(0, 2) == 0 ? -9f : 9f, -2f, 0);
                    CreateIsland(root.transform, secretPos, new Vector3(4, 1, 4), platDark, platColor, def.biome, rnd, decorate: false);
                    TreasureChest.Create(secretPos + Vector3.up * 1.05f, secret: true);
                    // Trilha de moedas dando a dica do caminho secreto
                    Vector3 dir = (secretPos - cursor).normalized;
                    for (int c = 1; c <= 3; c++)
                    {
                        Coin.Spawn(cursor + dir * c * 2.2f + Vector3.up * 1.4f);
                        coinsPlaced++;
                    }
                }
            }

            // Plataforma final com o portal
            cursor += new Vector3(0, 0, 8f);
            CreateIsland(root.transform, cursor, new Vector3(9, 1, 9), platColor, platDark, def.biome, rnd, decorate: true);
            LevelPortal.Create(cursor + Vector3.up * 1.0f, Palette.UIAccent);

            result.totalCoins = coinsPlaced;
            result.totalEnemies = enemiesPlaced;
            return result;
        }

        /// <summary>Arena circular do chefe.</summary>
        public static BuildResult BuildBossArena(LevelDef def)
        {
            ApplyAmbience(def.biome);
            var result = new BuildResult();
            var rnd = new System.Random(def.id.GetHashCode());

            Color platColor = Palette.BiomeColor(def.biome);
            Color platDark = Palette.BiomeDark(def.biome);
            var root = new GameObject("Arena_" + def.id);

            // Arena: disco largo
            var arena = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            arena.name = "Arena";
            arena.transform.SetParent(root.transform, false);
            arena.transform.position = Vector3.zero;
            arena.transform.localScale = new Vector3(30f, 1f, 30f);
            arena.GetComponent<Renderer>().sharedMaterial = PlatformMat(platColor);

            // Pilares decorativos em volta
            for (int i = 0; i < 8; i++)
            {
                float ang = 360f * i / 8f;
                Vector3 pos = Quaternion.Euler(0, ang, 0) * Vector3.forward * 13f;
                var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pillar.name = "Pilar";
                pillar.transform.SetParent(root.transform, false);
                pillar.transform.position = pos + Vector3.up * 2f;
                pillar.transform.localScale = new Vector3(1f, 2f, 1f);
                pillar.GetComponent<Renderer>().material.color = platDark;
            }

            // O chefe correspondente
            var bossGo = new GameObject("Chefe");
            bossGo.transform.position = new Vector3(0, 0.5f, 8f);
            if (def.id == "boss_floresta") bossGo.AddComponent<BossGuardiaoRaiz>();
            else if (def.id == "boss_deserto") bossGo.AddComponent<BossEscorpiaoColossal>();
            else bossGo.AddComponent<BossReiCristalino>();

            result.playerStart = new Vector3(0, 1.5f, -10f);
            return result;
        }

        /// <summary>Cria uma ilha flutuante: topo colorido + "raiz" de pedra + decoração do bioma.</summary>
        static void CreateIsland(Transform parent, Vector3 pos, Vector3 size, Color top, Color dark,
            Biome biome, System.Random rnd, bool decorate)
        {
            var island = GameObject.CreatePrimitive(PrimitiveType.Cube);
            island.name = "Ilha";
            island.transform.SetParent(parent, false);
            island.transform.position = pos;
            island.transform.localScale = size;
            island.GetComponent<Renderer>().sharedMaterial = _platformMat;

            // Base rochosa em pirâmide invertida (visual de ilha flutuante)
            var rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rock.name = "Rocha";
            Object.Destroy(rock.GetComponent<Collider>());
            rock.transform.SetParent(parent, false);
            rock.transform.position = pos + Vector3.down * (size.y * 0.5f + 0.8f);
            rock.transform.localScale = new Vector3(size.x * 0.6f, 1.6f, size.z * 0.6f);
            rock.transform.rotation = Quaternion.Euler(0, 45, 0);
            rock.GetComponent<Renderer>().material.color = new Color(0.45f, 0.40f, 0.38f);

            if (!decorate) return;

            // Decoração leve por bioma
            Vector3 decoPos = pos + new Vector3(
                ((float)rnd.NextDouble() - 0.5f) * size.x * 0.5f,
                size.y * 0.5f,
                ((float)rnd.NextDouble() - 0.5f) * size.z * 0.5f);

            switch (biome)
            {
                case Biome.Floresta: // árvore
                    var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    trunk.name = "Tronco";
                    Object.Destroy(trunk.GetComponent<Collider>());
                    trunk.transform.SetParent(parent, false);
                    trunk.transform.position = decoPos + Vector3.up * 0.8f;
                    trunk.transform.localScale = new Vector3(0.3f, 0.8f, 0.3f);
                    trunk.GetComponent<Renderer>().material.color = new Color(0.45f, 0.30f, 0.15f);
                    var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    leaves.name = "Copa";
                    Object.Destroy(leaves.GetComponent<Collider>());
                    leaves.transform.SetParent(parent, false);
                    leaves.transform.position = decoPos + Vector3.up * 2.1f;
                    leaves.transform.localScale = Vector3.one * 1.8f;
                    leaves.GetComponent<Renderer>().material.color = dark;
                    break;
                case Biome.Deserto: // cacto
                    var cactus = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    cactus.name = "Cacto";
                    Object.Destroy(cactus.GetComponent<Collider>());
                    cactus.transform.SetParent(parent, false);
                    cactus.transform.position = decoPos + Vector3.up * 0.9f;
                    cactus.transform.localScale = new Vector3(0.4f, 0.9f, 0.4f);
                    cactus.GetComponent<Renderer>().material.color = new Color(0.25f, 0.55f, 0.25f);
                    break;
                case Biome.Gelo: // cristal
                    var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    crystal.name = "Cristal";
                    Object.Destroy(crystal.GetComponent<Collider>());
                    crystal.transform.SetParent(parent, false);
                    crystal.transform.position = decoPos + Vector3.up * 1.0f;
                    crystal.transform.localScale = new Vector3(0.5f, 1.8f, 0.5f);
                    crystal.transform.rotation = Quaternion.Euler(10, 30, 5);
                    crystal.GetComponent<Renderer>().material.color = new Color(0.7f, 0.9f, 1f);
                    break;
            }
        }
    }
}
