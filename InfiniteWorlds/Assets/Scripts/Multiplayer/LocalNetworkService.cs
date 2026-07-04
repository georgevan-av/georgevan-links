// Infinite Worlds - Implementação offline do INetworkService (MVP).
// Simula uma sala local de 1 jogador; emotes ecoam localmente.
using System;
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Save;

namespace InfiniteWorlds.Multiplayer
{
    public class LocalNetworkService : INetworkService
    {
        public bool IsOnline => false;
        public int PlayerCount { get; private set; }
        public GameMode CurrentMode { get; private set; } = GameMode.Solo;

        public event Action<string, string> EmoteReceived;

        public void CreateRoom(GameMode mode, string levelId)
        {
            CurrentMode = mode;
            PlayerCount = 1;
            Debug.Log($"[Rede] Sala local criada: modo {mode}, fase {levelId} (máx {LobbyManager.MaxPlayers(mode)} jogadores)");
        }

        public void JoinRoom(string roomCode)
        {
            Debug.Log("[Rede] Entrar em sala por código estará disponível na versão online.");
        }

        public void LeaveRoom()
        {
            PlayerCount = 0;
        }

        public void SendEmote(string emote)
        {
            // Ecoa localmente para o próprio jogador ver o balão
            EmoteReceived?.Invoke(SaveSystem.Data.playerName, emote);
        }
    }
}
