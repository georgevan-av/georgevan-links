// Infinite Worlds - Tipos comuns compartilhados por todos os sistemas.
namespace InfiniteWorlds.Core
{
    /// <summary>Raridade de itens cosméticos (skins, pets). Nunca dá vantagem competitiva.</summary>
    public enum Rarity { Comum, Rara, Epica, Lendaria, Evento }

    /// <summary>Biomas do arquipélago.</summary>
    public enum Biome { Floresta, Deserto, Gelo }

    /// <summary>Modos de jogo. Duo/Squad usam a camada de rede (INetworkService).</summary>
    public enum GameMode { Solo, Duo, Squad }

    /// <summary>Habilidades auxiliares dos pets. Todas pequenas, sem quebrar o equilíbrio.</summary>
    public enum PetAbility
    {
        ImaDeMoedas,       // Atrai moedas próximas
        AtaqueAuxiliar,    // Causa 1 de dano ao inimigo mais próximo a cada 5s
        DetectorDeBaus,    // Emite um aviso quando um baú está perto
        BonusDeXP,         // +5% de XP ao completar fases
        BonusDeMoedas,     // +5% de moedas coletadas
        EspecialistaEmGelo // +10% de moedas apenas no bioma Gelo
    }

    /// <summary>Tipo de chapéu/acessório de cabeça usado pelas skins.</summary>
    public enum HatType
    {
        Nenhum, Bandana, ChapeuPirata, CapuzNinja, ChapeuDeMago,
        CapaceteAstronauta, Capacete, AntenaRobo, GorroDeGelo
    }

    /// <summary>Tipos de missão diária.</summary>
    public enum MissionType { ColetarMoedas, DerrotarInimigos, CompletarFases, AbrirBaus }
}
