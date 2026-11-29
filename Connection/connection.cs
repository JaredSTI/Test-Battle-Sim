using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace Test.Connection
{
    
    public class connection
    {

    }
    
    public class LobbyHost
    {
        int id;
        public static async Task StartLobbyAsync(string lobbyName)
        {
            int id = 1;
            // 1. Start TCP Lobby Server on port 0 (OS picks a free port automatically)
            var tcpListener = new TcpListener(IPAddress.Any, 0);
            tcpListener.Start();
            int assignedTcpPort = ((IPEndPoint)tcpListener.LocalEndpoint).Port;
            Console.WriteLine($"Lobby '{lobbyName}' running on TCP port {assignedTcpPort}");

            // 2. Listen for UDP Discovery pings on a fixed port (e.g., 45678)
            using var udpServer = new UdpClient(45678);
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    var result = await udpServer.ReceiveAsync();
                    string message = Encoding.UTF8.GetString(result.Buffer);

                    if (message == "DISCOVER_LOBBY")
                    {
                        
                        // Reply with Lobby Name and the dynamic TCP port
                        string reply = $"{lobbyName}|{assignedTcpPort}";
                        byte[] replyBytes = Encoding.UTF8.GetBytes(reply);
                        await udpServer.SendAsync(replyBytes, replyBytes.Length, result.RemoteEndPoint);
                    }
                }
            });

            // 3. Accept players joining the lobby
            while (true)
            {
                TcpClient player = await tcpListener.AcceptTcpClientAsync();
                Console.WriteLine($"Player joined from {player.Client.RemoteEndPoint}!");
                //id++;
                //byte[] message = Encoding.UTF8.GetBytes($"{id}");
                NetworkSession.IsHost = true;
                NetworkSession.AddAndListenToPlayer(player);
                // Handle player communication here...
            }
        }
    }
   public class LobbyClient
    {
        int id;
        public record LobbyInfo(string Name, IPAddress IpAddress, int Port);

        // Method 1: Scans the LAN and returns all found lobbies
        public static async Task<List<LobbyInfo>> FindLobbiesAsync(int timeoutMs = 3000)
        {
            var foundLobbies = new List<LobbyInfo>();
            using var udpClient = new UdpClient();
            udpClient.EnableBroadcast = true;

            byte[] requestBytes = Encoding.UTF8.GetBytes("DISCOVER_LOBBY");
            var broadcastEndpoint = new IPEndPoint(IPAddress.Broadcast, 45678);
            await udpClient.SendAsync(requestBytes, requestBytes.Length, broadcastEndpoint);

            var timeoutTask = Task.Delay(timeoutMs);

            while (true)
            {
                var receiveTask = udpClient.ReceiveAsync();
                var completedTask = await Task.WhenAny(receiveTask, timeoutTask);

                // Stop listening once the timeout expires
                if (completedTask == timeoutTask)
                    break;

                var result = await receiveTask;
                string[] data = Encoding.UTF8.GetString(result.Buffer).Split('|');

                if (data.Length == 2 && int.TryParse(data[1], out int hostTcpPort))
                {
                    var lobby = new LobbyInfo(data[0], result.RemoteEndPoint.Address, hostTcpPort);

                    // Avoid adding duplicate entries from the same host
                    if (!foundLobbies.Any(l => l.IpAddress.Equals(lobby.IpAddress) && l.Port == lobby.Port))
                    {
                        foundLobbies.Add(lobby);
                    }
                }
            }

            return foundLobbies;
        }

        // Method 2: Connects to a specific lobby and returns the active TcpClient
        public static async Task<TcpClient> JoinLobbyAsync(LobbyInfo lobby)
        {
            var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(lobby.IpAddress, lobby.Port);
            NetworkSession.ClientConnection = tcpClient;
            return tcpClient;
        }
    }
    public static class NetworkSession
    {
        public static bool IsHost { get; set; }
        public static TcpClient? ClientConnection { get; set; }
        public static List<TcpClient> ConnectedPlayers { get; } = new();

        // Any active Form can subscribe to this to receive incoming messages
        public static event Action<string>? OnMessageReceived;

        /// <summary>
        /// Call this once on the Client right after JoinLobbyAsync succeeds.
        /// </summary>
        public static void StartClientListener()
        {
            if (ClientConnection == null) return;
            _ = ListenToStreamAsync(ClientConnection, isHostRelay: false);
        }

        /// <summary>
        /// Call this on the Host for each player inside OnPlayerJoined.
        /// </summary>
        public static void AddAndListenToPlayer(TcpClient player)
        {
            ConnectedPlayers.Add(player);
            _ = ListenToStreamAsync(player, isHostRelay: true);
        }

        /// <summary>
        /// Broadcasts a message to everyone in the session from any Form.
        /// </summary>
        public static async Task BroadcastAsync(string message)
        {
            if (IsHost)
            {
                // Host sends directly to all connected clients
                await SendToAllClientsAsync(message);
            }
            else if (ClientConnection != null && ClientConnection.Connected)
            {
                // Client sends to Host (Host will relay it to everyone else)
                var writer = new StreamWriter(ClientConnection.GetStream(), Encoding.UTF8) { AutoFlush = true };
                await writer.WriteLineAsync(message);
            }
        }

        private static async Task SendToAllClientsAsync(string message, TcpClient? excludeClient = null)
        {
            // Iterate backwards in case a disconnected player needs to be removed
            for (int i = ConnectedPlayers.Count - 1; i >= 0; i--)
            {
                var player = ConnectedPlayers[i];
                if (player == excludeClient) continue;

                try
                {
                    if (player.Connected)
                    {
                        var writer = new StreamWriter(player.GetStream(), Encoding.UTF8) { AutoFlush = true };
                        await writer.WriteLineAsync(message);
                    }
                }
                catch
                {
                    // Player disconnected
                    ConnectedPlayers.RemoveAt(i);
                }
            }
        }

        private static async Task ListenToStreamAsync(TcpClient sender, bool isHostRelay)
        {
            try
            {
                using var reader = new StreamReader(sender.GetStream(), Encoding.UTF8);
                while (sender.Connected)
                {
                    string? message = await reader.ReadLineAsync();
                    if (message == null) break; // Disconnected cleanly

                    // 1. Trigger event so the Host or Client UI updates
                    OnMessageReceived?.Invoke(message);

                    // 2. If we are the Host, forward this client's message to all OTHER players
                    if (isHostRelay)
                    {
                        await SendToAllClientsAsync(message, excludeClient: sender);
                    }
                }
            }
            catch { /* Handle abrupt disconnect */ }
            finally
            {
                if (isHostRelay) ConnectedPlayers.Remove(sender);
            }
        }
    }

}
