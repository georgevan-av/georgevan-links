// Infinite Worlds - Monta o visual do personagem com primitivas coloridas.
// A skin equipada define cores/chapéu; a personalização define cabelo, rosto, olhos etc.
// Substituir por modelos 3D reais é só trocar este builder (mesma interface).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Save;
using InfiniteWorlds.Skins;

namespace InfiniteWorlds.Player
{
    public static class PlayerAppearance
    {
        public static readonly Color[] SkinTones =
        {
            new Color(0.98f, 0.85f, 0.70f), new Color(0.90f, 0.70f, 0.52f),
            new Color(0.72f, 0.50f, 0.34f), new Color(0.48f, 0.32f, 0.22f)
        };

        public static readonly Color[] HairColors =
        {
            new Color(0.25f, 0.16f, 0.10f), new Color(0.95f, 0.85f, 0.45f),
            new Color(0.80f, 0.30f, 0.15f), new Color(0.15f, 0.15f, 0.18f),
            new Color(0.55f, 0.30f, 0.65f), new Color(0.30f, 0.60f, 0.90f)
        };

        public static readonly Color[] OutfitColors =
        {
            new Color(0.30f, 0.60f, 0.90f), new Color(0.90f, 0.35f, 0.35f),
            new Color(0.35f, 0.80f, 0.45f), new Color(0.95f, 0.75f, 0.25f),
            new Color(0.70f, 0.40f, 0.90f), new Color(0.95f, 0.55f, 0.75f)
        };

        static Material Mat(Color c)
        {
            var m = new Material(Shader.Find("Standard"));
            m.color = c;
            return m;
        }

        static GameObject Prim(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color color, string name)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            // Remove o collider das partes visuais (o CharacterController cuida da física)
            var col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Mat(color);
            return go;
        }

        /// <summary>(Re)constrói o modelo do personagem como filho "Model" do root.</summary>
        public static GameObject Build(GameObject root, SaveData d)
        {
            var old = root.transform.Find("Model");
            if (old != null) Object.Destroy(old.gameObject);

            var skin = SkinSystem.Get(d.equippedSkin);
            var model = new GameObject("Model");
            model.transform.SetParent(root.transform, false);
            var t = model.transform;

            Color skinTone = SkinTones[Mathf.Clamp(d.skinToneIndex, 0, SkinTones.Length - 1)];
            Color hairColor = HairColors[Mathf.Clamp(d.hairColorIndex, 0, HairColors.Length - 1)];
            // A skin manda na cor da roupa; a skin padrão usa a cor escolhida na personalização
            Color outfit = skin.id == "aventureiro"
                ? OutfitColors[Mathf.Clamp(d.outfitIndex, 0, OutfitColors.Length - 1)]
                : skin.primary;

            // Corpo (estilo 0 = mais largo, estilo 1 = mais fino)
            float bodyWidth = d.styleIndex == 0 ? 0.62f : 0.52f;
            Prim(PrimitiveType.Capsule, t, new Vector3(0, 0.95f, 0), new Vector3(bodyWidth, 0.62f, bodyWidth), outfit, "Corpo");
            // Detalhe da roupa (cinto)
            Prim(PrimitiveType.Cube, t, new Vector3(0, 0.85f, 0), new Vector3(bodyWidth + 0.06f, 0.10f, bodyWidth + 0.06f), skin.secondary, "Cinto");

            // Cabeça
            Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.72f, 0), Vector3.one * 0.52f, skinTone, "Cabeca");

            // Cabelo (4 estilos)
            switch (d.hairIndex)
            {
                case 0: Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.92f, -0.03f), new Vector3(0.55f, 0.28f, 0.55f), hairColor, "Cabelo"); break;
                case 1: Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.98f, 0), new Vector3(0.40f, 0.42f, 0.40f), hairColor, "Cabelo"); break;
                case 2:
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.90f, -0.05f), new Vector3(0.56f, 0.24f, 0.56f), hairColor, "Cabelo");
                    Prim(PrimitiveType.Capsule, t, new Vector3(0, 1.55f, -0.28f), new Vector3(0.16f, 0.30f, 0.16f), hairColor, "RaboDeCavalo");
                    break;
                default: break; // 3 = careca
            }

            // Olhos (3 formatos)
            float eyeScale = d.eyeIndex == 0 ? 0.09f : d.eyeIndex == 1 ? 0.12f : 0.07f;
            Color eyeColor = d.eyeIndex == 2 ? new Color(0.2f, 0.5f, 0.9f) : new Color(0.08f, 0.08f, 0.10f);
            Prim(PrimitiveType.Sphere, t, new Vector3(-0.11f, 1.76f, 0.22f), Vector3.one * eyeScale, eyeColor, "OlhoE");
            Prim(PrimitiveType.Sphere, t, new Vector3(0.11f, 1.76f, 0.22f), Vector3.one * eyeScale, eyeColor, "OlhoD");

            // Boca/rosto (3 variações)
            if (d.faceIndex == 0)
                Prim(PrimitiveType.Cube, t, new Vector3(0, 1.62f, 0.24f), new Vector3(0.16f, 0.03f, 0.04f), new Color(0.6f, 0.2f, 0.2f), "Boca");
            else if (d.faceIndex == 1)
                Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.62f, 0.24f), new Vector3(0.10f, 0.08f, 0.05f), new Color(0.6f, 0.2f, 0.2f), "Boca");
            // faceIndex 2 = sem boca visível (carinha misteriosa)

            // Braços
            Prim(PrimitiveType.Capsule, t, new Vector3(-(bodyWidth / 2f + 0.12f), 1.05f, 0), new Vector3(0.16f, 0.34f, 0.16f), outfit, "BracoE");
            Prim(PrimitiveType.Capsule, t, new Vector3(bodyWidth / 2f + 0.12f, 1.05f, 0), new Vector3(0.16f, 0.34f, 0.16f), outfit, "BracoD");

            // Pernas
            Prim(PrimitiveType.Capsule, t, new Vector3(-0.15f, 0.35f, 0), new Vector3(0.18f, 0.32f, 0.18f), skin.secondary, "PernaE");
            Prim(PrimitiveType.Capsule, t, new Vector3(0.15f, 0.35f, 0), new Vector3(0.18f, 0.32f, 0.18f), skin.secondary, "PernaD");

            // Chapéu da skin
            BuildHat(t, skin.hat, skin.primary, skin.secondary);

            // Acessório extra da personalização (mochila/capa/óculos)
            switch (d.accessoryIndex)
            {
                case 1: Prim(PrimitiveType.Cube, t, new Vector3(0, 1.1f, -0.32f), new Vector3(0.4f, 0.5f, 0.18f), skin.secondary, "Mochila"); break;
                case 2: Prim(PrimitiveType.Cube, t, new Vector3(0, 1.75f, 0.25f), new Vector3(0.34f, 0.08f, 0.06f), new Color(0.1f, 0.1f, 0.12f), "Oculos"); break;
                case 3: Prim(PrimitiveType.Cube, t, new Vector3(0, 1.0f, -0.34f), new Vector3(0.5f, 0.9f, 0.05f), skin.secondary, "Capa"); break;
                default: break;
            }

            return model;
        }

        static void BuildHat(Transform t, HatType hat, Color primary, Color secondary)
        {
            switch (hat)
            {
                case HatType.Bandana:
                    Prim(PrimitiveType.Cube, t, new Vector3(0, 1.88f, 0), new Vector3(0.56f, 0.10f, 0.56f), secondary, "Bandana");
                    break;
                case HatType.ChapeuPirata:
                    Prim(PrimitiveType.Cube, t, new Vector3(0, 1.98f, 0), new Vector3(0.75f, 0.10f, 0.55f), new Color(0.12f, 0.10f, 0.10f), "AbaPirata");
                    Prim(PrimitiveType.Cube, t, new Vector3(0, 2.10f, 0), new Vector3(0.45f, 0.18f, 0.40f), new Color(0.12f, 0.10f, 0.10f), "CopaPirata");
                    break;
                case HatType.CapuzNinja:
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.80f, -0.04f), new Vector3(0.60f, 0.55f, 0.60f), primary, "Capuz");
                    break;
                case HatType.ChapeuDeMago:
                    Prim(PrimitiveType.Cylinder, t, new Vector3(0, 1.98f, 0), new Vector3(0.70f, 0.03f, 0.70f), primary, "AbaMago");
                    Prim(PrimitiveType.Cylinder, t, new Vector3(0, 2.25f, 0), new Vector3(0.28f, 0.30f, 0.28f), primary, "ConeMago");
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 2.58f, 0), Vector3.one * 0.12f, secondary, "EstrelaMago");
                    break;
                case HatType.CapaceteAstronauta:
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.74f, 0), Vector3.one * 0.68f, new Color(0.85f, 0.92f, 1f, 1f), "CapaceteVidro");
                    break;
                case HatType.Capacete:
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.82f, 0), new Vector3(0.58f, 0.45f, 0.58f), primary, "Capacete");
                    Prim(PrimitiveType.Cube, t, new Vector3(0, 2.06f, 0), new Vector3(0.06f, 0.18f, 0.30f), secondary, "Crista");
                    break;
                case HatType.AntenaRobo:
                    Prim(PrimitiveType.Cylinder, t, new Vector3(0, 2.10f, 0), new Vector3(0.04f, 0.15f, 0.04f), secondary, "Antena");
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 2.28f, 0), Vector3.one * 0.10f, secondary, "AntenaPonta");
                    break;
                case HatType.GorroDeGelo:
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 1.94f, 0), new Vector3(0.56f, 0.35f, 0.56f), primary, "Gorro");
                    Prim(PrimitiveType.Sphere, t, new Vector3(0, 2.16f, 0), Vector3.one * 0.14f, Color.white, "Pompom");
                    break;
            }
        }
    }
}
