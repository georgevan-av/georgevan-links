// Infinite Worlds - Conquistas. Recompensam cristais (fonte gratuita de moeda premium).
using System;
using System.Collections.Generic;
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Progression
{
    public class AchievementDef
    {
        public string id;
        public string title;
        public string description;
        public int rewardCrystals;
        public Func<SaveData, bool> check;
    }

    public static class AchievementSystem
    {
        public static readonly List<AchievementDef> All = new List<AchievementDef>
        {
            new AchievementDef { id = "primeira_fase", title = "Primeiros Passos", description = "Complete sua primeira fase", rewardCrystals = 5,
                check = d => d.levels.Exists(l => l.completed) },
            new AchievementDef { id = "cinco_fases", title = "Explorador", description = "Complete 5 fases", rewardCrystals = 10,
                check = d => CountCompleted(d) >= 5 },
            new AchievementDef { id = "primeiro_chefe", title = "Caçador de Chefes", description = "Derrote seu primeiro chefe", rewardCrystals = 15,
                check = d => d.levels.Exists(l => l.completed && l.id.StartsWith("boss_")) },
            new AchievementDef { id = "todos_chefes", title = "Lenda do Arquipélago", description = "Derrote os 3 chefes", rewardCrystals = 50,
                check = d => IsBossDone(d, "boss_floresta") && IsBossDone(d, "boss_deserto") && IsBossDone(d, "boss_gelo") },
            new AchievementDef { id = "mil_moedas", title = "Poupança", description = "Tenha 1000 moedas de uma vez", rewardCrystals = 10,
                check = d => d.coins >= 1000 },
            new AchievementDef { id = "tres_skins", title = "Estiloso", description = "Desbloqueie 3 skins", rewardCrystals = 10,
                check = d => d.unlockedSkins.Count >= 3 },
            new AchievementDef { id = "quinze_estrelas", title = "Colecionador de Estrelas", description = "Ganhe 15 estrelas", rewardCrystals = 20,
                check = d => TotalStars(d) >= 15 },
        };

        static bool _initialized;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            // Reavalia conquistas quando algo relevante acontece
            GameEvents.LevelCompleted += (id, s) => CheckAll();
            GameEvents.CurrencyChanged += CheckAll;
            GameEvents.BossDefeated += id => CheckAll();
        }

        static int CountCompleted(SaveData d)
        {
            int c = 0;
            foreach (var l in d.levels) if (l.completed) c++;
            return c;
        }

        static bool IsBossDone(SaveData d, string id)
        {
            var l = d.GetLevel(id);
            return l != null && l.completed;
        }

        static int TotalStars(SaveData d) => d.TotalStars();

        public static bool IsUnlocked(string id) => SaveSystem.Data.achievements.Contains(id);

        /// <summary>Verifica todas as conquistas e concede as novas automaticamente.</summary>
        public static void CheckAll()
        {
            var d = SaveSystem.Data;
            foreach (var a in All)
            {
                if (d.achievements.Contains(a.id)) continue;
                bool ok;
                try { ok = a.check(d); } catch { ok = false; }
                if (ok)
                {
                    d.achievements.Add(a.id);
                    d.crystals += a.rewardCrystals; // direto para evitar loop de evento
                    Debug.Log($"[Conquista] {a.title} desbloqueada! +{a.rewardCrystals} cristais");
                }
            }
        }
    }
}
