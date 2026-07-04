// Infinite Worlds - Toast: mensagem rápida no topo da tela.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InfiniteWorlds.UI
{
    public class Toast : MonoBehaviour
    {
        static Toast _instance;

        Canvas _canvas;
        RectTransform _panel;
        Text _text;
        Coroutine _running;

        public static void Show(string message, float duration = 2.5f)
        {
            if (_instance == null)
            {
                var go = new GameObject("[Toast]");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<Toast>();
                _instance.BuildUI();
            }
            _instance.Display(message, duration);
        }

        void BuildUI()
        {
            _canvas = UIFactory.CreateCanvas("ToastCanvas", sortOrder: 100);
            _canvas.transform.SetParent(transform, false);
            DontDestroyOnLoad(_canvas.gameObject);
            _panel = UIFactory.Panel(_canvas.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Color(0f, 0f, 0f, 0.75f));
            _panel.sizeDelta = new Vector2(700, 70);
            _panel.anchoredPosition = new Vector2(0, -80);
            _text = UIFactory.Label(_panel, "", 28, Color.white, Vector2.zero, Vector2.one);
            _panel.gameObject.SetActive(false);
        }

        void Display(string message, float duration)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(Run(message, duration));
        }

        IEnumerator Run(string message, float duration)
        {
            _text.text = message;
            _panel.gameObject.SetActive(true);
            yield return new WaitForSeconds(duration);
            _panel.gameObject.SetActive(false);
        }
    }
}
