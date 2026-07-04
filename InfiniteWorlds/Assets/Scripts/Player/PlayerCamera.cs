// Infinite Worlds - Câmera orbital em terceira pessoa.
// PC: segurar botão direito do mouse para girar. Mobile: arrastar na metade direita da tela.
using UnityEngine;
using UnityEngine.EventSystems;

namespace InfiniteWorlds.Player
{
    public class PlayerCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 7f;
        public float height = 2f;
        public float sensitivity = 3f;
        public float minPitch = -20f;
        public float maxPitch = 65f;

        float _yaw = 0f;
        float _pitch = 25f;

        void LateUpdate()
        {
            if (target == null) return;

            if (InputManager.UseMobileControls) HandleTouch();
            else HandleMouse();

            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 focus = target.position + Vector3.up * height;
            Vector3 desired = focus - rot * Vector3.forward * distance;

            // Evita atravessar plataformas
            if (Physics.Raycast(focus, (desired - focus).normalized, out RaycastHit hit,
                    distance, ~0, QueryTriggerInteraction.Ignore))
                desired = hit.point + hit.normal * 0.3f;

            transform.position = Vector3.Lerp(transform.position, desired, 20f * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(focus - transform.position);
        }

        void HandleMouse()
        {
            if (Input.GetMouseButton(1)) // botão direito segura para girar
            {
                _yaw += Input.GetAxis("Mouse X") * sensitivity;
                _pitch -= Input.GetAxis("Mouse Y") * sensitivity;
                _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
            }
        }

        void HandleTouch()
        {
            foreach (Touch t in Input.touches)
            {
                // Só gira com toques na metade direita e fora da UI
                if (t.position.x < Screen.width * 0.45f) continue;
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId)) continue;
                if (t.phase == TouchPhase.Moved)
                {
                    _yaw += t.deltaPosition.x * 0.15f;
                    _pitch -= t.deltaPosition.y * 0.15f;
                    _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
                }
            }
        }
    }
}
