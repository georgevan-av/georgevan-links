// Infinite Worlds - Hub multiplayer social: ilha central com portais para
// Mundos, Ilha Pessoal e Editor de Mapas. O jogador anda livremente.
using UnityEngine;
using InfiniteWorlds.Levels;
using InfiniteWorlds.Multiplayer;
using InfiniteWorlds.Player;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.Core
{
    public class HubDirector : MonoBehaviour
    {
        public static HubDirector Create()
        {
            var go = new GameObject("[Hub]");
            var hub = go.AddComponent<HubDirector>();
            hub.Build();
            return hub;
        }

        void Build()
        {
            // Ambiente
            var cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.50f, 0.72f, 0.98f);
            }
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.75f, 0.98f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 35f;
            RenderSettings.fogEndDistance = 80f;

            // Ilha central
            var island = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            island.name = "IlhaCentral";
            island.transform.localScale = new Vector3(26f, 1f, 26f);
            island.GetComponent<Renderer>().material.color = new Color(0.45f, 0.78f, 0.42f);

            // Fonte central
            var fountainBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            fountainBase.transform.position = new Vector3(0, 1.2f, 0);
            fountainBase.transform.localScale = new Vector3(4f, 0.3f, 4f);
            fountainBase.GetComponent<Renderer>().material.color = new Color(0.7f, 0.7f, 0.75f);
            var water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(water.GetComponent<Collider>());
            water.transform.position = new Vector3(0, 1.45f, 0);
            water.transform.localScale = new Vector3(3.4f, 0.1f, 3.4f);
            water.GetComponent<Renderer>().material.color = new Color(0.3f, 0.6f, 1f);

            // Ilhas decorativas flutuando ao redor
            var rnd = new System.Random(7);
            for (int i = 0; i < 8; i++)
            {
                float ang = 360f * i / 8f;
                Vector3 pos = Quaternion.Euler(0, ang, 0) * Vector3.forward * (22f + (float)rnd.NextDouble() * 8f);
                pos.y = -2f + (float)rnd.NextDouble() * 7f;
                var deco = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(deco.GetComponent<Collider>());
                deco.transform.position = pos;
                deco.transform.localScale = new Vector3(4f, 1f, 4f);
                deco.GetComponent<Renderer>().material.color = Palette.BiomeColor((Biome)(i % 3));
            }

            // Portais de acesso
            CreateGate("MUNDOS", new Vector3(0, 0.5f, 10f), Palette.UIAccent,
                () => SceneLoader.Load(SceneLoader.WorldSelect));
            CreateGate("MINHA ILHA", new Vector3(-9f, 0.5f, -6f), Palette.Play,
                () => SceneLoader.Load(SceneLoader.PlayerIsland));
            CreateGate("EDITOR DE MAPAS", new Vector3(9f, 0.5f, -6f), Palette.Gold,
                () => SceneLoader.Load(SceneLoader.MapEditor));

            // Jogador + emotes
            var player = PlayerFactory.Create(new Vector3(0, 1.5f, -4f));
            EmoteController.Attach(player.transform);

            // HUD do hub
            var canvas = UIFactory.CreateCanvas("HubHUD", sortOrder: 10);
            TopBarUI.Create(canvas.transform);

            var menuBtn = UIFactory.ButtonRect(canvas.transform, "← MENU",
                new Vector2(0, 1), new Vector2(0, 1), Palette.UICard,
                () => SceneLoader.Load(SceneLoader.MainMenu), 24);
            ((RectTransform)menuBtn.transform).Set(new Vector2(0, 1), new Vector2(160, 56), new Vector2(16, -90));

            var playBtn = UIFactory.ButtonRect(canvas.transform, "JOGAR FASES",
                new Vector2(1, 0), new Vector2(1, 0), Palette.Play,
                () => SceneLoader.Load(SceneLoader.WorldSelect), 26);
            ((RectTransform)playBtn.transform).Set(new Vector2(1, 0), new Vector2(240, 76), new Vector2(-20, 96));

            // Emotes
            for (int i = 0; i < EmoteController.Emotes.Length; i++)
            {
                string emote = EmoteController.Emotes[i];
                var eBtn = UIFactory.ButtonRect(canvas.transform, emote, new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                    Palette.UICard, () => NetworkHub.Service.SendEmote(emote), 20);
                ((RectTransform)eBtn.transform).Set(new Vector2(0.5f, 0), new Vector2(84, 48),
                    new Vector2(-190 + i * 95, 24));
            }

            MobileControlsUI.CreateIfNeeded(canvas.transform);
        }

        void CreateGate(string label, Vector3 pos, Color color, System.Action action)
        {
            var gate = new GameObject("Portal_" + label);
            gate.transform.position = pos;

            // Moldura do portal
            foreach (var (offset, scale) in new (Vector3, Vector3)[]
            {
                (new Vector3(-1.6f, 1.5f, 0), new Vector3(0.4f, 3f, 0.4f)),
                (new Vector3(1.6f, 1.5f, 0), new Vector3(0.4f, 3f, 0.4f)),
                (new Vector3(0, 3.2f, 0), new Vector3(3.6f, 0.4f, 0.4f)),
            })
            {
                var beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
                beam.transform.SetParent(gate.transform, false);
                beam.transform.localPosition = offset;
                beam.transform.localScale = scale;
                beam.GetComponent<Renderer>().material.color = color;
            }

            // Placa com o nome
            var sign = new GameObject("Placa");
            sign.transform.SetParent(gate.transform, false);
            sign.transform.localPosition = new Vector3(0, 3.9f, 0);
            var tm = sign.AddComponent<TextMesh>();
            tm.text = label;
            tm.characterSize = 0.18f;
            tm.fontSize = 40;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = Color.white;
            sign.AddComponent<PlayerNameTag>(); // billboard

            // Gatilho de interação
            var trigger = gate.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0, 1.5f, 0);
            trigger.size = new Vector3(3.5f, 3f, 2.5f);
            var interact = gate.AddComponent<InteractableGate>();
            interact.label = label;
            interact.action = action;
        }

        /// <summary>Portal que abre com E / botão de interação quando o jogador está perto.</summary>
        class InteractableGate : MonoBehaviour
        {
            public string label;
            public System.Action action;
            bool _playerInside;

            void OnTriggerEnter(Collider other)
            {
                if (other.CompareTag("Player")) _playerInside = true;
            }

            void OnTriggerExit(Collider other)
            {
                if (other.CompareTag("Player")) _playerInside = false;
            }

            void Update()
            {
                if (!_playerInside) return;
                InteractionPrompt.Show($"Pressione E / Interagir para entrar em {label}");
                if (InputManager.InteractPressed) action?.Invoke();
            }
        }
    }
}
