// Infinite Worlds - Recompensas diárias (ciclo de 7 dias, streak).
using System;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Economy
{
    public static class DailyRewardSystem
    {
        // Recompensas do dia 1 ao 7 (dia 7 é o melhor; depois o ciclo recomeça)
        public static readonly (int coins, int crystals)[] Cycle =
        {
            (50, 0), (75, 0), (100, 2), (125, 0), (150, 3), (200, 0), (300, 10)
        };

        static string Today => DateTime.Now.ToString("yyyy-MM-dd");
        static string Yesterday => DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

        public static bool CanClaim() => SaveSystem.Data.lastDailyClaim != Today;

        /// <summary>Dia atual do ciclo (0-6) considerando a sequência.</summary>
        public static int CurrentCycleDay()
        {
            var d = SaveSystem.Data;
            int streak = (d.lastDailyClaim == Yesterday) ? d.dailyStreak : 0;
            return streak % 7;
        }

        public static (int coins, int crystals) Claim()
        {
            if (!CanClaim()) return (0, 0);
            var d = SaveSystem.Data;
            // Se perdeu um dia, a sequência reinicia
            if (d.lastDailyClaim != Yesterday) d.dailyStreak = 0;

            int day = d.dailyStreak % 7;
            var reward = Cycle[day];
            CurrencyManager.AddCoins(reward.coins);
            CurrencyManager.AddCrystals(reward.crystals);

            d.dailyStreak++;
            d.lastDailyClaim = Today;
            SaveSystem.SaveNow();
            return reward;
        }
    }
}
