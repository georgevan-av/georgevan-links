// Infinite Worlds - Controle do personagem (CharacterController).
// Movimento relativo à câmera, pulo duplo (parkour leve), corrida, coyote time.
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movimento")]
        public float walkSpeed = 6f;
        public float sprintMultiplier = 1.5f;
        public float jumpHeight = 2.2f;
        public float gravity = -22f;
        public float rotationSpeed = 12f;

        [HideInInspector] public Transform cameraTransform;
        [HideInInspector] public Vector3 lastGroundedPosition; // usado como checkpoint

        CharacterController _cc;
        Vector3 _velocity;
        float _coyoteTimer;
        int _jumpsUsed;
        const int MaxJumps = 2; // pulo duplo = parkour leve

        // Plataforma móvel que está carregando o jogador
        Transform _movingPlatform;
        Vector3 _platformLastPos;

        public bool IsGrounded => _cc.isGrounded;
        public bool InputEnabled = true;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            lastGroundedPosition = transform.position;
        }

        void Update()
        {
            if (_cc == null || !_cc.enabled) return;

            // Acompanha plataforma móvel
            Vector3 platformDelta = Vector3.zero;
            if (_movingPlatform != null)
            {
                platformDelta = _movingPlatform.position - _platformLastPos;
                _platformLastPos = _movingPlatform.position;
            }

            Vector2 input = InputEnabled ? InputManager.Move : Vector2.zero;
            input = Vector2.ClampMagnitude(input, 1f);

            // Direção relativa à câmera (apenas yaw)
            Vector3 move = Vector3.zero;
            if (input.sqrMagnitude > 0.001f)
            {
                Vector3 fwd = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
                Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
                fwd.y = 0; right.y = 0;
                fwd.Normalize(); right.Normalize();
                move = fwd * input.y + right * input.x;

                // Gira o personagem na direção do movimento
                Quaternion target = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
            }

            float speed = walkSpeed * (InputManager.SprintHeld ? sprintMultiplier : 1f);

            // Chão / coyote time
            if (_cc.isGrounded)
            {
                _coyoteTimer = 0.15f;
                _jumpsUsed = 0;
                if (_velocity.y < 0) _velocity.y = -2f;
                lastGroundedPosition = transform.position;
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }

            // Pulo (com pulo duplo)
            if (InputEnabled && InputManager.JumpPressed)
            {
                bool canFirstJump = _cc.isGrounded || _coyoteTimer > 0f;
                if (canFirstJump || _jumpsUsed < MaxJumps)
                {
                    if (!canFirstJump && _jumpsUsed == 0) _jumpsUsed = 1; // caiu sem pular
                    _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                    _jumpsUsed++;
                    _coyoteTimer = 0f;
                    Sfx.Jump();
                }
            }

            _velocity.y += gravity * Time.deltaTime;

            Vector3 motion = move * speed + Vector3.up * _velocity.y;
            _cc.Move(motion * Time.deltaTime + platformDelta);
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            // Detecta plataformas móveis para "grudar" o jogador nelas
            if (hit.moveDirection.y < -0.3f || hit.normal.y > 0.5f)
            {
                if (hit.collider.CompareTag("MovingPlatform"))
                {
                    if (_movingPlatform != hit.collider.transform)
                    {
                        _movingPlatform = hit.collider.transform;
                        _platformLastPos = _movingPlatform.position;
                    }
                }
                else
                {
                    _movingPlatform = null;
                }
            }
        }

        /// <summary>Teleporta com segurança (desativa o CharacterController durante o move).</summary>
        public void TeleportTo(Vector3 position)
        {
            _cc.enabled = false;
            transform.position = position;
            _velocity = Vector3.zero;
            _movingPlatform = null;
            _cc.enabled = true;
        }
    }
}
