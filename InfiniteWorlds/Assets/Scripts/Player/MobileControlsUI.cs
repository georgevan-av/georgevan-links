// Infinite Worlds - Controles de toque: joystick + botões de pulo/ataque/interação/habilidade/correr.
// Criado apenas quando InputManager.UseMobileControls é verdadeiro.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.Player
{
    public class MobileControlsUI : MonoBehaviour
    {
        public static MobileControlsUI CreateIfNeeded(Transform canvasParent)
        {
            if (!InputManager.UseMobileControls) return null;

            var root = new GameObject("MobileControls", typeof(RectTransform));
            root.transform.SetParent(canvasParent, false);
            var rt = (RectTransform)root.transform;
            UIFactory.Place(rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var ui = root.AddComponent<MobileControlsUI>();
            ui.Build();
            return ui;
        }

        void Build()
        {
            // ----- Joystick (canto inferior esquerdo) -----
            var joyBg = UIFactory.Panel(transform,
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Color(1f, 1f, 1f, 0.15f), name: "Joystick");
            joyBg.sizeDelta = new Vector2(240, 240);
            joyBg.anchoredPosition = new Vector2(190, 190);

            var knob = UIFactory.Panel(joyBg,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Color(1f, 1f, 1f, 0.5f), name: "Knob");
            knob.sizeDelta = new Vector2(90, 90);

            var joystick = joyBg.gameObject.AddComponent<VirtualJoystick>();
            joystick.knob = knob;
            joystick.radius = 80f;

            // ----- Botões de ação (canto inferior direito) -----
            CreateActionButton("PULAR", new Vector2(-140, 150), new Color(0.3f, 0.85f, 0.4f, 0.85f),
                () => InputManager.QueueJump());
            CreateActionButton("ATACAR", new Vector2(-300, 110), new Color(0.95f, 0.4f, 0.35f, 0.85f),
                () => InputManager.QueueAttack());
            CreateActionButton("USAR", new Vector2(-160, 320), new Color(0.35f, 0.7f, 1f, 0.85f),
                () => InputManager.QueueInteract());
            CreateActionButton("PODER", new Vector2(-330, 270), new Color(0.8f, 0.5f, 1f, 0.85f),
                () => InputManager.QueueAbility());

            // Botão de correr (segurar)
            var sprint = UIFactory.Panel(transform,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Color(1f, 0.85f, 0.3f, 0.7f), name: "Correr");
            sprint.sizeDelta = new Vector2(110, 110);
            sprint.anchoredPosition = new Vector2(-470, 150);
            UIFactory.Label(sprint, "CORRER", 20, Color.black, Vector2.zero, Vector2.one);
            var holdBtn = sprint.gameObject.AddComponent<HoldButton>();
            holdBtn.onHoldChanged = held => InputManager.SprintHeldMobile = held;
        }

        void CreateActionButton(string label, Vector2 pos, Color color, System.Action onPress)
        {
            var btnRt = UIFactory.Panel(transform,
                new Vector2(1f, 0f), new Vector2(1f, 0f), color, name: label);
            btnRt.sizeDelta = new Vector2(130, 130);
            btnRt.anchoredPosition = pos;
            UIFactory.Label(btnRt, label, 22, Color.white, Vector2.zero, Vector2.one);

            var btn = btnRt.gameObject.AddComponent<Button>();
            btn.targetGraphic = btnRt.GetComponent<Image>();
            btn.onClick.AddListener(() => onPress());
        }

        /// <summary>Botão que reporta enquanto está pressionado (para correr).</summary>
        class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
        {
            public System.Action<bool> onHoldChanged;
            public void OnPointerDown(PointerEventData e) => onHoldChanged?.Invoke(true);
            public void OnPointerUp(PointerEventData e) => onHoldChanged?.Invoke(false);
        }
    }
}
