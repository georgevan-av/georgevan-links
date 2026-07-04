// Infinite Worlds - Gerenciador global do jogo (singleton persistente).
// Cuida de: ciclo de vida do save, energia, inicialização dos sistemas de progressão.
using UnityEngine;
using InfiniteWorlds.Save;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Progression;

namespace InfiniteWorlds.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        float _energyTimer;
        float _autoSaveTimer;

        /// <summary>Garante que o GameManager exista (chamado pelo GameBootstrap).</summary>
        public static void Ensure()
        {
            if (I != null) return;
            var go = new GameObject("[GameManager]");
            go.AddComponent<GameManager>();
        }

        void Awake()
        {
            if (I != null) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);

            SaveSystem.Load();
            QualitySettings.SetQualityLevel(Mathf.Clamp(SaveSystem.Data.qualityLevel, 0, QualitySettings.names.Length - 1), true);
            Application.targetFrameRate = 60;

            CurrencyManager.TickEnergy();
            MissionSystem.Init();
            AchievementSystem.Init();
            SeasonPassSystem.Init();
            Inventory.InventorySystem.Init();
        }

        void Update()
        {
            // Regeneração de energia enquanto joga
            _energyTimer += Time.unscaledDeltaTime;
            if (_energyTimer >= 30f)
            {
                _energyTimer = 0f;
                CurrencyManager.TickEnergy();
            }

            // Auto-save a cada 60s por segurança
            _autoSaveTimer += Time.unscaledDeltaTime;
            if (_autoSaveTimer >= 60f)
            {
                _autoSaveTimer = 0f;
                SaveSystem.SaveNow();
            }
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) SaveSystem.SaveNow();
        }

        void OnApplicationQuit()
        {
            SaveSystem.SaveNow();
        }
    }
}
