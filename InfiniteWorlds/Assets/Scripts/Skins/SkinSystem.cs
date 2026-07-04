// Infinite Worlds - Sistema de skins.
// IMPORTANTE: skins são 100% cosméticas. Nenhuma dá vantagem competitiva.
using System.Collections.Generic;
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Skins
{
    public class SkinDef
    {
        public string id;
        public string displayName;
        public Rarity rarity;
        public int priceCoins;     // 0 = não vendida por moedas
        public int priceCrystals;  // 0 = não vendida por cristais
        public bool shopAvailable; // false = só por evento/passe
        public Color primary;      // cor da roupa
        public Color secondary;    // cor de detalhe
        public HatType hat;
    }

    public static class SkinSystem
    {
        public static readonly List<SkinDef> All = new List<SkinDef>
        {
            new SkinDef { id = "aventureiro", displayName = "Aventureiro", rarity = Rarity.Comum,
                priceCoins = 0, shopAvailable = false, // skin inicial gratuita
                primary = new Color(0.85f, 0.55f, 0.25f), secondary = new Color(0.45f, 0.30f, 0.15f), hat = HatType.Nenhum },
            new SkinDef { id = "pirata", displayName = "Pirata", rarity = Rarity.Rara,
                priceCoins = 1500, shopAvailable = true,
                primary = new Color(0.55f, 0.12f, 0.15f), secondary = new Color(0.15f, 0.12f, 0.12f), hat = HatType.ChapeuPirata },
            new SkinDef { id = "ninja", displayName = "Ninja", rarity = Rarity.Rara,
                priceCoins = 2500, shopAvailable = true,
                primary = new Color(0.15f, 0.15f, 0.20f), secondary = new Color(0.85f, 0.20f, 0.20f), hat = HatType.CapuzNinja },
            new SkinDef { id = "explorador_do_gelo", displayName = "Explorador do Gelo", rarity = Rarity.Rara,
                priceCoins = 4000, shopAvailable = true,
                primary = new Color(0.55f, 0.80f, 0.95f), secondary = new Color(0.95f, 0.95f, 1f), hat = HatType.GorroDeGelo },
            new SkinDef { id = "mago", displayName = "Mago", rarity = Rarity.Epica,
                priceCrystals = 120, shopAvailable = true,
                primary = new Color(0.35f, 0.20f, 0.70f), secondary = new Color(0.95f, 0.80f, 0.30f), hat = HatType.ChapeuDeMago },
            new SkinDef { id = "cavaleiro", displayName = "Cavaleiro", rarity = Rarity.Epica,
                priceCrystals = 200, shopAvailable = true,
                primary = new Color(0.60f, 0.65f, 0.72f), secondary = new Color(0.85f, 0.20f, 0.20f), hat = HatType.Capacete },
            new SkinDef { id = "robo", displayName = "Robô", rarity = Rarity.Lendaria,
                priceCrystals = 400, shopAvailable = true,
                primary = new Color(0.35f, 0.85f, 0.85f), secondary = new Color(0.90f, 0.55f, 0.10f), hat = HatType.AntenaRobo },
            new SkinDef { id = "astronauta", displayName = "Astronauta", rarity = Rarity.Evento,
                shopAvailable = false, // exclusiva do Passe de Temporada
                primary = new Color(0.95f, 0.95f, 0.98f), secondary = new Color(1f, 0.55f, 0.15f), hat = HatType.CapaceteAstronauta },
        };

        public static SkinDef Get(string id) => All.Find(s => s.id == id) ?? All[0];

        public static SkinDef Equipped => Get(SaveSystem.Data.equippedSkin);

        public static bool IsUnlocked(string id) => SaveSystem.Data.unlockedSkins.Contains(id);

        public static void Equip(string id)
        {
            if (!IsUnlocked(id)) return;
            SaveSystem.Data.equippedSkin = id;
            SaveSystem.SaveNow();
        }

        /// <summary>Compra uma skin com moedas OU cristais (o que a skin usar).</summary>
        public static bool TryBuy(SkinDef skin)
        {
            if (IsUnlocked(skin.id) || !skin.shopAvailable) return false;
            bool paid = skin.priceCrystals > 0
                ? CurrencyManager.SpendCrystals(skin.priceCrystals)
                : skin.priceCoins > 0 && CurrencyManager.SpendCoins(skin.priceCoins);
            if (!paid) return false;
            SaveSystem.Data.unlockedSkins.Add(skin.id);
            SaveSystem.SaveNow();
            return true;
        }
    }
}
