// Infinite Worlds - Fábrica de UI em runtime (uGUI).
// Toda a interface é construída por código: zero prefabs pesados, builds leves,
// e fácil de re-estilizar num único lugar.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InfiniteWorlds.UI
{
    public static class UIFactory
    {
        static Font _font;

        public static Font DefaultFont
        {
            get
            {
                if (_font == null)
                {
                    try { _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
                    catch { }
                    if (_font == null)
                    {
                        try { _font = Resources.GetBuiltinResource<Font>("Arial.ttf"); }
                        catch { }
                    }
                }
                return _font;
            }
        }

        /// <summary>Canvas em tela cheia com escala responsiva (referência 1920x1080).</summary>
        public static Canvas CreateCanvas(string name, int sortOrder = 0)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            EnsureEventSystem();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current == null && UnityEngine.Object.FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Place(RectTransform rt, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = oMin;
            rt.offsetMax = oMax;
        }

        /// <summary>Painel colorido (retângulo).</summary>
        public static RectTransform Panel(Transform parent, Vector2 aMin, Vector2 aMax, Color color,
            Vector2? oMin = null, Vector2? oMax = null, string name = "Panel")
        {
            var rt = NewRect(name, parent);
            Place(rt, aMin, aMax, oMin ?? Vector2.zero, oMax ?? Vector2.zero);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return rt;
        }

        /// <summary>Texto com fonte padrão.</summary>
        public static Text Label(Transform parent, string text, int size, Color color,
            Vector2 aMin, Vector2 aMax, TextAnchor anchor = TextAnchor.MiddleCenter,
            Vector2? oMin = null, Vector2? oMax = null, FontStyle style = FontStyle.Normal)
        {
            var rt = NewRect("Text", parent);
            Place(rt, aMin, aMax, oMin ?? Vector2.zero, oMax ?? Vector2.zero);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = DefaultFont;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>Botão com fundo colorido e texto.</summary>
        public static Button ButtonRect(Transform parent, string label, Vector2 aMin, Vector2 aMax,
            Color bg, Action onClick, int fontSize = 28, Color? textColor = null,
            Vector2? oMin = null, Vector2? oMax = null, string name = "Button")
        {
            var rt = NewRect(name, parent);
            Place(rt, aMin, aMax, oMin ?? Vector2.zero, oMax ?? Vector2.zero);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = bg;
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.1f, 1.1f, 1.1f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(() =>
            {
                Core.Sfx.Click();
                onClick?.Invoke();
            });
            Label(rt, label, fontSize, textColor ?? Color.white, Vector2.zero, Vector2.one);
            return btn;
        }

        /// <summary>Slider horizontal simples (0-1).</summary>
        public static Slider SliderBar(Transform parent, Vector2 aMin, Vector2 aMax,
            float value, Action<float> onChange, Vector2? oMin = null, Vector2? oMax = null)
        {
            var rt = NewRect("Slider", parent);
            Place(rt, aMin, aMax, oMin ?? Vector2.zero, oMax ?? Vector2.zero);

            var bg = Panel(rt, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.4f), name: "Background");

            var fillArea = NewRect("FillArea", rt);
            Place(fillArea, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
            var fill = Panel(fillArea, Vector2.zero, new Vector2(1, 1), Core.Palette.UIAccent, name: "Fill");

            var handleArea = NewRect("HandleArea", rt);
            Place(handleArea, Vector2.zero, Vector2.one, new Vector2(10, 0), new Vector2(-10, 0));
            var handle = Panel(handleArea, new Vector2(0, 0), new Vector2(0, 1), Color.white, name: "Handle");
            handle.sizeDelta = new Vector2(20, 0);

            var slider = rt.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            slider.onValueChanged.AddListener(v => onChange?.Invoke(v));
            return slider;
        }

        /// <summary>Campo de texto (InputField legado).</summary>
        public static InputField InputBox(Transform parent, string placeholder, Vector2 aMin, Vector2 aMax,
            Vector2? oMin = null, Vector2? oMax = null)
        {
            var rt = NewRect("Input", parent);
            Place(rt, aMin, aMax, oMin ?? Vector2.zero, oMax ?? Vector2.zero);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.12f);

            var ph = Label(rt, placeholder, 26, new Color(1f, 1f, 1f, 0.4f),
                Vector2.zero, Vector2.one, TextAnchor.MiddleLeft, new Vector2(14, 0), new Vector2(-14, 0));
            var txt = Label(rt, "", 26, Color.white,
                Vector2.zero, Vector2.one, TextAnchor.MiddleLeft, new Vector2(14, 0), new Vector2(-14, 0));
            txt.raycastTarget = false;
            ph.raycastTarget = false;
            txt.supportRichText = false;

            var input = rt.gameObject.AddComponent<InputField>();
            input.targetGraphic = img;
            input.textComponent = txt;
            input.placeholder = ph;
            input.characterLimit = 16;
            return input;
        }

        /// <summary>Lista vertical com scroll. Retorna o content para adicionar itens.</summary>
        public static RectTransform ScrollList(Transform parent, Vector2 aMin, Vector2 aMax,
            float itemHeight, Vector2? oMin = null, Vector2? oMax = null)
        {
            var rt = NewRect("ScrollView", parent);
            Place(rt, aMin, aMax, oMin ?? Vector2.zero, oMax ?? Vector2.zero);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.25f);

            var scroll = rt.gameObject.AddComponent<ScrollRect>();
            rt.gameObject.AddComponent<RectMask2D>();

            var content = NewRect("Content", rt);
            Place(content, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            content.pivot = new Vector2(0.5f, 1f);

            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.childControlHeight = false;
            layout.childControlWidth = true;

            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.content = content;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 25;
            return content;
        }

        /// <summary>Item de lista com altura fixa para usar dentro de ScrollList.</summary>
        public static RectTransform ListItem(Transform content, float height, Color color)
        {
            var rt = NewRect("Item", content);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height;
            le.preferredHeight = height;
            return rt;
        }
    }
}
