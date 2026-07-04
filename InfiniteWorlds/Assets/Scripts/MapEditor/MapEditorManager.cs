// Infinite Worlds - Editor de mapas com blocos (primeira versão).
// Posicione plataformas, moedas, obstáculos, inimigos e o portal de chegada;
// salve em JSON local e teste o mapa na hora.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using InfiniteWorlds.Combat;
using InfiniteWorlds.Core;
using InfiniteWorlds.Levels;
using InfiniteWorlds.Player;
using InfiniteWorlds.Save;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.MapEditor
{
    public class MapEditorManager : MonoBehaviour
    {
        MapData _map = new MapData();
        BlockType _selected = BlockType.Plataforma;
        bool _eraseMode;
        bool _testMode;

        Transform _blocksRoot;
        Canvas _canvas;
        InputField _nameInput;
        readonly Dictionary<GameObject, MapBlock> _blockObjects = new Dictionary<GameObject, MapBlock>();

        public static MapEditorManager Create()
        {
            var go = new GameObject("[MapEditor]");
            var m = go.AddComponent<MapEditorManager>();
            m.Build();
            return m;
        }

        void Build()
        {
            // Câmera de edição olhando de cima em ângulo
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(0, 16f, -14f);
            cam.transform.rotation = Quaternion.Euler(45, 0, 0);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.2f, 0.25f, 0.4f);
            if (FindObjectOfType<Light>() == null)
            {
                var lightGo = new GameObject("Sol");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
            }

            // Chão de referência (grade de edição)
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "GradeDeEdicao";
            ground.transform.position = new Vector3(0, -0.5f, 0);
            ground.transform.localScale = new Vector3(40f, 1f, 40f);
            ground.GetComponent<Renderer>().material.color = new Color(0.25f, 0.3f, 0.45f);

            _blocksRoot = new GameObject("Blocos").transform;
            _map.author = SaveSystem.Data.playerName;

            BuildUI();
        }

        void BuildUI()
        {
            _canvas = UIFactory.CreateCanvas("EditorCanvas", sortOrder: 10);

            UIFactory.Label(_canvas.transform, "EDITOR DE MAPAS", 34, Color.white,
                new Vector2(0.3f, 0.93f), new Vector2(0.7f, 1f), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            var backBtn = UIFactory.ButtonRect(_canvas.transform, "← SAIR",
                new Vector2(0, 1), new Vector2(0, 1), Palette.UICard,
                () => SceneLoader.Load(SceneLoader.HubWorld), 24);
            ((RectTransform)backBtn.transform).Set(new Vector2(0, 1), new Vector2(150, 56), new Vector2(16, -16));

            // Paleta de blocos (embaixo)
            var palette = new (string label, BlockType type, Color color)[]
            {
                ("Plataforma", BlockType.Plataforma, new Color(0.4f, 0.7f, 0.4f)),
                ("Moeda", BlockType.Moeda, Palette.Gold),
                ("Obstáculo", BlockType.Obstaculo, Palette.Danger),
                ("Inimigo", BlockType.Inimigo, new Color(0.7f, 0.3f, 0.6f)),
                ("Portal", BlockType.PortalChegada, Palette.UIAccent),
                ("Início", BlockType.PontoInicial, Color.white),
            };
            for (int i = 0; i < palette.Length; i++)
            {
                var p = palette[i];
                var btn = UIFactory.ButtonRect(_canvas.transform, p.label,
                    new Vector2(0.5f, 0), new Vector2(0.5f, 0), p.color, () =>
                    {
                        _selected = p.type;
                        _eraseMode = false;
                        Toast.Show("Bloco: " + p.label);
                    }, 20, p.type == BlockType.Moeda || p.type == BlockType.PontoInicial ? Color.black : Color.white);
                ((RectTransform)btn.transform).Set(new Vector2(0.5f, 0), new Vector2(150, 60),
                    new Vector2(-465 + i * 156, 20));
            }

            // Apagar
            var eraseBtn = UIFactory.ButtonRect(_canvas.transform, "APAGAR",
                new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Color(0.4f, 0.1f, 0.1f), () =>
                {
                    _eraseMode = true;
                    Toast.Show("Modo apagar: clique num bloco para removê-lo");
                }, 20);
            ((RectTransform)eraseBtn.transform).Set(new Vector2(0.5f, 0), new Vector2(150, 60), new Vector2(475, 20));

            // Nome + salvar/carregar/testar (direita)
            _nameInput = UIFactory.InputBox(_canvas.transform, "Nome do mapa...",
                new Vector2(1, 1), new Vector2(1, 1));
            ((RectTransform)_nameInput.transform).Set(new Vector2(1, 1), new Vector2(260, 56), new Vector2(-16, -16));
            _nameInput.text = _map.mapName;

            var saveBtn = UIFactory.ButtonRect(_canvas.transform, "SALVAR", new Vector2(1, 1), new Vector2(1, 1),
                Palette.Play, SaveMap, 22);
            ((RectTransform)saveBtn.transform).Set(new Vector2(1, 1), new Vector2(125, 56), new Vector2(-16, -80));

            var loadBtn = UIFactory.ButtonRect(_canvas.transform, "CARREGAR", new Vector2(1, 1), new Vector2(1, 1),
                Palette.UICard, ShowLoadList, 20);
            ((RectTransform)loadBtn.transform).Set(new Vector2(1, 1), new Vector2(125, 56), new Vector2(-151, -80));

            var testBtn = UIFactory.ButtonRect(_canvas.transform, "▶ TESTAR", new Vector2(1, 1), new Vector2(1, 1),
                Palette.Gold, StartTest, 22, Color.black);
            ((RectTransform)testBtn.transform).Set(new Vector2(1, 1), new Vector2(260, 56), new Vector2(-16, -144));
        }

        void Update()
        {
            if (_testMode) return;

            // Colocar/apagar blocos com clique (fora da UI)
            if (Input.GetMouseButtonDown(0) && !InputManager.IsPointerOverUI())
            {
                var cam = Camera.main;
                if (cam == null) return;
                var ray = cam.ScreenPointToRay(Input.mousePosition);
                if (!Physics.Raycast(ray, out RaycastHit hit, 200f)) return;

                if (_eraseMode)
                {
                    // Sobe até achar o root do bloco
                    var t = hit.collider.transform;
                    while (t.parent != null && t.parent != _blocksRoot) t = t.parent;
                    if (_blockObjects.TryGetValue(t.gameObject, out var block))
                    {
                        _map.blocks.Remove(block);
                        _blockObjects.Remove(t.gameObject);
                        Destroy(t.gameObject);
                    }
                    return;
                }

                // Posição na grade de 1m, empilhando em cima do que foi clicado
                Vector3 pos = hit.point + hit.normal * 0.5f;
                pos = new Vector3(Mathf.Round(pos.x), Mathf.Max(0f, Mathf.Round(pos.y)), Mathf.Round(pos.z));
                PlaceBlock(_selected, pos, addToData: true);
            }

            // Mover a câmera de edição com WASD/bordas
            var move = InputManager.Move;
            if (move.sqrMagnitude > 0.01f)
            {
                var cam2 = Camera.main;
                if (cam2 != null)
                    cam2.transform.position += new Vector3(move.x, 0, move.y) * 12f * Time.deltaTime;
            }
        }

        /// <summary>Cria o visual de um bloco (usado na edição e no teste).</summary>
        GameObject PlaceBlock(BlockType type, Vector3 pos, bool addToData)
        {
            // Só pode haver 1 ponto inicial e 1 portal
            if (addToData && (type == BlockType.PontoInicial || type == BlockType.PortalChegada))
            {
                var existing = _map.blocks.Find(b => b.type == (int)type);
                if (existing != null)
                {
                    Toast.Show(type == BlockType.PontoInicial
                        ? "Já existe um ponto inicial! Apague o antigo primeiro."
                        : "Já existe um portal! Apague o antigo primeiro.");
                    Sfx.Error();
                    return null;
                }
            }

            GameObject go;
            switch (type)
            {
                case BlockType.Moeda:
                    go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    go.transform.localScale = new Vector3(0.5f, 0.06f, 0.5f);
                    go.transform.rotation = Quaternion.Euler(90, 0, 0);
                    go.GetComponent<Renderer>().material.color = Palette.Gold;
                    break;
                case BlockType.Obstaculo:
                    go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    go.transform.localScale = new Vector3(1f, 1f, 1f);
                    go.GetComponent<Renderer>().material.color = Palette.Danger;
                    break;
                case BlockType.Inimigo:
                    go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    go.transform.localScale = new Vector3(0.8f, 0.7f, 0.8f);
                    go.GetComponent<Renderer>().material.color = new Color(0.7f, 0.3f, 0.6f);
                    break;
                case BlockType.PortalChegada:
                    go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    go.transform.localScale = new Vector3(2f, 0.15f, 2f);
                    go.transform.rotation = Quaternion.Euler(90, 0, 0);
                    go.GetComponent<Renderer>().material.color = Palette.UIAccent;
                    break;
                case BlockType.PontoInicial:
                    go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    go.transform.localScale = Vector3.one * 0.8f;
                    go.GetComponent<Renderer>().material.color = Color.white;
                    break;
                default: // Plataforma
                    go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    go.transform.localScale = new Vector3(2f, 0.5f, 2f);
                    go.GetComponent<Renderer>().material.color = new Color(0.4f, 0.7f, 0.4f);
                    break;
            }
            go.name = "Bloco_" + type;
            go.transform.position = pos;
            go.transform.SetParent(_blocksRoot, true);

            if (addToData)
            {
                var block = new MapBlock { type = (int)type, x = pos.x, y = pos.y, z = pos.z };
                _map.blocks.Add(block);
                _blockObjects[go] = block;
            }
            return go;
        }

        void SaveMap()
        {
            if (_nameInput != null && !string.IsNullOrWhiteSpace(_nameInput.text))
                _map.mapName = _nameInput.text.Trim();
            MapStorage.Save(_map);
            Toast.Show($"Mapa \"{_map.mapName}\" salvo! ({_map.blocks.Count} blocos)");
        }

        void ShowLoadList()
        {
            var maps = MapStorage.ListMaps();
            if (maps.Count == 0)
            {
                Toast.Show("Nenhum mapa salvo ainda.");
                return;
            }
            var content = OverlayUI.Create(_canvas.transform, "CARREGAR MAPA");
            var list = UIFactory.ScrollList(content, Vector2.zero, Vector2.one, 70);
            foreach (var name in maps)
            {
                string mapName = name;
                var item = UIFactory.ListItem(list, 70, Palette.UICard);
                UIFactory.Label(item, mapName, 26, Color.white,
                    new Vector2(0.03f, 0), new Vector2(0.7f, 1), TextAnchor.MiddleLeft);
                UIFactory.ButtonRect(item, "ABRIR", new Vector2(0.72f, 0.15f), new Vector2(0.97f, 0.85f),
                    Palette.Play, () =>
                    {
                        var loaded = MapStorage.Load(mapName);
                        if (loaded != null) LoadMap(loaded);
                        Destroy(content.parent.parent.gameObject);
                    }, 20);
            }
        }

        void LoadMap(MapData map)
        {
            // Limpa o atual
            foreach (var go in _blockObjects.Keys) Destroy(go);
            _blockObjects.Clear();
            _map = map;
            if (_nameInput != null) _nameInput.text = map.mapName;

            foreach (var b in map.blocks)
            {
                var go = PlaceBlock((BlockType)b.type, new Vector3(b.x, b.y, b.z), addToData: false);
                if (go != null) _blockObjects[go] = b;
            }
            Toast.Show($"Mapa \"{map.mapName}\" carregado!");
        }

        // ---------- Modo teste ----------

        void StartTest()
        {
            if (_map.blocks.Find(b => b.type == (int)BlockType.PontoInicial) == null)
            {
                Toast.Show("Coloque um Ponto Inicial antes de testar!");
                Sfx.Error();
                return;
            }
            _testMode = true;

            // Torna os blocos funcionais
            foreach (var kv in new Dictionary<GameObject, MapBlock>(_blockObjects))
            {
                var type = (BlockType)kv.Value.type;
                var pos = kv.Key.transform.position;
                switch (type)
                {
                    case BlockType.Moeda:
                        Destroy(kv.Key);
                        Coin.Spawn(pos);
                        break;
                    case BlockType.Inimigo:
                        Destroy(kv.Key);
                        EnemyAI.Spawn(pos, new Color(0.7f, 0.3f, 0.6f));
                        break;
                    case BlockType.PortalChegada:
                        var trigger = kv.Key.AddComponent<BoxCollider>();
                        trigger.isTrigger = true;
                        trigger.size = new Vector3(1.2f, 3f, 1.2f);
                        kv.Key.AddComponent<TestPortal>().editor = this;
                        break;
                }
            }

            var start = _map.blocks.Find(b => b.type == (int)BlockType.PontoInicial);
            PlayerFactory.Create(new Vector3(start.x, start.y + 1.5f, start.z));

            // HUD do teste
            var testCanvas = UIFactory.CreateCanvas("TestHUD", sortOrder: 20);
            var stopBtn = UIFactory.ButtonRect(testCanvas.transform, "■ PARAR TESTE",
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), Palette.Danger, StopTest, 24);
            ((RectTransform)stopBtn.transform).Set(new Vector2(0.5f, 1), new Vector2(260, 60), new Vector2(0, -16));
            MobileControlsUI.CreateIfNeeded(testCanvas.transform);

            _canvas.gameObject.SetActive(false);
            Toast.Show("Testando o mapa! Chegue ao portal.");
        }

        public void StopTest()
        {
            // Recarrega a cena do editor (estado limpo) — o mapa fica salvo em JSON
            SaveMap();
            SceneLoader.Load(SceneLoader.MapEditor);
        }

        class TestPortal : MonoBehaviour
        {
            public MapEditorManager editor;

            void OnTriggerEnter(Collider other)
            {
                if (!other.CompareTag("Player")) return;
                Sfx.Win();
                Toast.Show("Mapa concluído! Parabéns!");
                editor.StopTest();
            }
        }
    }
}
