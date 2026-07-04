// Infinite Worlds - Baú de tesouro (interagir com E / botão de interação).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Player;

namespace InfiniteWorlds.Levels
{
    public class TreasureChest : MonoBehaviour
    {
        public int coinsInside = 25;
        public bool isSecret = true;

        bool _opened;
        bool _playerNear;
        GameObject _lid;

        public static TreasureChest Create(Vector3 pos, bool secret = true)
        {
            var root = new GameObject("Bau");
            root.transform.position = pos;

            var baseBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseBox.name = "Base";
            baseBox.transform.SetParent(root.transform, false);
            baseBox.transform.localPosition = new Vector3(0, 0.3f, 0);
            baseBox.transform.localScale = new Vector3(1f, 0.6f, 0.7f);
            baseBox.GetComponent<Renderer>().material.color = new Color(0.5f, 0.32f, 0.15f);

            var lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lid.name = "Tampa";
            Object.Destroy(lid.GetComponent<Collider>());
            lid.transform.SetParent(root.transform, false);
            lid.transform.localPosition = new Vector3(0, 0.68f, 0);
            lid.transform.localScale = new Vector3(1.05f, 0.18f, 0.75f);
            lid.GetComponent<Renderer>().material.color = Palette.Gold;

            var trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 2.2f;

            var chest = root.AddComponent<TreasureChest>();
            chest.isSecret = secret;
            chest._lid = lid;
            return chest;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) _playerNear = true;
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player")) _playerNear = false;
        }

        void Update()
        {
            if (_opened || !_playerNear) return;

            // Aviso do pet Coruja
            if (Pets.PetPerks.ChestDetector)
                UI.InteractionPrompt.Show("Sua coruja encontrou um baú! Pressione E / Interagir");
            else
                UI.InteractionPrompt.Show("Pressione E / Interagir para abrir o baú");

            if (InputManager.InteractPressed) Open();
        }

        void Open()
        {
            _opened = true;
            UI.InteractionPrompt.Hide();
            Sfx.Open();
            if (_lid != null) _lid.transform.localRotation = Quaternion.Euler(-60, 0, 0);

            GameEvents.RaiseChestOpened();
            if (isSecret) GameEvents.RaiseSecretFound();

            var lm = LevelManager.I;
            if (lm != null) lm.OnChestOpened(isSecret);

            // Explosão de moedas
            for (int i = 0; i < coinsInside / 5; i++)
            {
                Vector2 rnd = Random.insideUnitCircle * 1.5f;
                var coin = Coin.Spawn(transform.position + new Vector3(rnd.x, 0.8f, rnd.y));
                coin.value = 5;
            }
        }
    }
}
