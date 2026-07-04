// Infinite Worlds - Aviso de interação ("Pressione E para..." / botão mobile).
using UnityEngine;
using UnityEngine.UI;

namespace InfiniteWorlds.UI
{
    public static class InteractionPrompt
    {
        static Text _text;
        static GameObject _panel;
        static float _hideAt;
        static PromptTicker _ticker;

        static void Ensure()
        {
            if (_panel != null) return;
            var canvas = UIFactory.CreateCanvas("PromptCanvas", sortOrder: 50);
            var panel = UIFactory.Panel(canvas.transform,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Color(0f, 0f, 0f, 0.6f));
            panel.sizeDelta = new Vector2(760, 60);
            panel.anchoredPosition = new Vector2(0, 200);
            _text = UIFactory.Label(panel, "", 26, Color.white, Vector2.zero, Vector2.one);
            _panel = panel.gameObject;
            _panel.SetActive(false);
            _ticker = canvas.gameObject.AddComponent<PromptTicker>();
        }

        /// <summary>Mostra o aviso; some sozinho se não for renovado a cada frame.</summary>
        public static void Show(string message)
        {
            Ensure();
            _text.text = message;
            _panel.SetActive(true);
            _hideAt = Time.unscaledTime + 0.15f;
        }

        public static void Hide()
        {
            if (_panel != null) _panel.SetActive(false);
        }

        class PromptTicker : MonoBehaviour
        {
            void Update()
            {
                if (_panel != null && _panel.activeSelf && Time.unscaledTime > _hideAt)
                    _panel.SetActive(false);
            }

            void OnDestroy()
            {
                _panel = null;
                _text = null;
            }
        }
    }
}
