// Infinite Worlds - Modelo de dados do save local (JSON).
using System;
using System.Collections.Generic;

namespace InfiniteWorlds.Save
{
    [Serializable]
    public class SaveData
    {
        // Identidade do jogador
        public string playerName = "";
        public bool characterCreated = false;

        // Personalização do personagem
        public int styleIndex = 0;      // Sexo/estilo inicial (0 ou 1)
        public int hairIndex = 0;       // Estilo de cabelo (0-3)
        public int hairColorIndex = 0;  // Cor do cabelo (0-5)
        public int faceIndex = 0;       // Rosto/boca (0-2)
        public int eyeIndex = 0;        // Olhos (0-2)
        public int outfitIndex = 0;     // Cor da roupa base (0-5)
        public int accessoryIndex = 0;  // Acessório extra (0-3)
        public int skinToneIndex = 0;   // Tom de pele (0-3)

        // Progressão
        public int accountLevel = 1;
        public int accountXP = 0;
        public int characterLevel = 1;
        public int characterXP = 0;

        // Economia
        public int coins = 100;
        public int crystals = 10;
        public int energy = 5;
        public string energyTimestamp = ""; // DateTime.ToBinary() da última regeneração

        // Cosméticos
        public List<string> unlockedSkins = new List<string> { "aventureiro" };
        public string equippedSkin = "aventureiro";
        public List<PetSave> pets = new List<PetSave>();
        public string equippedPet = "raposa";

        // Progresso das fases
        public List<LevelProgress> levels = new List<LevelProgress>();

        // Missões diárias
        public string missionDate = "";
        public List<MissionSave> missions = new List<MissionSave>();

        // Conquistas (ids já desbloqueados)
        public List<string> achievements = new List<string>();

        // Recompensa diária
        public string lastDailyClaim = "";
        public int dailyStreak = 0;

        // Passe de temporada (trilha gratuita no MVP)
        public int seasonXP = 0;
        public List<int> seasonClaimed = new List<int>();

        // Ilha pessoal
        public List<IslandItemSave> islandItems = new List<IslandItemSave>();

        // Configurações
        public float musicVolume = 0.8f;
        public float sfxVolume = 1f;
        public int qualityLevel = 1;          // 0 = Baixa, 1 = Média, 2 = Alta
        public bool forceMobileControls = false;

        // ---------- Helpers ----------

        public LevelProgress GetLevel(string id)
        {
            foreach (var l in levels) if (l.id == id) return l;
            return null;
        }

        public LevelProgress GetOrCreateLevel(string id)
        {
            var l = GetLevel(id);
            if (l == null) { l = new LevelProgress { id = id }; levels.Add(l); }
            return l;
        }

        public PetSave GetPet(string id)
        {
            foreach (var p in pets) if (p.id == id) return p;
            return null;
        }

        public int TotalStars()
        {
            int total = 0;
            foreach (var l in levels) total += l.stars;
            return total;
        }
    }

    [Serializable]
    public class PetSave
    {
        public string id;
        public int level = 1;
        public int xp = 0;
    }

    [Serializable]
    public class LevelProgress
    {
        public string id;
        public bool completed = false;
        public int stars = 0;
        public int bestCoins = 0;
    }

    [Serializable]
    public class MissionSave
    {
        public string id;
        public int progress = 0;
        public bool claimed = false;
    }

    [Serializable]
    public class IslandItemSave
    {
        public string itemId;
        public float x, y, z;
        public float rotY;
    }
}
