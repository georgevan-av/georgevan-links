// Infinite Worlds - Emotes simples: balão de texto sobre o jogador.
// Vai pela camada de rede (INetworkService), então já funciona online no futuro.
using System.Collections;
using UnityEngine;

namespace InfiniteWorlds.Multiplayer
{
    public class EmoteController : MonoBehaviour
    {
        public static readonly string[] Emotes = { "Oi!", ":D", "GG!", "<3", "Vamos!" };

        Transform _owner;
        GameObject _currentBubble;

        public static EmoteController Attach(Transform owner)
        {
            var go = new GameObject("EmoteController");
            go.transform.SetParent(owner, false);
            var ec = go.AddComponent<EmoteController>();
            ec._owner = owner;
            NetworkHub.Service.EmoteReceived += ec.OnEmote;
            return ec;
        }

        void OnDestroy()
        {
            NetworkHub.Service.EmoteReceived -= OnEmote;
        }

        void OnEmote(string playerName, string emote)
        {
            // No modo local só existe o próprio jogador; online, cada avatar mostra o seu
            if (_currentBubble != null) Destroy(_currentBubble);
            StartCoroutine(ShowBubble(emote));
        }

        IEnumerator ShowBubble(string emote)
        {
            _currentBubble = new GameObject("EmoteBubble");
            _currentBubble.transform.SetParent(_owner, false);
            _currentBubble.transform.localPosition = new Vector3(0, 3.1f, 0);

            var tm = _currentBubble.AddComponent<TextMesh>();
            tm.text = emote;
            tm.characterSize = 0.16f;
            tm.fontSize = 52;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = new Color(1f, 0.9f, 0.3f);
            _currentBubble.AddComponent<PlayerNameTag>(); // reusa o billboard

            float t = 0f;
            while (t < 2f && _currentBubble != null)
            {
                t += Time.deltaTime;
                _currentBubble.transform.localPosition = new Vector3(0, 3.1f + t * 0.2f, 0);
                yield return null;
            }
            if (_currentBubble != null) Destroy(_currentBubble);
        }
    }
}
