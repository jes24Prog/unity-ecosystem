using System;
using System.Collections.Generic;

namespace UnityEcosystem.Gameplay.Networking
{
    [Serializable]
    public class LobbyRoom
    {
        public string LobbyId;
        public string Title;
        public int CurrentPlayers;
        public int MaxPlayers;
        public string ConnectionString;
    }

    /// <summary>
    /// Matchmaking lobby registration and query service interface.
    /// </summary>
    public interface ILobbyService
    {
        event Action<List<LobbyRoom>> OnLobbyListUpdated;

        /// <summary>
        /// Register a new lobby to the service.
        /// </summary>
        void CreateLobby(string title, int maxPlayers, Action<LobbyRoom> onSuccess, Action<string> onFailure);

        /// <summary>
        /// Refresh the lists of active public lobbies.
        /// </summary>
        void RefreshLobbies();

        /// <summary>
        /// Join a specific lobby using its ID.
        /// </summary>
        void JoinLobby(string lobbyId, Action<LobbyRoom> onSuccess, Action<string> onFailure);

        /// <summary>
        /// Leave active lobby.
        /// </summary>
        void LeaveLobby();
    }
}
