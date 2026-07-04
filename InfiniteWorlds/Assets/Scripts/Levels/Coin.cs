// Infinite Worlds - Moeda coletável (pooled), com ímã de pet e giro.
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Pets;

namespace InfiniteWorlds.Levels
{
    public class Coin : MonoBehaviour
    {
        public const string PoolKey = "coin";
        public int value = 1;

        Transform _player;

        void Update()
        {
            transform.Rotate(0, 180f * Time.deltaTime, 0);

            // Ímã de moedas (habilidade da Raposa)
            if (PetPerks.CoinMagnetRadius > 0f)
            {
                if (_player == null)
                {
                    var go = GameObject.FindGameObjectWithTag("Player");
                    if (go != null) _player = go.transform;
                }
                if (_player != null)
                {
                    float dist = Vector3.Distance(transform.position, _player.position + Vector3.up);
                    if (dist < PetPerks.CoinMagnetRadius)
                        transform.position = Vector3.MoveTowards(
                            transform.position, _player.position + Vector3.up, 8f * Time.deltaTime);
                }
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            Collect();
        }

        void Collect()
        {
            Sfx.Coin();
            GameEvents.RaiseCoinsCollected(value);
            var lm = LevelManager.I;
            if (lm != null) lm.OnCoinCollected(value);
            else Economy.CurrencyManager.AddCoins(value); // fora de fase (hub/ilha), vale direto
            Pool.Release(PoolKey, gameObject);
        }

        public static Coin Spawn(Vector3 pos)
        {
            var go = Pool.Get(PoolKey, () =>
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                c.name = "Moeda";
                c.transform.localScale = new Vector3(0.5f, 0.06f, 0.5f);
                c.transform.rotation = Quaternion.Euler(90, 0, 0);
                var col = c.GetComponent<Collider>();
                col.isTrigger = true;
                c.GetComponent<Renderer>().material.color = Palette.Gold;
                c.AddComponent<Coin>();
                // Trigger maior para facilitar a coleta
                var trigger = c.AddComponent<SphereCollider>();
                trigger.isTrigger = true;
                trigger.radius = 1.2f;
                return c;
            });
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(90, 0, 0);
            var coin = go.GetComponent<Coin>();
            coin._player = null;
            coin.value = 1; // reseta valor de moedas reutilizadas do pool
            return coin;
        }
    }
}
