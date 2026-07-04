// Infinite Worlds - Nome flutuante sobre a cabeça do jogador (visível no multiplayer).
using UnityEngine;

namespace InfiniteWorlds.Multiplayer
{
    public class PlayerNameTag : MonoBehaviour
    {
        void LateUpdate()
        {
            // Sempre de frente para a câmera
            var cam = Camera.main;
            if (cam != null)
                transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);
        }

        public static PlayerNameTag Attach(Transform owner, string playerName)
        {
            if (string.IsNullOrEmpty(playerName)) playerName = "Jogador";
            var go = new GameObject("NameTag");
            go.transform.SetParent(owner, false);
            go.transform.localPosition = new Vector3(0, 2.6f, 0);

            var tm = go.AddComponent<TextMesh>();
            tm.text = playerName;
            tm.characterSize = 0.12f;
            tm.fontSize = 48;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;

            return go.AddComponent<PlayerNameTag>();
        }
    }
}
