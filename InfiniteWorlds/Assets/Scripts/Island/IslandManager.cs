// Infinite Worlds - Ilha pessoal do jogador.
// Modo passeio + modo construção: colocar casa, árvores, decorações e baús.
// Tudo salvo no save local (islandItems).
using System.Collections.Generic;
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Player;
using InfiniteWorlds.Save;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.Island
{
    public class IslandItemDef
    {
        public string id;
        public string displayName;
        public int priceCoins;
    }

    public class IslandManager : MonoBehaviour
    {
        public static readonly List<IslandItemDef> Catalog = new List<IslandItemDef>
        {
            new IslandItemDef { id = "casa", displayName = "Casa", priceCoins = 500 },
            new IslandItemDef { id = "arvore", displayName = "Árvore", priceCoins = 100 },
            new IslandItemDef { id = "flor", displayName = "Flor", priceCoins = 30 },
            new IslandItemDef { id = "bau", displayName = "Baú decorativo", priceCoins = 150 },
            new IslandItemDef { id = "cerca", displayName = "Cerca", priceCoins = 50 },
            new IslandItemDef { id = "fonte", displayName = "Fonte", priceCoins = 300 },
        };

        bool _buildMode;
        string _selectedItem = "arvore";
        GameObject _player;
        Transform _itemsRoot;

        public static IslandManager Create()
        {
            var go = new GameObject("[Ilha]");
            var im = go.AddComponent<IslandManager>();
            im.Build();
            return im;
        }

        void Build()
        {
            var cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.55f, 0.78f, 1f);
            }

            // A ilha em si
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ground.name = "Ilha";
            ground.transform.localScale = new Vector3(24f, 1f, 24f);
            ground.GetComponent<Renderer>().material.color = new Color(0.5f, 0.8f, 0.45f);

            _itemsRoot = new GameObject("Itens").transform;

            // Reconstrói os itens salvos
            foreach (var item in SaveSystem.Data.islandItems)
                BuildItem(item.itemId, new Vector3(item.x, item.y, item.z), item.rotY);

            _player = PlayerFactory.Create(new Vector3(0, 1.5f, -3f));

            BuildHUD();
        }

        void BuildHUD()
        {
            var canvas = UIFactory.CreateCanvas("IslandHUD", sortOrder: 10);
            TopBarUI.Create(canvas.transform);

            var backBtn = UIFactory.ButtonRect(canvas.transform, "← VOLTAR",
                new Vector2(0, 1), new Vector2(0, 1), Palette.UICard,
                () => SceneLoader.Load(SceneLoader.HubWorld), 24);
            ((RectTransform)backBtn.transform).Set(new Vector2(0, 1), new Vector2(170, 56), new Vector2(16, -90));

            var buildBtn = UIFactory.ButtonRect(canvas.transform, "MODO CONSTRUÇÃO",
                new Vector2(1, 1), new Vector2(1, 1), Palette.Gold, ToggleBuildMode, 22, Color.black);
            ((RectTransform)buildBtn.transform).Set(new Vector2(1, 1), new Vector2(250, 56), new Vector2(-16, -90));

            // Barra de itens compráveis (aparece sempre; só funciona no modo construção)
            for (int i = 0; i < Catalog.Count; i++)
            {
                var def = Catalog[i];
                var btn = UIFactory.ButtonRect(canvas.transform, $"{def.displayName}\n{def.priceCoins} moedas",
                    new Vector2(0.5f, 0), new Vector2(0.5f, 0), Palette.UICard, () =>
                    {
                        _selectedItem = def.id;
                        if (!_buildMode) ToggleBuildMode();
                        Toast.Show($"Selecionado: {def.displayName}. Clique/toque no chão para colocar.");
                    }, 18);
                ((RectTransform)btn.transform).Set(new Vector2(0.5f, 0), new Vector2(150, 70),
                    new Vector2(-390 + i * 156, 26));
            }

            MobileControlsUI.CreateIfNeeded(canvas.transform);
        }

        void ToggleBuildMode()
        {
            _buildMode = !_buildMode;
            Toast.Show(_buildMode
                ? "Modo construção ATIVADO — toque no chão para colocar itens"
                : "Modo passeio — aproveite sua ilha!");
        }

        void Update()
        {
            if (!_buildMode) return;
            // Clique/toque no chão coloca o item selecionado
            if (Input.GetMouseButtonDown(0) && !InputManager.IsPointerOverUI())
            {
                var cam = Camera.main;
                if (cam == null) return;
                var ray = cam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f) && hit.collider.name == "Ilha")
                    TryPlace(hit.point);
            }
        }

        void TryPlace(Vector3 pos)
        {
            var def = Catalog.Find(c => c.id == _selectedItem);
            if (def == null) return;
            if (!CurrencyManager.SpendCoins(def.priceCoins))
            {
                Toast.Show("Moedas insuficientes!");
                Sfx.Error();
                return;
            }

            float rotY = Random.Range(0f, 360f);
            BuildItem(def.id, pos, rotY);
            SaveSystem.Data.islandItems.Add(new IslandItemSave
            {
                itemId = def.id, x = pos.x, y = pos.y, z = pos.z, rotY = rotY
            });
            SaveSystem.SaveNow();
            Sfx.Open();
        }

        /// <summary>Monta o visual de cada item da ilha com primitivas.</summary>
        void BuildItem(string id, Vector3 pos, float rotY)
        {
            var root = new GameObject("Item_" + id);
            root.transform.SetParent(_itemsRoot, false);
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0, rotY, 0);
            var t = root.transform;

            switch (id)
            {
                case "casa":
                    Piece(t, PrimitiveType.Cube, new Vector3(0, 1.2f, 0), new Vector3(3f, 2.4f, 3f), new Color(0.9f, 0.8f, 0.6f));
                    Piece(t, PrimitiveType.Cube, new Vector3(0, 2.9f, 0), new Vector3(3.6f, 1f, 3.6f), new Color(0.75f, 0.3f, 0.25f));
                    Piece(t, PrimitiveType.Cube, new Vector3(0, 0.9f, 1.51f), new Vector3(0.9f, 1.8f, 0.1f), new Color(0.45f, 0.3f, 0.2f));
                    break;
                case "arvore":
                    Piece(t, PrimitiveType.Cylinder, new Vector3(0, 1f, 0), new Vector3(0.4f, 1f, 0.4f), new Color(0.5f, 0.33f, 0.18f));
                    Piece(t, PrimitiveType.Sphere, new Vector3(0, 2.6f, 0), Vector3.one * 2.2f, new Color(0.25f, 0.65f, 0.3f));
                    break;
                case "flor":
                    Piece(t, PrimitiveType.Cylinder, new Vector3(0, 0.75f, 0), new Vector3(0.08f, 0.25f, 0.08f), new Color(0.3f, 0.6f, 0.3f));
                    Piece(t, PrimitiveType.Sphere, new Vector3(0, 1.05f, 0), Vector3.one * 0.4f, new Color(1f, 0.5f, 0.7f));
                    break;
                case "bau":
                    Piece(t, PrimitiveType.Cube, new Vector3(0, 0.8f, 0), new Vector3(1f, 0.6f, 0.7f), new Color(0.5f, 0.32f, 0.15f));
                    Piece(t, PrimitiveType.Cube, new Vector3(0, 1.15f, 0), new Vector3(1.05f, 0.15f, 0.75f), Palette.Gold);
                    break;
                case "cerca":
                    for (int i = -1; i <= 1; i++)
                        Piece(t, PrimitiveType.Cube, new Vector3(i * 0.8f, 0.9f, 0), new Vector3(0.15f, 0.8f, 0.15f), new Color(0.6f, 0.45f, 0.3f));
                    Piece(t, PrimitiveType.Cube, new Vector3(0, 1.1f, 0), new Vector3(2.4f, 0.12f, 0.12f), new Color(0.6f, 0.45f, 0.3f));
                    break;
                case "fonte":
                    Piece(t, PrimitiveType.Cylinder, new Vector3(0, 0.7f, 0), new Vector3(2f, 0.25f, 2f), new Color(0.7f, 0.7f, 0.75f));
                    Piece(t, PrimitiveType.Cylinder, new Vector3(0, 0.95f, 0), new Vector3(1.6f, 0.08f, 1.6f), new Color(0.3f, 0.6f, 1f));
                    break;
            }
        }

        static void Piece(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = color;
        }
    }
}
