// Infinite Worlds - Abstração da camada de rede.
//
// ARQUITETURA MULTIPLAYER:
// Todo o jogo conversa apenas com INetworkService (nunca com a lib de rede direto).
// Para ativar multiplayer online:
//   1. Instale "Netcode for GameObjects" (com.unity.netcode.gameobjects) OU Photon Fusion.
//   2. Crie uma classe NetcodeNetworkService : INetworkService que:
//      - CreateRoom  → NetworkManager.StartHost() + lobby (Unity Lobby/Relay ou Photon Rooms)
//      - JoinRoom    → StartClient()
//      - Sincronize posição/rotação com NetworkTransform no prefab do jogador
//      - Sincronize nome/skin/pet como NetworkVariables (strings de id)
//      - SendEmote   → RPC para todos os clientes
//   3. Troque a implementação em NetworkHub.Service.
// O resto do jogo (lobby, fases, HUD) não precisa mudar.
using System;
using InfiniteWorlds.Core;

namespace InfiniteWorlds.Multiplayer
{
    public interface INetworkService
    {
        /// <summary>true quando conectado a um servidor real (Photon/NGO).</summary>
        bool IsOnline { get; }

        /// <summary>Jogadores na sala atual (1 no modo local).</summary>
        int PlayerCount { get; }

        GameMode CurrentMode { get; }

        void CreateRoom(GameMode mode, string levelId);
        void JoinRoom(string roomCode);
        void LeaveRoom();

        /// <summary>Envia um emote para todos na sala.</summary>
        void SendEmote(string emote);

        /// <summary>Disparado quando alguém (inclusive você) manda um emote.</summary>
        event Action<string, string> EmoteReceived; // (nomeDoJogador, emote)
    }

    /// <summary>Ponto único de acesso à rede. Trocar a implementação aqui liga o online.</summary>
    public static class NetworkHub
    {
        public static INetworkService Service = new LocalNetworkService();
    }
}
