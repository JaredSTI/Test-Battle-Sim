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
        /// <summary>Starts the lobby; every joining player is added to the given session.</summary>
        public static async Task StartLobbyAsync(string lobbyName, NetworkSession session)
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
                session.IsHost = true;
                session.AddAndListenToPlayer(player);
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

        // Method 2: Connects to a specific lobby and attaches the connection to the given session.
        // Call session.StartClientListener() afterwards (once your form has subscribed to OnMessageReceived).
        public static async Task<TcpClient> JoinLobbyAsync(LobbyInfo lobby, NetworkSession session)
        {
            var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(lobby.IpAddress, lobby.Port);
            session.IsHost = false;
            session.ClientConnection = tcpClient;
            return tcpClient;
        }
    }

}
