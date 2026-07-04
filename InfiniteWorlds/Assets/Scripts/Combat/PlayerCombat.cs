// Infinite Worlds - Combate simples do jogador.
// Ataque: golpe em área na frente. Habilidade: giro que atinge ao redor (cooldown).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Player;

namespace InfiniteWorlds.Combat
{
    public class PlayerCombat : MonoBehaviour
    {
        public float attackRange = 1.8f;
        public int attackDamage = 1;
        public float attackCooldown = 0.4f;

        public float abilityRadius = 3.5f;
        public int abilityDamage = 2;
        public float abilityCooldown = 8f;

        float _nextAttack;
        float _nextAbility;

        public float AbilityCooldownRemaining => Mathf.Max(0f, _nextAbility - Time.time);

        void Update()
        {
            if (InputManager.AttackPressed && Time.time >= _nextAttack)
            {
                _nextAttack = Time.time + attackCooldown;
                DoAttack();
            }

            if (InputManager.AbilityPressed && Time.time >= _nextAbility)
            {
                _nextAbility = Time.time + abilityCooldown;
                DoAbility();
            }
        }

        void DoAttack()
        {
            Sfx.Hit();
            // Efeito visual rápido do golpe
            StartCoroutine(SwingEffect());
            Vector3 center = transform.position + transform.forward * attackRange * 0.6f + Vector3.up;
            foreach (var col in Physics.OverlapSphere(center, attackRange * 0.7f))
            {
                var enemy = col.GetComponentInParent<EnemyAI>();
                if (enemy != null) enemy.TakeHit(attackDamage, transform.position);
                var boss = col.GetComponentInParent<BossBase>();
                if (boss != null) boss.TakeHit(attackDamage);
            }
        }

        void DoAbility()
        {
            Sfx.Open();
            StartCoroutine(SpinEffect());
            foreach (var col in Physics.OverlapSphere(transform.position, abilityRadius))
            {
                var enemy = col.GetComponentInParent<EnemyAI>();
                if (enemy != null) enemy.TakeHit(abilityDamage, transform.position);
                var boss = col.GetComponentInParent<BossBase>();
                if (boss != null) boss.TakeHit(abilityDamage);
            }
        }

        System.Collections.IEnumerator SwingEffect()
        {
            // "Lâmina" de energia que aparece por instantes na frente do jogador
            var fx = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(fx.GetComponent<Collider>());
            fx.transform.SetParent(transform, false);
            fx.transform.localPosition = new Vector3(0, 1.1f, 0.9f);
            fx.transform.localScale = new Vector3(1.4f, 0.08f, 0.5f);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(1f, 1f, 0.5f, 1f);
            fx.GetComponent<Renderer>().sharedMaterial = mat;
            yield return new WaitForSeconds(0.12f);
            Destroy(fx);
        }

        System.Collections.IEnumerator SpinEffect()
        {
            var fx = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(fx.GetComponent<Collider>());
            fx.transform.position = transform.position + Vector3.up * 0.2f;
            fx.transform.localScale = new Vector3(abilityRadius * 2f, 0.05f, abilityRadius * 2f);
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.4f, 0.8f, 1f, 1f);
            fx.GetComponent<Renderer>().sharedMaterial = mat;
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                fx.transform.localScale = Vector3.Lerp(
                    new Vector3(0.5f, 0.05f, 0.5f),
                    new Vector3(abilityRadius * 2f, 0.05f, abilityRadius * 2f), t / 0.3f);
                yield return null;
            }
            Destroy(fx);
        }
    }
}
