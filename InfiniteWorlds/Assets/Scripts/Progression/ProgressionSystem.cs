// Infinite Worlds - XP e níveis (conta e personagem).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Progression
{
    public static class ProgressionSystem
    {
        /// <summary>XP necessário para subir do nível atual para o próximo.</summary>
        public static int XPForAccountLevel(int level) => 100 + (level - 1) * 50;
        public static int XPForCharacterLevel(int level) => 80 + (level - 1) * 40;

        public static int AccountLevel => SaveSystem.Data.accountLevel;
        public static int AccountXP => SaveSystem.Data.accountXP;
        public static int CharacterLevel => SaveSystem.Data.characterLevel;

        /// <summary>Adiciona XP de conta; cada nível dá 50 moedas + 2 cristais.</summary>
        public static void AddAccountXP(int amount)
        {
            if (amount <= 0) return;
            var d = SaveSystem.Data;
            d.accountXP += amount;
            while (d.accountXP >= XPForAccountLevel(d.accountLevel))
            {
                d.accountXP -= XPForAccountLevel(d.accountLevel);
                d.accountLevel++;
                CurrencyManager.AddCoins(50);
                CurrencyManager.AddCrystals(2);
                GameEvents.RaiseAccountLevelUp(d.accountLevel);
                Debug.Log($"[Progressão] Nível de conta {d.accountLevel}!");
            }
            GameEvents.RaiseXPChanged();
        }

        /// <summary>XP do personagem (aumenta com fases; puramente de progressão visual/status).</summary>
        public static void AddCharacterXP(int amount)
        {
            if (amount <= 0) return;
            var d = SaveSystem.Data;
            d.characterXP += amount;
            while (d.characterXP >= XPForCharacterLevel(d.characterLevel))
            {
                d.characterXP -= XPForCharacterLevel(d.characterLevel);
                d.characterLevel++;
            }
            GameEvents.RaiseXPChanged();
        }
    }
}
