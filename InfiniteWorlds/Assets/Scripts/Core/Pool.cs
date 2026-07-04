// Infinite Worlds - Pooling simples por chave (moedas, inimigos, projéteis, efeitos).
// Evita Instantiate/Destroy em massa para rodar bem em celulares intermediários.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace InfiniteWorlds.Core
{
    public static class Pool
    {
        static readonly Dictionary<string, Stack<GameObject>> _pools = new Dictionary<string, Stack<GameObject>>();
        static Transform _root;

        static Transform Root
        {
            get
            {
                if (_root == null)
                {
                    var go = new GameObject("[Pool]");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    _root = go.transform;
                }
                return _root;
            }
        }

        /// <summary>Pega um objeto do pool ou cria um novo via factory.</summary>
        public static GameObject Get(string key, Func<GameObject> factory)
        {
            if (_pools.TryGetValue(key, out var stack))
            {
                while (stack.Count > 0)
                {
                    var pooled = stack.Pop();
                    if (pooled != null)
                    {
                        // Sai do root persistente e volta para a cena ativa
                        pooled.transform.SetParent(null, false);
                        pooled.SetActive(true);
                        return pooled;
                    }
                }
            }
            return factory();
        }

        /// <summary>Devolve um objeto ao pool (desativa e guarda).</summary>
        public static void Release(string key, GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            go.transform.SetParent(Root, false);
            if (!_pools.TryGetValue(key, out var stack))
            {
                stack = new Stack<GameObject>();
                _pools[key] = stack;
            }
            stack.Push(go);
        }

        /// <summary>Limpa todos os pools (chamado ao trocar de cena se necessário).</summary>
        public static void Clear()
        {
            foreach (var kv in _pools)
                while (kv.Value.Count > 0)
                {
                    var go = kv.Value.Pop();
                    if (go != null) UnityEngine.Object.Destroy(go);
                }
            _pools.Clear();
        }
    }
}
