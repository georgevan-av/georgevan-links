// Infinite Worlds - Lobby e seleção de modo (Solo/Duo/Squad).
// No MVP a partida roda localmente; a interface INetworkService já deixa o fluxo
// pronto para plugar Photon Fusion ou Netcode for GameObjects (ver NetworkHub).
using UnityEngine;
using InfiniteWorlds.Core;
using InfiniteWorlds.Economy;
using InfiniteWorlds.Levels;
using InfiniteWorlds.UI;

namespace InfiniteWorlds.Multiplayer
{
    public static class LobbyManager
    {
        /// <summary>Modo selecionado no menu (Solo, Duo, Squad até 4).</summary>
        public static GameMode Mode = GameMode.Solo;

        /// <summary>Fase que será construída quando a cena de nível carregar.</summary>
        public static LevelDef PendingLevel;

        public static int MaxPlayers(GameMode mode) =>
            mode == GameMode.Solo ? 1 : mode == GameMode.Duo ? 2 : 4;

        /// <summary>Inicia uma fase: valida energia, cria a "sala" e carrega a cena.</summary>
        public static bool StartLevel(LevelDef def)
        {
            if (def == null) return false;

            if (!CurrencyManager.ConsumeEnergy(1))
            {
                Toast.Show("Sem energia! Espere alguns minutos para recarregar.");
                Sfx.Error();
                return false;
            }

            // Cria a sala no serviço de rede (offline no MVP; online no futuro)
            NetworkHub.Service.CreateRoom(Mode, def.id);
            if (Mode != GameMode.Solo && !NetworkHub.Service.IsOnline)
                Toast.Show("Multiplayer online em breve — iniciando a fase no modo local.");

            PendingLevel = def;
            SceneLoader.Load(def.sceneName);
            return true;
        }

        public static void ReturnToHub()
        {
            NetworkHub.Service.LeaveRoom();
            PendingLevel = null;
            SceneLoader.Load(SceneLoader.HubWorld);
        }
    }
}
