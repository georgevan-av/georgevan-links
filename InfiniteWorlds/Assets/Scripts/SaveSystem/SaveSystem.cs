// Infinite Worlds - Save local em JSON (Application.persistentDataPath).
// Preparado para, no futuro, sincronizar com um backend (basta enviar o mesmo JSON).
using System.IO;
using UnityEngine;

namespace InfiniteWorlds.Save
{
    public static class SaveSystem
    {
        static SaveData _data;
        static string Path => System.IO.Path.Combine(Application.persistentDataPath, "infinite_worlds_save.json");

        /// <summary>Acesso global ao save (carrega na primeira vez).</summary>
        public static SaveData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(Path))
                {
                    _data = JsonUtility.FromJson<SaveData>(File.ReadAllText(Path));
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[Save] Falha ao carregar save, criando novo. " + e.Message);
            }
            if (_data == null) _data = new SaveData();
            EnsureDefaults(_data);
        }

        /// <summary>Garante dados mínimos (ex.: pet inicial) mesmo em saves antigos.</summary>
        static void EnsureDefaults(SaveData d)
        {
            if (d.pets.Count == 0)
                d.pets.Add(new PetSave { id = "raposa", level = 1 });
            if (d.unlockedSkins.Count == 0)
                d.unlockedSkins.Add("aventureiro");
            if (string.IsNullOrEmpty(d.equippedSkin)) d.equippedSkin = "aventureiro";
        }

        public static void SaveNow()
        {
            if (_data == null) return;
            try
            {
                File.WriteAllText(Path, JsonUtility.ToJson(_data, true));
            }
            catch (System.Exception e)
            {
                Debug.LogError("[Save] Falha ao salvar: " + e.Message);
            }
        }

        /// <summary>Apaga todo o progresso (usado na tela de configurações).</summary>
        public static void DeleteSave()
        {
            if (File.Exists(Path)) File.Delete(Path);
            _data = new SaveData();
            EnsureDefaults(_data);
        }
    }
}
