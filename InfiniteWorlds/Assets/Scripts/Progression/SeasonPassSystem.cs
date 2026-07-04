// Infinite Worlds - Passe de Temporada (trilha gratuita no MVP).
// 20 níveis; XP de temporada vem de fases e missões. Recompensa final: skin Astronauta.
using System.Collections.Generic;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Progression
{
    public class SeasonReward
    {
        public int tier;
        public string description;
        public int coins;
        public int crystals;
        public string skinId; // opcional: skin desbloqueada neste nível
    }

    public static class SeasonPassSystem
    {
        public const int TierCount = 20;
        public const int XPPerTier = 100;
        public const string SeasonName = "Temporada 1 — Céus Infinitos";

        public static readonly List<SeasonReward> Rewards = new List<SeasonReward>();

        static bool _initialized;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            for (int t = 1; t <= TierCount; t++)
            {
                var r = new SeasonReward { tier = t };
                if (t == TierCount)
                {
                    r.skinId = "astronauta";
                    r.description = "Skin Astronauta (Evento)";
                }
                else if (t % 5 == 0) { r.crystals = 15; r.description = "15 cristais"; }
                else if (t % 2 == 0) { r.crystals = 5; r.description = "5 cristais"; }
                else { r.coins = 100; r.description = "100 moedas"; }
                Rewards.Add(r);
            }
        }

        public static int SeasonXP => SaveSystem.Data.seasonXP;
        public static int CurrentTier => UnityEngine.Mathf.Min(TierCount, SaveSystem.Data.seasonXP / XPPerTier);

        public static void AddSeasonXP(int amount)
        {
            if (amount <= 0) return;
            SaveSystem.Data.seasonXP += amount;
            GameEvents.RaiseXPChanged();
        }

        public static bool IsClaimed(int tier) => SaveSystem.Data.seasonClaimed.Contains(tier);
        public static bool CanClaim(int tier) => tier <= CurrentTier && !IsClaimed(tier);

        public static bool Claim(int tier)
        {
            if (!CanClaim(tier)) return false;
            var r = Rewards.Find(x => x.tier == tier);
            if (r == null) return false;
            SaveSystem.Data.seasonClaimed.Add(tier);
            if (r.coins > 0) CurrencyManager.AddCoins(r.coins);
            if (r.crystals > 0) CurrencyManager.AddCrystals(r.crystals);
            if (!string.IsNullOrEmpty(r.skinId) && !SaveSystem.Data.unlockedSkins.Contains(r.skinId))
                SaveSystem.Data.unlockedSkins.Add(r.skinId);
            SaveSystem.SaveNow();
            return true;
        }

        public static bool HasClaimable()
        {
            for (int t = 1; t <= TierCount; t++) if (CanClaim(t)) return true;
            return false;
        }
    }
}
