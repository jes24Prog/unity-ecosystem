using System;
using UnityEngine;

namespace UnityEcosystem.Gameplay.Networking
{
    /// <summary>
    /// Default network transport mock wrapper to compile and demonstrate INetworkService.
    /// Can be extended with Netcode for GameObjects, Mirror, or Photon.
    /// </summary>
    public class NetcodeService : INetworkService
    {
        public ConnectionStatus Status { get; private set; } = ConnectionStatus.Disconnected;
        public string ActiveRoomName { get; private set; } = string.Empty;

        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action<string> OnError;

        public void StartHost(string roomName, int maxPlayers)
        {
            Status = ConnectionStatus.Connecting;
            Debug.Log($"[NetcodeService] Hosting server on room: {roomName} with limit {maxPlayers}...");
            
            // Simulating successful connection
            Status = ConnectionStatus.Connected;
            ActiveRoomName = roomName;
            OnConnected?.Invoke();
        }

        public void StartServer(int port)
        {
            Status = ConnectionStatus.Connecting;
            Debug.Log($"[NetcodeService] Starting dedicated server on port {port}...");
            Status = ConnectionStatus.Connected;
            OnConnected?.Invoke();
        }

        public void StartClient(string roomNameOrIp)
        {
            Status = ConnectionStatus.Connecting;
            Debug.Log($"[NetcodeService] Client joining {roomNameOrIp}...");
            Status = ConnectionStatus.Connected;
            ActiveRoomName = roomNameOrIp;
            OnConnected?.Invoke();
        }

        public void Disconnect()
        {
            if (Status == ConnectionStatus.Disconnected) return;

            Status = ConnectionStatus.Disconnected;
            ActiveRoomName = string.Empty;
            OnDisconnected?.Invoke();
            Debug.Log("[NetcodeService] Disconnected from server/room.");
        }

        public void SendNetMessage<T>(T message) where T : class
        {
            if (Status != ConnectionStatus.Connected)
            {
                OnError?.Invoke("Cannot send message. Service is not connected.");
                return;
            }
            Debug.Log($"[NetcodeService] Broadcast message of type {typeof(T).Name}");
        }
    }
}
