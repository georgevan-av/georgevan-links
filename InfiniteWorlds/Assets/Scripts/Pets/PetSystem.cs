// Infinite Worlds - Sistema de pets.
// Cada pet tem nível, raridade, evolução visual e uma pequena habilidade auxiliar
// que NUNCA quebra o equilíbrio (bônus pequenos, só PvE).
using System.Collections.Generic;
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Pets
{
    public class PetDef
    {
        public string id;
        public string displayName;
        public Rarity rarity;
        public PetAbility ability;
        public string abilityDescription;
        public int priceCoins;
        public int priceCrystals;
        public bool shopAvailable;
        public Color color;
    }

    public static class PetSystem
    {
        public static readonly List<PetDef> All = new List<PetDef>
        {
            new PetDef { id = "raposa", displayName = "Raposa", rarity = Rarity.Comum, ability = PetAbility.ImaDeMoedas,
                abilityDescription = "Atrai moedas próximas", shopAvailable = false,
                color = new Color(0.95f, 0.50f, 0.20f) },
            new PetDef { id = "gato", displayName = "Gato", rarity = Rarity.Comum, ability = PetAbility.BonusDeXP,
                abilityDescription = "+5% de XP nas fases", priceCoins = 1000, shopAvailable = true,
                color = new Color(0.45f, 0.45f, 0.50f) },
            new PetDef { id = "cachorro", displayName = "Cachorro", rarity = Rarity.Comum, ability = PetAbility.BonusDeMoedas,
                abilityDescription = "+5% de moedas coletadas", priceCoins = 1000, shopAvailable = true,
                color = new Color(0.75f, 0.55f, 0.30f) },
            new PetDef { id = "coruja", displayName = "Coruja", rarity = Rarity.Rara, ability = PetAbility.DetectorDeBaus,
                abilityDescription = "Avisa quando um baú está perto", priceCrystals = 80, shopAvailable = true,
                color = new Color(0.55f, 0.42f, 0.30f) },
            new PetDef { id = "pinguim", displayName = "Pinguim", rarity = Rarity.Rara, ability = PetAbility.EspecialistaEmGelo,
                abilityDescription = "+10% de moedas no bioma Gelo", priceCoins = 2500, shopAvailable = true,
                color = new Color(0.15f, 0.18f, 0.25f) },
            new PetDef { id = "dragao_bebe", displayName = "Dragão Bebê", rarity = Rarity.Lendaria, ability = PetAbility.AtaqueAuxiliar,
                abilityDescription = "Ataca um inimigo próximo a cada 5s (1 de dano)", priceCrystals = 300, shopAvailable = true,
                color = new Color(0.75f, 0.25f, 0.85f) },
        };

        public static PetDef Get(string id) => All.Find(p => p.id == id);

        public static PetDef Equipped =>
            string.IsNullOrEmpty(SaveSystem.Data.equippedPet) ? null : Get(SaveSystem.Data.equippedPet);

        public static bool IsUnlocked(string id) => SaveSystem.Data.GetPet(id) != null;

        public static void Equip(string id)
        {
            if (!IsUnlocked(id)) return;
            SaveSystem.Data.equippedPet = id;
            SaveSystem.SaveNow();
        }

        public static bool TryBuy(PetDef pet)
        {
            if (IsUnlocked(pet.id) || !pet.shopAvailable) return false;
            bool paid = pet.priceCrystals > 0
                ? CurrencyManager.SpendCrystals(pet.priceCrystals)
                : pet.priceCoins > 0 && CurrencyManager.SpendCoins(pet.priceCoins);
            if (!paid) return false;
            SaveSystem.Data.pets.Add(new PetSave { id = pet.id, level = 1 });
            SaveSystem.SaveNow();
            return true;
        }

        public static int XPForPetLevel(int level) => 50 + (level - 1) * 25;

        /// <summary>Dá XP ao pet equipado (chamado ao completar fases).</summary>
        public static void AddPetXP(int amount)
        {
            var d = SaveSystem.Data;
            var save = d.GetPet(d.equippedPet);
            if (save == null) return;
            save.xp += amount;
            while (save.xp >= XPForPetLevel(save.level))
            {
                save.xp -= XPForPetLevel(save.level);
                save.level++;
                Debug.Log($"[Pet] {d.equippedPet} subiu para o nível {save.level}!");
            }
        }

        /// <summary>Estágio de evolução visual: 1 (base), 2 (nível 5+), 3 (nível 10+).</summary>
        public static int EvolutionStage(PetSave save) =>
            save == null ? 1 : save.level >= 10 ? 3 : save.level >= 5 ? 2 : 1;
    }

    /// <summary>Bônus ativos calculados a partir do pet equipado. Recalculado a cada fase.</summary>
    public static class PetPerks
    {
        public static float CoinMagnetRadius;   // raio de atração de moedas
        public static float XpMultiplier = 1f;
        public static float CoinMultiplier = 1f;
        public static float IceCoinMultiplier = 1f;
        public static bool ChestDetector;
        public static bool AttackAssist;

        public static void Recompute()
        {
            CoinMagnetRadius = 0f; XpMultiplier = 1f; CoinMultiplier = 1f;
            IceCoinMultiplier = 1f; ChestDetector = false; AttackAssist = false;

            var pet = PetSystem.Equipped;
            if (pet == null) return;
            var save = SaveSystem.Data.GetPet(pet.id);
            // Habilidade melhora levemente com o nível do pet (limitada para manter equilíbrio)
            float levelBonus = save == null ? 0f : Mathf.Min(save.level * 0.02f, 0.2f);

            switch (pet.ability)
            {
                case PetAbility.ImaDeMoedas: CoinMagnetRadius = 3f + levelBonus * 10f; break;
                case PetAbility.BonusDeXP: XpMultiplier = 1.05f + levelBonus * 0.25f; break;
                case PetAbility.BonusDeMoedas: CoinMultiplier = 1.05f + levelBonus * 0.25f; break;
                case PetAbility.EspecialistaEmGelo: IceCoinMultiplier = 1.10f + levelBonus * 0.25f; break;
                case PetAbility.DetectorDeBaus: ChestDetector = true; break;
                case PetAbility.AtaqueAuxiliar: AttackAssist = true; break;
            }
        }
    }
}
