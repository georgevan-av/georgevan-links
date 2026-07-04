// Infinite Worlds - Camada de entrada unificada (mobile + PC).
// PC:     WASD move, Espaço pula, Mouse (botão direito) gira câmera,
//         Clique esquerdo ataca, E interage, Shift corre, Q habilidade.
// Mobile: Joystick virtual + botões (pulo, ataque, interação, habilidade).
using UnityEngine;
using UnityEngine.EventSystems;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Player
{
    public static class InputManager
    {
        // Definidos pela UI mobile
        public static Vector2 JoystickInput;
        public static bool SprintHeldMobile;

        static bool _jumpQueued, _attackQueued, _interactQueued, _abilityQueued;

        public static bool UseMobileControls =>
            Application.isMobilePlatform || SaveSystem.Data.forceMobileControls;

        // Chamados pelos botões mobile
        public static void QueueJump() => _jumpQueued = true;
        public static void QueueAttack() => _attackQueued = true;
        public static void QueueInteract() => _interactQueued = true;
        public static void QueueAbility() => _abilityQueued = true;

        static bool Consume(ref bool flag)
        {
            if (!flag) return false;
            flag = false;
            return true;
        }

        public static Vector2 Move =>
            UseMobileControls
                ? JoystickInput
                : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        public static bool JumpPressed =>
            UseMobileControls ? Consume(ref _jumpQueued) : Input.GetKeyDown(KeyCode.Space);

        public static bool AttackPressed =>
            UseMobileControls
                ? Consume(ref _attackQueued)
                : Input.GetMouseButtonDown(0) && !IsPointerOverUI();

        public static bool InteractPressed =>
            UseMobileControls ? Consume(ref _interactQueued) : Input.GetKeyDown(KeyCode.E);

        public static bool AbilityPressed =>
            UseMobileControls ? Consume(ref _abilityQueued) : Input.GetKeyDown(KeyCode.Q);

        public static bool SprintHeld =>
            UseMobileControls ? SprintHeldMobile : Input.GetKey(KeyCode.LeftShift);

        public static bool IsPointerOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        /// <summary>Limpa entradas pendentes (ex.: ao trocar de cena).</summary>
        public static void Reset()
        {
            JoystickInput = Vector2.zero;
            SprintHeldMobile = false;
            _jumpQueued = _attackQueued = _interactQueued = _abilityQueued = false;
        }
    }
}
