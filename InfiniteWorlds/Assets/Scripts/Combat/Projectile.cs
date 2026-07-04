// Infinite Worlds - Projétil dos chefes (pooled).
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Combat
{
    public class Projectile : MonoBehaviour
    {
        public const string PoolKey = "projectile";

        Vector3 _direction;
        float _speed;
        int _damage;
        float _life;

        public void Launch(Vector3 origin, Vector3 direction, float speed, int damage, Color color)
        {
            transform.position = origin;
            _direction = direction.normalized;
            _speed = speed;
            _damage = damage;
            _life = 5f;
            GetComponent<Renderer>().material.color = color;
        }

        void Update()
        {
            transform.position += _direction * _speed * Time.deltaTime;
            _life -= Time.deltaTime;
            if (_life <= 0f) { Pool.Release(PoolKey, gameObject); return; }

            // Colisão simples com o jogador (sem física pesada)
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null &&
                Vector3.Distance(transform.position, player.transform.position + Vector3.up) < 0.9f)
            {
                var hp = player.GetComponent<Health>();
                if (hp != null && hp.Damage(_damage)) Sfx.Hit();
                Pool.Release(PoolKey, gameObject);
            }
        }

        public static Projectile Spawn(Vector3 origin, Vector3 direction, float speed, int damage, Color color)
        {
            var go = Pool.Get(PoolKey, () =>
            {
                var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                p.name = "Projetil";
                Object.Destroy(p.GetComponent<Collider>());
                p.transform.localScale = Vector3.one * 0.5f;
                p.AddComponent<Projectile>();
                return p;
            });
            var proj = go.GetComponent<Projectile>();
            proj.Launch(origin, direction, speed, damage, color);
            return proj;
        }
    }
}
