// Infinite Worlds - Bootstrap global.
// Roda antes de qualquer cena e monta o conteúdo certo para cada uma.
// Isso permite que TODAS as cenas sejam leves (vazias no disco) e o jogo
// funcione até apertando Play direto em qualquer cena no editor.
using UnityEngine;
using UnityEngine.SceneManagement;
using InfiniteWorlds.Island;
using InfiniteWorlds.Levels;
using InfiniteWorlds.MapEditor;
using InfiniteWorlds.Multiplayer;
using InfiniteWorlds.Save;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.Core
{
    public static class GameBootstrap
    {
        static string _lastRoutedScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            GameManager.Ensure();
            SceneManager.sceneLoaded += (scene, mode) => Route(scene.name);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void InitAfter()
        {
            // Garante o roteamento da primeira cena (cobre todas as versões do Unity)
            Route(SceneManager.GetActiveScene().name);
        }

        static void Route(string sceneName)
        {
            if (_lastRoutedScene == sceneName + Time.frameCount) return; // evita rotear 2x no mesmo frame
            _lastRoutedScene = sceneName + Time.frameCount;

            switch (sceneName)
            {
                case SceneLoader.Boot:
                    BootRunner.Run();
                    break;

                case SceneLoader.MainMenu:
                    // Primeira vez? Vai criar o personagem antes
                    if (!SaveSystem.Data.characterCreated)
                        SceneLoader.Load(SceneLoader.CharacterCustomization);
                    else
                        MainMenuUI.Create();
                    break;

                case SceneLoader.HubWorld:
                    HubDirector.Create();
                    break;

                case SceneLoader.CharacterCustomization:
                    CustomizationUI.Create();
                    break;

                case SceneLoader.WorldSelect:
                    WorldSelectUI.Create();
                    break;

                case SceneLoader.PlayerIsland:
                    IslandManager.Create();
                    break;

                case SceneLoader.MapEditor:
                    MapEditorManager.Create();
                    break;

                default:
                    // Cenas de fase e de chefe
                    if (sceneName.StartsWith("Level_") || sceneName.StartsWith("Boss_"))
                    {
                        var def = LobbyManager.PendingLevel;
                        // Fallback: cena aberta direto no editor sem passar pelo menu
                        if (def == null)
                            def = LevelDatabase.All.Find(l => l.sceneName == sceneName);
                        if (def != null)
                            LevelManager.Launch(def);
                        else
                            Debug.LogWarning($"[Bootstrap] Nenhuma fase encontrada para a cena {sceneName}");
                    }
                    break;
            }
        }

        /// <summary>Tela de abertura: logo + carregamento do save + vai ao menu.</summary>
        class BootRunner : MonoBehaviour
        {
            public static void Run()
            {
                var go = new GameObject("[Boot]");
                go.AddComponent<BootRunner>();
            }

            System.Collections.IEnumerator Start()
            {
                var cam = Camera.main;
                if (cam != null)
                {
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = new Color(0.12f, 0.16f, 0.32f);
                }

                var canvas = UIFactory.CreateCanvas("BootCanvas");
                UIFactory.Panel(canvas.transform, Vector2.zero, Vector2.one, new Color(0.12f, 0.16f, 0.32f));
                UIFactory.Label(canvas.transform, "INFINITE WORLDS", 84, Palette.Gold,
                    new Vector2(0, 0.45f), new Vector2(1, 0.65f), TextAnchor.MiddleCenter, style: FontStyle.Bold);
                UIFactory.Label(canvas.transform, "Um arquipélago de aventuras espera por você...", 28, Palette.TextDim,
                    new Vector2(0, 0.35f), new Vector2(1, 0.45f));

                // Save já foi carregado pelo GameManager; só uma pausa dramática
                yield return new WaitForSeconds(1.2f);
                SceneLoader.Load(SceneLoader.MainMenu);
            }
        }
    }
}
