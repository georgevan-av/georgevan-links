// Infinite Worlds - Menu principal, inspirado no hub de mundos flutuantes da referência:
// barra superior de recursos, menu lateral, botão JOGAR gigante, painel de personalização
// à direita, cards de biomas embaixo e card de evento (Passe de Temporada).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Levels;
using InfiniteWorlds.Multiplayer;
using InfiniteWorlds.Player;
using InfiniteWorlds.Progression;
using InfiniteWorlds.Save;
using InfiniteWorlds.Skins;

namespace InfiniteWorlds.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        Canvas _canvas;
        GameObject _previewCharacter;

        public static MainMenuUI Create()
        {
            var go = new GameObject("[MainMenu]");
            var ui = go.AddComponent<MainMenuUI>();
            ui.Build();
            return ui;
        }

        void Build()
        {
            BuildDiorama();
            _canvas = UIFactory.CreateCanvas("MenuCanvas");

            TopBarUI.Create(_canvas.transform);

            // ---------- Menu lateral esquerdo ----------
            string[] menuItems = { "MISSÕES", "PASSE", "EVENTOS", "LOJA", "AMIGOS", "RANKING" };
            for (int i = 0; i < menuItems.Length; i++)
            {
                string item = menuItems[i];
                var btn = UIFactory.ButtonRect(_canvas.transform, item,
                    new Vector2(0, 1), new Vector2(0, 1), Palette.UICard, () => OnSideMenu(item), 24);
                var rt = (RectTransform)btn.transform;
                rt.sizeDelta = new Vector2(210, 64);
                rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(16, -110 - i * 76);
            }
            // Indicador de missão/recompensa disponível
            if (MissionSystem.HasClaimable() || Economy.DailyRewardSystem.CanClaim())
            {
                var dot = UIFactory.Panel(_canvas.transform, new Vector2(0, 1), new Vector2(0, 1), Palette.Danger);
                dot.sizeDelta = new Vector2(22, 22);
                dot.pivot = new Vector2(0, 1);
                dot.anchoredPosition = new Vector2(210, -104);
            }

            // ---------- Painel direito (personalização) ----------
            var rightPanel = UIFactory.Panel(_canvas.transform, new Vector2(1, 0.32f), new Vector2(1, 0.86f),
                new Color(0, 0, 0, 0.35f));
            rightPanel.sizeDelta = new Vector2(280, 0);
            rightPanel.pivot = new Vector2(1, 0.5f);
            rightPanel.anchoredPosition = new Vector2(-14, 0);

            UIFactory.Label(rightPanel, "SEU HERÓI", 26, Palette.TextMain,
                new Vector2(0, 0.88f), new Vector2(1, 1), TextAnchor.MiddleCenter, style: FontStyle.Bold);
            UIFactory.Label(rightPanel, SkinDisplay(), 22, Palette.TextDim,
                new Vector2(0, 0.72f), new Vector2(1, 0.88f));

            UIFactory.ButtonRect(rightPanel, "PERSONALIZAR", new Vector2(0.08f, 0.56f), new Vector2(0.92f, 0.68f),
                Palette.UIAccent, () => SceneLoader.Load(SceneLoader.CharacterCustomization), 22);
            UIFactory.ButtonRect(rightPanel, "MINHA ILHA", new Vector2(0.08f, 0.40f), new Vector2(0.92f, 0.52f),
                Palette.Play, () => SceneLoader.Load(SceneLoader.PlayerIsland), 22);
            UIFactory.ButtonRect(rightPanel, "EDITOR DE MAPAS", new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.36f),
                Palette.UICard, () => SceneLoader.Load(SceneLoader.MapEditor), 20);
            UIFactory.ButtonRect(rightPanel, "RECOMPENSAS", new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.20f),
                Palette.Gold, () => RewardsUI.Show(_canvas.transform), 20, Color.black);

            // ---------- Seletor de modo + JOGAR ----------
            var modePanel = UIFactory.Panel(_canvas.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Color(0, 0, 0, 0.35f));
            modePanel.sizeDelta = new Vector2(420, 54);
            modePanel.pivot = new Vector2(0.5f, 0);
            modePanel.anchoredPosition = new Vector2(0, 262);
            CreateModeButton(modePanel, "SOLO", GameMode.Solo, 0f);
            CreateModeButton(modePanel, "DUO", GameMode.Duo, 1f / 3f);
            CreateModeButton(modePanel, "SQUAD", GameMode.Squad, 2f / 3f);

            var play = UIFactory.ButtonRect(_canvas.transform, "JOGAR",
                new Vector2(0.5f, 0), new Vector2(0.5f, 0), Palette.Play,
                () => SceneLoader.Load(SceneLoader.HubWorld), 46, Color.white);
            var playRt = (RectTransform)play.transform;
            playRt.sizeDelta = new Vector2(420, 96);
            playRt.pivot = new Vector2(0.5f, 0);
            playRt.anchoredPosition = new Vector2(0, 156);

            // ---------- Cards de biomas (embaixo) ----------
            BuildBiomeCard(Biome.Floresta, 0.18f);
            BuildBiomeCard(Biome.Deserto, 0.41f);
            BuildBiomeCard(Biome.Gelo, 0.64f);

            // Card de evento especial (Passe de Temporada)
            var eventCard = UIFactory.ButtonRect(_canvas.transform, "",
                new Vector2(0.87f, 0.02f), new Vector2(0.87f, 0.02f), new Color(1f, 0.35f, 0.65f, 1f),
                () => SeasonPassUI.Show(_canvas.transform), 20);
            var ecRt = (RectTransform)eventCard.transform;
            ecRt.sizeDelta = new Vector2(300, 130);
            ecRt.pivot = new Vector2(0.5f, 0);
            UIFactory.Label(ecRt, "EVENTO\n" + SeasonPassSystem.SeasonName, 20, Color.white,
                Vector2.zero, Vector2.one);

            // Engrenagem de configurações
            var gear = UIFactory.ButtonRect(_canvas.transform, "MENU", new Vector2(1, 1), new Vector2(1, 1),
                Palette.UICard, () => SettingsUI.Show(_canvas.transform), 34);
            var gearRt = (RectTransform)gear.transform;
            gearRt.sizeDelta = new Vector2(64, 64);
            gearRt.pivot = new Vector2(1, 1);
            gearRt.anchoredPosition = new Vector2(-12, -86);
        }

        string SkinDisplay()
        {
            var skin = SkinSystem.Equipped;
            var pet = Pets.PetSystem.Equipped;
            return $"Skin: {skin.displayName}\nPet: {(pet != null ? pet.displayName : "Nenhum")}";
        }

        void CreateModeButton(RectTransform parent, string label, GameMode mode, float x)
        {
            Color selected = LobbyManager.Mode == mode ? Palette.UIAccent : new Color(1, 1, 1, 0.12f);
            UIFactory.ButtonRect(parent, label, new Vector2(x + 0.01f, 0.1f), new Vector2(x + 0.32f, 0.9f),
                selected, () =>
                {
                    LobbyManager.Mode = mode;
                    Toast.Show($"Modo {label} selecionado" +
                        (mode != GameMode.Solo ? $" (até {LobbyManager.MaxPlayers(mode)} jogadores — online em breve)" : ""));
                    // Reconstrói para atualizar o destaque
                    SceneLoader.Load(SceneLoader.MainMenu);
                }, 22);
        }

        void BuildBiomeCard(Biome biome, float xMin)
        {
            bool unlocked = LevelDatabase.IsBiomeUnlocked(biome);
            string name = biome == Biome.Floresta ? "FLORESTA" : biome == Biome.Deserto ? "DESERTO" : "GELO";

            int stars = 0;
            foreach (var l in LevelDatabase.ByBiome(biome))
            {
                var p = SaveSystem.Data.GetLevel(l.id);
                if (p != null) stars += p.stars;
            }

            Color color = unlocked ? Palette.BiomeColor(biome) : new Color(0.3f, 0.3f, 0.35f, 1f);
            var card = UIFactory.ButtonRect(_canvas.transform, "",
                new Vector2(xMin, 0.02f), new Vector2(xMin + 0.21f, 0.15f), color, () =>
                {
                    if (!unlocked)
                    {
                        Toast.Show($"Bloqueado! Você precisa de {LevelDatabase.StarsRequired(biome)} estrelas.");
                        Sfx.Error();
                        return;
                    }
                    WorldSelectUI.SelectedBiome = biome;
                    SceneLoader.Load(SceneLoader.WorldSelect);
                }, 22);

            string info = unlocked
                ? $"{name}\n★ {stars}/18"
                : $"{name}\n[Bloqueado] {LevelDatabase.StarsRequired(biome)}★ para abrir";
            UIFactory.Label((RectTransform)card.transform, info, 24, Color.white,
                Vector2.zero, Vector2.one, TextAnchor.MiddleCenter, style: FontStyle.Bold);
        }

        void OnSideMenu(string item)
        {
            switch (item)
            {
                case "MISSÕES": MissionsUI.Show(_canvas.transform); break;
                case "PASSE": SeasonPassUI.Show(_canvas.transform); break;
                case "EVENTOS": SeasonPassUI.Show(_canvas.transform); break;
                case "LOJA": ShopUI.Show(_canvas.transform); break;
                default: Toast.Show(item + " chegará na versão online!"); break;
            }
        }

        /// <summary>Cenário 3D de fundo: ilhas flutuantes + personagem em destaque.</summary>
        void BuildDiorama()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(0, 2.2f, -6f);
            cam.transform.rotation = Quaternion.Euler(8, 0, 0);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.65f, 0.95f);

            if (FindObjectOfType<Light>() == null)
            {
                var lightGo = new GameObject("Sol");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
            }

            // Ilhas flutuantes decorativas ao fundo
            var rnd = new System.Random(42);
            for (int i = 0; i < 6; i++)
            {
                var island = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(island.GetComponent<Collider>());
                island.transform.position = new Vector3(
                    -12f + i * 5f + (float)rnd.NextDouble() * 2f,
                    1f + (float)rnd.NextDouble() * 5f,
                    8f + (float)rnd.NextDouble() * 10f);
                island.transform.localScale = new Vector3(3f, 0.8f, 3f);
                Biome b = (Biome)(i % 3);
                island.GetComponent<Renderer>().material.color = Palette.BiomeColor(b);
                island.AddComponent<FloatBob>();
            }

            // Personagem em destaque (com skin e visual atuais)
            _previewCharacter = new GameObject("PreviewHero");
            _previewCharacter.transform.position = new Vector3(2.2f, 0.4f, -2.2f);
            _previewCharacter.transform.rotation = Quaternion.Euler(0, 200, 0);
            PlayerAppearance.Build(_previewCharacter, SaveSystem.Data);
            _previewCharacter.AddComponent<SlowSpin>();
        }

        /// <summary>Flutuação suave para as ilhas do fundo.</summary>
        class FloatBob : MonoBehaviour
        {
            float _phase;
            Vector3 _origin;
            void Start() { _origin = transform.position; _phase = Random.value * 6f; }
            void Update()
            {
                transform.position = _origin + Vector3.up * Mathf.Sin(Time.time * 0.6f + _phase) * 0.4f;
            }
        }

        class SlowSpin : MonoBehaviour
        {
            void Update() => transform.Rotate(0, 12f * Time.deltaTime, 0);
        }
    }
}
