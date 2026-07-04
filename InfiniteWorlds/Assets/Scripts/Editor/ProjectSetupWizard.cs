// Infinite Worlds - Assistente de configuração do projeto (só no Editor).
// Menu "Infinite Worlds" na barra superior do Unity:
//   1. Cria as 13 cenas e registra todas no Build Settings
//   2. Aplica as configurações de player (nome, pacote, orientação)
// Depois disso é só abrir a cena Boot e apertar Play.
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.EditorTools
{
    public static class ProjectSetupWizard
    {
        const string ScenesFolder = "Assets/Scenes";

        [MenuItem("Infinite Worlds/1. Configurar Projeto (Cenas + Build Settings)")]
        public static void SetupProject()
        {
            if (!Directory.Exists(ScenesFolder))
            {
                Directory.CreateDirectory(ScenesFolder);
                AssetDatabase.Refresh();
            }

            var buildScenes = new EditorBuildSettingsScene[SceneLoader.AllScenes.Length];

            for (int i = 0; i < SceneLoader.AllScenes.Length; i++)
            {
                string name = SceneLoader.AllScenes[i];
                string path = $"{ScenesFolder}/{name}.unity";

                if (!File.Exists(path))
                {
                    // Cena com câmera + luz padrão; todo o conteúdo é montado pelo GameBootstrap
                    var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                    EditorSceneManager.SaveScene(scene, path);
                    Debug.Log($"[Setup] Cena criada: {path}");
                }

                buildScenes[i] = new EditorBuildSettingsScene(path, true);
            }

            EditorBuildSettings.scenes = buildScenes;
            ApplyPlayerSettings();

            // Deixa a cena Boot aberta, pronta para o Play
            EditorSceneManager.OpenScene($"{ScenesFolder}/{SceneLoader.Boot}.unity");
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Infinite Worlds",
                "Projeto configurado!\n\n" +
                "• 13 cenas criadas e registradas no Build Settings\n" +
                "• Configurações de player aplicadas\n\n" +
                "Aperte PLAY na cena Boot para jogar!", "Vamos lá!");
        }

        [MenuItem("Infinite Worlds/2. Abrir Cena Boot")]
        public static void OpenBoot()
        {
            EditorSceneManager.OpenScene($"{ScenesFolder}/{SceneLoader.Boot}.unity");
        }

        [MenuItem("Infinite Worlds/3. Apagar Save Local (testes)")]
        public static void DeleteSave()
        {
            InfiniteWorlds.Save.SaveSystem.DeleteSave();
            Debug.Log("[Setup] Save local apagado.");
        }

        static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = "GeorgeVan Studios";
            PlayerSettings.productName = "Infinite Worlds";

            string bundleId = "com.georgevan.infiniteworlds";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, bundleId);
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, bundleId);

            // Jogo em paisagem (hub estilo referência)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            // Android: mínimo razoável para celulares intermediários
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        }
    }
}
