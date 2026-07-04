// Infinite Worlds - Tela de personalização do personagem:
// estilo, cabelo, rosto, olhos, roupa, acessórios + equipar skins e pets.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using InfiniteWorlds.Core;
using InfiniteWorlds.Pets;
using InfiniteWorlds.Player;
using InfiniteWorlds.Save;
using InfiniteWorlds.Skins;

namespace InfiniteWorlds.UI
{
    public class CustomizationUI : MonoBehaviour
    {
        Canvas _canvas;
        GameObject _preview;
        InputField _nameInput;

        public static CustomizationUI Create()
        {
            var go = new GameObject("[Customization]");
            var ui = go.AddComponent<CustomizationUI>();
            ui.Build();
            return ui;
        }

        void Build()
        {
            // Cenário de fundo
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(-1.2f, 1.6f, -3.4f);
            cam.transform.rotation = Quaternion.Euler(5, 15, 0);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.35f, 0.50f, 0.85f);
            if (FindObjectOfType<Light>() == null)
            {
                var lightGo = new GameObject("Sol");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
            }

            // Pódio + preview
            var podium = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            podium.transform.position = new Vector3(-1.5f, -0.1f, -1f);
            podium.transform.localScale = new Vector3(2f, 0.1f, 2f);
            podium.GetComponent<Renderer>().material.color = Palette.UICard;

            RebuildPreview();

            _canvas = UIFactory.CreateCanvas("CustomizationCanvas");
            TopBarUI.Create(_canvas.transform);

            UIFactory.Label(_canvas.transform, "PERSONALIZAÇÃO", 40, Color.white,
                new Vector2(0, 0.88f), new Vector2(0.5f, 0.95f), TextAnchor.MiddleCenter, style: FontStyle.Bold);

            var d = SaveSystem.Data;

            // Nome do jogador
            _nameInput = UIFactory.InputBox(_canvas.transform, "Digite seu nome...",
                new Vector2(0.05f, 0.78f), new Vector2(0.35f, 0.85f));
            _nameInput.text = d.playerName;

            // ----- Painel direito com as opções -----
            var panel = UIFactory.Panel(_canvas.transform, new Vector2(0.55f, 0.06f), new Vector2(0.98f, 0.86f),
                new Color(0, 0, 0, 0.45f));

            float y = 0.94f;
            BuildCycler(panel, "Estilo", ref y, 2, () => d.styleIndex, v => d.styleIndex = v);
            BuildCycler(panel, "Cabelo", ref y, 4, () => d.hairIndex, v => d.hairIndex = v);
            BuildCycler(panel, "Cor do cabelo", ref y, PlayerAppearance.HairColors.Length, () => d.hairColorIndex, v => d.hairColorIndex = v);
            BuildCycler(panel, "Rosto", ref y, 3, () => d.faceIndex, v => d.faceIndex = v);
            BuildCycler(panel, "Olhos", ref y, 3, () => d.eyeIndex, v => d.eyeIndex = v);
            BuildCycler(panel, "Tom de pele", ref y, PlayerAppearance.SkinTones.Length, () => d.skinToneIndex, v => d.skinToneIndex = v);
            BuildCycler(panel, "Roupa", ref y, PlayerAppearance.OutfitColors.Length, () => d.outfitIndex, v => d.outfitIndex = v);
            BuildCycler(panel, "Acessório", ref y, 4, () => d.accessoryIndex, v => d.accessoryIndex = v);

            // ----- Skins -----
            UIFactory.Label(panel, "SKINS", 26, Palette.UIAccent,
                new Vector2(0, y - 0.06f), new Vector2(1, y), TextAnchor.MiddleCenter, style: FontStyle.Bold);
            y -= 0.07f;
            var skinList = UIFactory.ScrollList(panel, new Vector2(0.02f, y - 0.22f), new Vector2(0.98f, y), 54);
            foreach (var skin in SkinSystem.All)
            {
                bool unlocked = SkinSystem.IsUnlocked(skin.id);
                bool equipped = d.equippedSkin == skin.id;
                var item = UIFactory.ListItem(skinList, 54, Palette.UICard);
                var stripe = UIFactory.Panel(item, Vector2.zero, new Vector2(0, 1), Palette.RarityColor(skin.rarity));
                stripe.sizeDelta = new Vector2(10, 0);
                stripe.anchoredPosition = new Vector2(5, 0);
                UIFactory.Label(item, $"{skin.displayName} ({Palette.RarityName(skin.rarity)})", 22,
                    unlocked ? Color.white : Palette.TextDim,
                    new Vector2(0.03f, 0), new Vector2(0.66f, 1), TextAnchor.MiddleLeft);
                if (equipped)
                    UIFactory.Label(item, "EQUIPADA ✓", 20, Palette.Play, new Vector2(0.68f, 0), new Vector2(1, 1));
                else if (unlocked)
                {
                    var s = skin;
                    UIFactory.ButtonRect(item, "EQUIPAR", new Vector2(0.68f, 0.12f), new Vector2(0.98f, 0.88f),
                        Palette.UIAccent, () => { SkinSystem.Equip(s.id); Refresh(); }, 18);
                }
                else
                    UIFactory.Label(item, s_lockText(skin), 18, Palette.TextDim, new Vector2(0.68f, 0), new Vector2(1, 1));
            }
            y -= 0.24f;

            // ----- Pets -----
            UIFactory.Label(panel, "PETS", 26, Palette.UIAccent,
                new Vector2(0, y - 0.06f), new Vector2(1, y), TextAnchor.MiddleCenter, style: FontStyle.Bold);
            y -= 0.07f;
            var petList = UIFactory.ScrollList(panel, new Vector2(0.02f, y - 0.22f), new Vector2(0.98f, y), 54);
            foreach (var pet in PetSystem.All)
            {
                bool unlocked = PetSystem.IsUnlocked(pet.id);
                bool equipped = d.equippedPet == pet.id;
                var save = d.GetPet(pet.id);
                var item = UIFactory.ListItem(petList, 54, Palette.UICard);
                var stripe = UIFactory.Panel(item, Vector2.zero, new Vector2(0, 1), Palette.RarityColor(pet.rarity));
                stripe.sizeDelta = new Vector2(10, 0);
                stripe.anchoredPosition = new Vector2(5, 0);
                string txt = unlocked
                    ? $"{pet.displayName}  Nv.{save.level}  — {pet.abilityDescription}"
                    : $"{pet.displayName} — disponível na Loja";
                UIFactory.Label(item, txt, 20, unlocked ? Color.white : Palette.TextDim,
                    new Vector2(0.03f, 0), new Vector2(0.66f, 1), TextAnchor.MiddleLeft);
                if (equipped)
                    UIFactory.Label(item, "EQUIPADO ✓", 20, Palette.Play, new Vector2(0.68f, 0), new Vector2(1, 1));
                else if (unlocked)
                {
                    var p = pet;
                    UIFactory.ButtonRect(item, "EQUIPAR", new Vector2(0.68f, 0.12f), new Vector2(0.98f, 0.88f),
                        Palette.UIAccent, () => { PetSystem.Equip(p.id); Refresh(); }, 18);
                }
            }

            // ----- Salvar / Voltar -----
            UIFactory.ButtonRect(_canvas.transform, "SALVAR E VOLTAR",
                new Vector2(0.05f, 0.06f), new Vector2(0.35f, 0.16f), Palette.Play, SaveAndExit, 28);
        }

        static string s_lockText(SkinDef skin)
        {
            if (!skin.shopAvailable) return "PASSE DE TEMPORADA";
            return skin.priceCrystals > 0 ? $"{skin.priceCrystals} cristais na Loja" : $"{skin.priceCoins} moedas na Loja";
        }

        void BuildCycler(RectTransform panel, string label, ref float y, int count,
            System.Func<int> get, System.Action<int> set)
        {
            float yMax = y;
            float yMin = y - 0.055f;
            y = yMin - 0.005f;

            // Wrap circular correto nas duas direções
            int Wrap(int v) => ((v % count) + count) % count;

            UIFactory.Label(panel, label, 22, Color.white,
                new Vector2(0.03f, yMin), new Vector2(0.5f, yMax), TextAnchor.MiddleLeft);
            UIFactory.ButtonRect(panel, "<", new Vector2(0.55f, yMin), new Vector2(0.65f, yMax),
                Palette.UICard, () => { set(Wrap(get() - 1)); Refresh(); }, 22);
            UIFactory.Label(panel, "", 22, Palette.TextDim,
                new Vector2(0.66f, yMin), new Vector2(0.84f, yMax)).text = (get() + 1) + "/" + count;
            UIFactory.ButtonRect(panel, ">", new Vector2(0.85f, yMin), new Vector2(0.95f, yMax),
                Palette.UICard, () => { set(Wrap(get() + 1)); Refresh(); }, 22);
        }

        void RebuildPreview()
        {
            if (_preview == null)
            {
                _preview = new GameObject("PreviewHero");
                _preview.transform.position = new Vector3(-1.5f, 0f, -1f);
                _preview.transform.rotation = Quaternion.Euler(0, 170, 0);
                _preview.AddComponent<PreviewSpin>();
            }
            PlayerAppearance.Build(_preview, SaveSystem.Data);
        }

        /// <summary>Reconstrói tela + preview após qualquer mudança.</summary>
        void Refresh()
        {
            SaveSystem.Data.playerName = _nameInput != null ? _nameInput.text : SaveSystem.Data.playerName;
            SaveSystem.SaveNow();
            SceneLoader.Load(SceneLoader.CharacterCustomization);
        }

        void SaveAndExit()
        {
            var d = SaveSystem.Data;
            if (_nameInput != null && !string.IsNullOrWhiteSpace(_nameInput.text))
                d.playerName = _nameInput.text.Trim();
            if (string.IsNullOrWhiteSpace(d.playerName)) d.playerName = "Jogador";
            d.characterCreated = true;
            SaveSystem.SaveNow();
            SceneLoader.Load(SceneLoader.MainMenu);
        }

        class PreviewSpin : MonoBehaviour
        {
            void Update()
            {
                // Arrastar na área esquerda gira o personagem
                if (Input.GetMouseButton(0) && Input.mousePosition.x < Screen.width * 0.5f
                    && !Player.InputManager.IsPointerOverUI())
                    transform.Rotate(0, -Input.GetAxis("Mouse X") * 8f, 0);
                else
                    transform.Rotate(0, 10f * Time.deltaTime, 0);
            }
        }
    }
}
