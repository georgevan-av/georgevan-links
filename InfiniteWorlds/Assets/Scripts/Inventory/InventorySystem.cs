// Infinite Worlds - Inventário genérico de itens (por id).
// Skins e pets têm sistemas próprios; este inventário guarda itens colecionáveis
// e cosméticos avulsos (troféus de chefe, itens de evento, materiais futuros).
using System.Collections.Generic;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Inventory
{
    public class InventoryItemDef
    {
        public string id;
        public string displayName;
        public string description;
    }

    public static class InventorySystem
    {
        /// <summary>Catálogo de itens conhecidos (expandir conforme o jogo cresce).</summary>
        public static readonly List<InventoryItemDef> Catalog = new List<InventoryItemDef>
        {
            new InventoryItemDef { id = "trofeu_floresta", displayName = "Troféu da Floresta", description = "Prova da vitória contra o Guardião Raiz" },
            new InventoryItemDef { id = "trofeu_deserto", displayName = "Troféu do Deserto", description = "Prova da vitória contra o Escorpião Colossal" },
            new InventoryItemDef { id = "trofeu_gelo", displayName = "Troféu do Gelo", description = "Prova da vitória contra o Rei Cristalino" },
        };

        static bool _initialized;

        /// <summary>Liga o inventário aos eventos do jogo (troféus de chefe).</summary>
        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            Core.GameEvents.BossDefeated += bossId =>
            {
                // boss_floresta -> trofeu_floresta
                Add(bossId.Replace("boss_", "trofeu_"));
            };
        }

        public static bool Has(string itemId) => SaveSystem.Data.ownedItems.Contains(itemId);

        public static void Add(string itemId)
        {
            if (string.IsNullOrEmpty(itemId) || Has(itemId)) return;
            SaveSystem.Data.ownedItems.Add(itemId);
            SaveSystem.SaveNow();
        }

        public static void Remove(string itemId) => SaveSystem.Data.ownedItems.Remove(itemId);

        public static List<InventoryItemDef> OwnedItems()
        {
            var result = new List<InventoryItemDef>();
            foreach (var id in SaveSystem.Data.ownedItems)
            {
                var def = Catalog.Find(c => c.id == id);
                result.Add(def ?? new InventoryItemDef { id = id, displayName = id, description = "" });
            }
            return result;
        }
    }
}
