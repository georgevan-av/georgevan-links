// Infinite Worlds - Nomes de cena centralizados + carregamento.
using UnityEngine.SceneManagement;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Core
{
    public static class SceneLoader
    {
        public const string Boot = "Boot";
        public const string MainMenu = "MainMenu";
        public const string HubWorld = "HubWorld";
        public const string CharacterCustomization = "CharacterCustomization";
        public const string WorldSelect = "WorldSelect";
        public const string LevelForest = "Level_Forest_01";
        public const string LevelDesert = "Level_Desert_01";
        public const string LevelIce = "Level_Ice_01";
        public const string BossForest = "Boss_Forest";
        public const string BossDesert = "Boss_Desert";
        public const string BossIce = "Boss_Ice";
        public const string PlayerIsland = "PlayerIsland";
        public const string MapEditor = "MapEditor";

        public static readonly string[] AllScenes =
        {
            Boot, MainMenu, HubWorld, CharacterCustomization, WorldSelect,
            LevelForest, LevelDesert, LevelIce,
            BossForest, BossDesert, BossIce,
            PlayerIsland, MapEditor
        };

        /// <summary>Carrega uma cena salvando o progresso antes (nunca perder dados).</summary>
        public static void Load(string sceneName)
        {
            SaveSystem.SaveNow();
            SceneManager.LoadScene(sceneName);
        }
    }
}
