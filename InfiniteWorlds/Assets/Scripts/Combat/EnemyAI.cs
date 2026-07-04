// Infinite Worlds - Inimigo leve com patrulha, perseguição e ataque de contato.
// Usa pooling (Pool.Release) e solta moedas ao ser derrotado.
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Levels;

namespace InfiniteWorlds.Combat
{
    public class EnemyAI : MonoBehaviour
    {
        public const string PoolKey = "enemy";

        public float patrolRadius = 3f;
        public float aggroRange = 6f;
        public float leashRange = 9f;
        public float moveSpeed = 2.5f;
        public float chaseSpeed = 4f;
        public int touchDamage = 1;
        public int coinDrop = 4;
        public int maxHP = 3;

        Vector3 _spawnPos;
        Vector3 _patrolTarget;
        float _attackCooldown;
        int _hp;
        Transform _player;

        public void Setup(Vector3 spawnPos, Color color)
        {
            _spawnPos = spawnPos;
            transform.position = spawnPos;
            _hp = maxHP;
            _attackCooldown = 0f;
            PickPatrolTarget();

            var rend = GetComponentInChildren<Renderer>();
            if (rend != null) rend.material.color = color;
        }

        void Update()
        {
            if (_player == null)
            {
                var pgo = GameObject.FindGameObjectWithTag("Player");
                if (pgo != null) _player = pgo.transform;
                else return;
            }

            _attackCooldown -= Time.deltaTime;

            float distToPlayer = Vector3.Distance(transform.position, _player.position);
            float distFromSpawn = Vector3.Distance(transform.position, _spawnPos);

            Vector3 target;
            float speed;
            if (distToPlayer < aggroRange && distFromSpawn < leashRange)
            {
                target = _player.position; // persegue
                speed = chaseSpeed;

                // Ataque de contato
                if (distToPlayer < 1.4f && _attackCooldown <= 0f)
                {
                    _attackCooldown = 1.2f;
                    var hp = _player.GetComponent<Health>();
                    if (hp != null && hp.Damage(touchDamage)) Sfx.Hit();
                }
            }
            else
            {
                if (Vector3.Distance(transform.position, _patrolTarget) < 0.5f) PickPatrolTarget();
                target = _patrolTarget;
                speed = moveSpeed;
            }

            // Movimento simples no plano (inimigos vivem em cima das plataformas)
            Vector3 dir = target - transform.position;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.05f)
            {
                dir.Normalize();
                transform.position += dir * speed * Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(dir), 8f * Time.deltaTime);
            }
        }

        void PickPatrolTarget()
        {
            Vector2 rnd = Random.insideUnitCircle * patrolRadius;
            _patrolTarget = _spawnPos + new Vector3(rnd.x, 0, rnd.y);
        }

        /// <summary>Recebe dano do jogador (com pequeno empurrão).</summary>
        public void TakeHit(int damage, Vector3 attackerPos)
        {
            _hp -= damage;
            Vector3 knock = (transform.position - attackerPos).normalized * 0.8f;
            knock.y = 0;
            transform.position += knock;

            if (_hp <= 0) Die();
        }

        void Die()
        {
            Sfx.Hit();
            GameEvents.RaiseEnemyDefeated();
            // Solta moedas em volta
            for (int i = 0; i < coinDrop; i++)
            {
                Vector2 rnd = Random.insideUnitCircle * 1.2f;
                Coin.Spawn(transform.position + new Vector3(rnd.x, 0.6f, rnd.y));
            }
            Pool.Release(PoolKey, gameObject);
        }

        /// <summary>Cria (ou reusa do pool) um inimigo estilizado.</summary>
        public static EnemyAI Spawn(Vector3 pos, Color color)
        {
            var go = Pool.Get(PoolKey, () =>
            {
                var root = new GameObject("Inimigo");
                var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                body.name = "Corpo";
                body.transform.SetParent(root.transform, false);
                body.transform.localPosition = new Vector3(0, 0.7f, 0);
                body.transform.localScale = new Vector3(0.8f, 0.7f, 0.8f);
                // Olhos bravos
                foreach (float x in new[] { -0.18f, 0.18f })
                {
                    var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    Object.Destroy(eye.GetComponent<Collider>());
                    eye.transform.SetParent(root.transform, false);
                    eye.transform.localPosition = new Vector3(x, 1.0f, 0.3f);
                    eye.transform.localScale = Vector3.one * 0.14f;
                    eye.GetComponent<Renderer>().material.color = Color.red;
                }
                root.AddComponent<EnemyAI>();
                return root;
            });
            var ai = go.GetComponent<EnemyAI>();
            ai.Setup(pos, color);
            return ai;
        }
    }
}
