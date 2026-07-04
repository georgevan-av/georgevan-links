// Infinite Worlds - Dados dos mapas criados por jogadores (JSON local).
// Preparado para nuvem: o mesmo JSON pode ser enviado a um backend no futuro.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace InfiniteWorlds.MapEditor
{
    public enum BlockType { Plataforma, Moeda, Obstaculo, Inimigo, PortalChegada, PontoInicial }

    [Serializable]
    public class MapBlock
    {
        public int type;
        public float x, y, z;
    }

    [Serializable]
    public class MapData
    {
        public string mapName = "Meu Mapa";
        public string author = "";
        public List<MapBlock> blocks = new List<MapBlock>();
    }

    public static class MapStorage
    {
        static string Dir
        {
            get
            {
                string dir = Path.Combine(Application.persistentDataPath, "maps");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return dir;
            }
        }

        static string PathFor(string name)
        {
            // Nome de arquivo seguro
            foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return Path.Combine(Dir, name + ".json");
        }

        public static void Save(MapData map)
        {
            File.WriteAllText(PathFor(map.mapName), JsonUtility.ToJson(map, true));
        }

        public static MapData Load(string name)
        {
            string path = PathFor(name);
            if (!File.Exists(path)) return null;
            try { return JsonUtility.FromJson<MapData>(File.ReadAllText(path)); }
            catch { return null; }
        }

        public static List<string> ListMaps()
        {
            var result = new List<string>();
            foreach (var f in Directory.GetFiles(Dir, "*.json"))
                result.Add(Path.GetFileNameWithoutExtension(f));
            return result;
        }
    }
}
