// Infinite Worlds - Barramento de eventos global.
// Desacopla gameplay (moedas, inimigos, fases) dos sistemas de progressão (missões, conquistas, passe).
using System;

namespace InfiniteWorlds.Core
{
    public static class GameEvents
    {
        public static event Action<int> CoinsCollected;          // quantidade coletada
        public static event Action EnemyDefeated;
        public static event Action ChestOpened;
        public static event Action SecretFound;
        public static event Action<string, int> LevelCompleted;  // idDaFase, estrelas
        public static event Action<string> BossDefeated;         // idDoChefe
        public static event Action CurrencyChanged;              // moedas/cristais/energia mudaram
        public static event Action XPChanged;                    // XP ou nível mudou
        public static event Action<int> AccountLevelUp;          // novo nível de conta
        public static event Action MissionsChanged;              // progresso de missão mudou

        public static void RaiseCoinsCollected(int qty) => CoinsCollected?.Invoke(qty);
        public static void RaiseEnemyDefeated() => EnemyDefeated?.Invoke();
        public static void RaiseChestOpened() => ChestOpened?.Invoke();
        public static void RaiseSecretFound() => SecretFound?.Invoke();
        public static void RaiseLevelCompleted(string id, int stars) => LevelCompleted?.Invoke(id, stars);
        public static void RaiseBossDefeated(string id) => BossDefeated?.Invoke(id);
        public static void RaiseCurrencyChanged() => CurrencyChanged?.Invoke();
        public static void RaiseXPChanged() => XPChanged?.Invoke();
        public static void RaiseAccountLevelUp(int level) => AccountLevelUp?.Invoke(level);
        public static void RaiseMissionsChanged() => MissionsChanged?.Invoke();
    }
}
