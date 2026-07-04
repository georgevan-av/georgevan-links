// Infinite Worlds - Base dos chefes de bioma.
// Todo chefe tem: barra de vida (LevelHUD), 3 padrões de ataque e fase final enfurecida (<35% HP).
using System;
using System.Collections;
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Combat
{
    public abstract class BossBase : MonoBehaviour
    {
        [Header("Chefe")]
        public string bossId;
        public string displayName;
        public int maxHP = 40;
        public float moveSpeed = 2f;

        public int Current { get; private set; }
        public bool IsDead => Current <= 0;
        public bool Enraged => Current > 0 && Current <= maxHP * 0.35f; // fase final mais difícil

        public event Action<BossBase> OnDefeated;
        public event Action<BossBase> OnDamaged;

        protected Transform Player
        {
            get
            {
                var go = GameObject.FindGameObjectWithTag("Player");
                return go != null ? go.transform : null;
            }
        }

        protected Color BossColor = Color.white;
        float _hitFlash;

        protected virtual void Start()
        {
            Current = maxHP;
            StartCoroutine(AttackLoop());
        }

        protected virtual void Update()
        {
            // Olha para o jogador e se aproxima devagar
            var p = Player;
            if (p == null || IsDead) return;
            Vector3 dir = p.position - transform.position;
            dir.y = 0;
            if (dir.sqrMagnitude > 4f)
                transform.position += dir.normalized * moveSpeed * (Enraged ? 1.5f : 1f) * Time.deltaTime;
            if (dir.sqrMagnitude > 0.1f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(dir.normalized), 4f * Time.deltaTime);
        }

        IEnumerator AttackLoop()
        {
            yield return new WaitForSeconds(2f); // tempo para o jogador se situar
            int pattern = 0;
            while (!IsDead)
            {
                // Alterna entre os 3 padrões; enfurecido ataca mais rápido
                switch (pattern % 3)
                {
                    case 0: yield return Pattern1(); break;
                    case 1: yield return Pattern2(); break;
                    case 2: yield return Pattern3(); break;
                }
                pattern++;
                yield return new WaitForSeconds(Enraged ? 1.2f : 2.5f);
            }
        }

        /// <summary>Padrões de ataque — implementados por cada chefe.</summary>
        protected abstract IEnumerator Pattern1();
        protected abstract IEnumerator Pattern2();
        protected abstract IEnumerator Pattern3();

        public void TakeHit(int damage)
        {
            if (IsDead) return;
            Current = Mathf.Max(0, Current - damage);
            OnDamaged?.Invoke(this);
            StartCoroutine(HitFlash());
            if (Current == 0)
            {
                StopAllCoroutines();
                GameEvents.RaiseBossDefeated(bossId);
                OnDefeated?.Invoke(this);
                StartCoroutine(DeathSequence());
            }
        }

        IEnumerator HitFlash()
        {
            foreach (var r in GetComponentsInChildren<Renderer>()) r.material.color = Color.white;
            yield return new WaitForSeconds(0.08f);
            if (!IsDead) Recolor();
        }

        protected abstract void Recolor();

        IEnumerator DeathSequence()
        {
            Sfx.Win();
            float t = 0f;
            Vector3 start = transform.localScale;
            while (t < 1f)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(start, Vector3.zero, t);
                transform.Rotate(0, 360f * Time.deltaTime, 0);
                yield return null;
            }
            gameObject.SetActive(false);
        }

        // ---------- Ferramentas compartilhadas pelos padrões ----------

        /// <summary>Telegrafa uma área e depois causa dano a quem estiver nela.</summary>
        protected IEnumerator SlamArea(Vector3 center, float radius, int damage, float telegraphTime)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(marker.GetComponent<Collider>());
            marker.transform.position = center + Vector3.up * 0.05f;
            marker.transform.localScale = new Vector3(radius * 2f, 0.03f, radius * 2f);
            marker.GetComponent<Renderer>().material.color = new Color(1f, 0.3f, 0.2f, 1f);

            yield return new WaitForSeconds(telegraphTime);

            var p = Player;
            if (p != null)
            {
                Vector3 flat = p.position - center;
                flat.y = 0;
                if (flat.magnitude <= radius)
                {
                    var hp = p.GetComponent<Health>();
                    if (hp != null && hp.Damage(damage)) Sfx.Hit();
                }
            }
            Destroy(marker);
        }

        /// <summary>Dispara um leque de projéteis na direção do jogador.</summary>
        protected void FireFan(int count, float spreadDegrees, float speed, int damage)
        {
            var p = Player;
            if (p == null) return;
            Vector3 origin = transform.position + Vector3.up * 1.5f;
            Vector3 baseDir = (p.position + Vector3.up - origin).normalized;
            for (int i = 0; i < count; i++)
            {
                float angle = count == 1 ? 0f : -spreadDegrees / 2f + spreadDegrees * i / (count - 1);
                Vector3 dir = Quaternion.Euler(0, angle, 0) * baseDir;
                Projectile.Spawn(origin, dir, speed, damage, BossColor);
            }
        }

        /// <summary>Investida na direção do jogador.</summary>
        protected IEnumerator Charge(float speed, int damage, float duration)
        {
            var p = Player;
            if (p == null) yield break;
            Vector3 dir = (p.position - transform.position);
            dir.y = 0;
            dir.Normalize();
            float t = 0f;
            bool hitDone = false;
            while (t < duration)
            {
                t += Time.deltaTime;
                transform.position += dir * speed * Time.deltaTime;
                if (!hitDone && p != null &&
                    Vector3.Distance(transform.position, p.position) < 2.2f)
                {
                    var hp = p.GetComponent<Health>();
                    if (hp != null && hp.Damage(damage)) { Sfx.Hit(); hitDone = true; }
                }
                yield return null;
            }
        }
    }
}
