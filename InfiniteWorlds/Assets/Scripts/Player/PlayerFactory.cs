// Infinite Worlds - Cria o jogador completo em runtime (modelo, controles, câmera, pet, HUD).
using UnityEngine;
using InfiniteWorlds.Combat;
using InfiniteWorlds.Multiplayer;
using InfiniteWorlds.Pets;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Player
{
    public static class PlayerFactory
    {
        /// <summary>Cria o jogador na posição dada, com câmera orbital e pet equipado.</summary>
        public static GameObject Create(Vector3 position)
        {
            InputManager.Reset();
            PetPerks.Recompute();

            var root = new GameObject("Player");
            root.tag = "Player";
            root.transform.position = position;

            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.9f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0, 1.0f, 0);

            var controller = root.AddComponent<PlayerController>();
            root.AddComponent<PlayerCombat>();
            var hp = root.AddComponent<Health>();
            hp.maxHP = 5;

            // Visual do personagem conforme a personalização + skin equipada
            PlayerAppearance.Build(root, SaveSystem.Data);

            // Nome flutuante (visível no multiplayer)
            PlayerNameTag.Attach(root.transform, SaveSystem.Data.playerName);

            // Câmera orbital (reusa a Main Camera da cena)
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            var orbit = cam.GetComponent<PlayerCamera>();
            if (orbit == null) orbit = cam.gameObject.AddComponent<PlayerCamera>();
            orbit.target = root.transform;
            controller.cameraTransform = cam.transform;

            // Pet equipado seguindo o jogador
            PetFollower.SpawnFor(root.transform);

            return root;
        }
    }
}
