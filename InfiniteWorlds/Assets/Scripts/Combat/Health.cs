// Infinite Worlds - Vida genérica (jogador, inimigos e chefes).
using System;
using UnityEngine;

namespace InfiniteWorlds.Combat
{
    public class Health : MonoBehaviour
    {
        public int maxHP = 5;
        public float invulnerabilityTime = 0.6f;

        public int Current { get; private set; }
        public bool IsDead => Current <= 0;

        public event Action<int, int> OnDamaged; // (dano, hpAtual)
        public event Action OnDeath;

        float _invulnerableUntil;

        void Awake()
        {
            Current = maxHP;
        }

        public void ResetHP()
        {
            Current = maxHP;
            _invulnerableUntil = 0f;
        }

        /// <summary>Aplica dano. Retorna true se o dano foi aplicado.</summary>
        public bool Damage(int amount)
        {
            if (IsDead || Time.time < _invulnerableUntil || amount <= 0) return false;
            _invulnerableUntil = Time.time + invulnerabilityTime;
            Current = Mathf.Max(0, Current - amount);
            OnDamaged?.Invoke(amount, Current);
            if (Current == 0) OnDeath?.Invoke();
            return true;
        }

        public void Heal(int amount)
        {
            if (IsDead) return;
            Current = Mathf.Min(maxHP, Current + amount);
            OnDamaged?.Invoke(0, Current);
        }
    }
}
