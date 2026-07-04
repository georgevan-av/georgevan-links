// Infinite Worlds - Economia: moedas comuns, cristais premium e energia.
// REGRA DE OURO: dinheiro nunca compra poder — cristais só aceleram cosméticos.
using System;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Economy
{
    public static class CurrencyManager
    {
        public const int MaxEnergy = 5;
        public const int MinutesPerEnergy = 10;

        public static int Coins => SaveSystem.Data.coins;
        public static int Crystals => SaveSystem.Data.crystals;
        public static int Energy => SaveSystem.Data.energy;

        public static void AddCoins(int amount)
        {
            if (amount <= 0) return;
            SaveSystem.Data.coins += amount;
            Core.GameEvents.RaiseCurrencyChanged();
        }

        public static bool SpendCoins(int amount)
        {
            if (SaveSystem.Data.coins < amount) return false;
            SaveSystem.Data.coins -= amount;
            Core.GameEvents.RaiseCurrencyChanged();
            return true;
        }

        public static void AddCrystals(int amount)
        {
            if (amount <= 0) return;
            SaveSystem.Data.crystals += amount;
            Core.GameEvents.RaiseCurrencyChanged();
        }

        public static bool SpendCrystals(int amount)
        {
            if (SaveSystem.Data.crystals < amount) return false;
            SaveSystem.Data.crystals -= amount;
            Core.GameEvents.RaiseCurrencyChanged();
            return true;
        }

        /// <summary>Consome energia para entrar em uma fase. Retorna false se não houver.</summary>
        public static bool ConsumeEnergy(int amount = 1)
        {
            TickEnergy();
            if (SaveSystem.Data.energy < amount) return false;
            SaveSystem.Data.energy -= amount;
            SaveSystem.Data.energyTimestamp = DateTime.UtcNow.ToBinary().ToString();
            Core.GameEvents.RaiseCurrencyChanged();
            return true;
        }

        /// <summary>Regenera 1 de energia a cada 10 minutos (inclusive offline).</summary>
        public static void TickEnergy()
        {
            var d = SaveSystem.Data;
            if (d.energy >= MaxEnergy) return;

            DateTime last = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(d.energyTimestamp) && long.TryParse(d.energyTimestamp, out long bin))
                last = DateTime.FromBinary(bin);
            else
                d.energyTimestamp = DateTime.UtcNow.ToBinary().ToString();

            double minutes = (DateTime.UtcNow - last).TotalMinutes;
            int gained = (int)(minutes / MinutesPerEnergy);
            if (gained > 0)
            {
                d.energy = Math.Min(MaxEnergy, d.energy + gained);
                d.energyTimestamp = DateTime.UtcNow.ToBinary().ToString();
                Core.GameEvents.RaiseCurrencyChanged();
            }
        }
    }
}
