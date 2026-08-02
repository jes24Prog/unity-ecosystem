using System;

namespace UnityEcosystem.Gameplay.Networking
{
    public enum ConnectionStatus
    {
        Disconnected,
        Connecting,
        Connected
    }

    /// <summary>
    /// Decoupled interface for multiplayer network transport services.
    /// Allows swapping underlying engines (Netcode for GameObjects, Photon Fusion, Mirror) easily.
    /// </summary>
    public interface INetworkService
    {
        ConnectionStatus Status { get; }
        string ActiveRoomName { get; }
        
        event Action OnConnected;
        event Action OnDisconnected;
        event Action<string> OnError;

        /// <summary>
        /// Start host (acting as both server and client).
        /// </summary>
        void StartHost(string roomName, int maxPlayers);

        /// <summary>
        /// Start dedicated server only.
        /// </summary>
        void StartServer(int port);

        /// <summary>
        /// Start client, joining a host room.
        /// </summary>
        void StartClient(string roomNameOrIp);

        /// <summary>
        /// Disconnect active connection.
        /// </summary>
        void Disconnect();

        /// <summary>
        /// Send message to other connected clients.
        /// </summary>
        void SendNetMessage<T>(T message) where T : class;
    }
}
