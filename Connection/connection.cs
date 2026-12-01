using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Test.Connection
{

    public class connection
    {

    }

    public class LobbyHost
    {
        /// <summary>
        /// Starts the lobby; every joining player is added to the given session.
        /// Runs until the token is cancelled. Throws SocketException if a port can't be opened.
        /// </summary>
        public static async Task StartLobbyAsync(string lobbyName, NetworkSession session, CancellationToken ct = default)
        {
            TcpListener tcpListener = null;
            UdpClient udpServer = null;

            try
            {
                // 1. Start TCP Lobby Server on port 0 (OS picks a free port automatically)
                tcpListener = new TcpListener(IPAddress.Any, 0);
                tcpListener.Start();
                int assignedTcpPort = ((IPEndPoint)tcpListener.LocalEndpoint).Port;
                Console.WriteLine($"Lobby '{lobbyName}' running on TCP port {assignedTcpPort}");

                // 2. Listen for UDP Discovery pings on a fixed port (throws SocketException if it's taken)
                udpServer = new UdpClient(45678);
                var udp = udpServer; // captured by the task below

                _ = Task.Run(async () =>
                {
                    try
                    {
                        while (!ct.IsCancellationRequested)
                        {
                            try
                            {
                                var result = await udp.ReceiveAsync(ct);
                                string message = Encoding.UTF8.GetString(result.Buffer);

                                if (message == "DISCOVER_LOBBY")
                                {
                                    // Reply with Lobby Name and the dynamic TCP port
                                    string reply = $"{lobbyName}|{assignedTcpPort}";
                                    byte[] replyBytes = Encoding.UTF8.GetBytes(reply);
                                    await udp.SendAsync(replyBytes, replyBytes.Length, result.RemoteEndPoint);
                                }
                            }
                            catch (SocketException)
                            {
                                // A bad packet / unreachable peer shouldn't stop discovery.
                            }
                        }
                    }
                    catch (OperationCanceledException) { }
                    catch (ObjectDisposedException) { }
                }, ct);

                // 3. Accept players joining the lobby
                while (!ct.IsCancellationRequested)
                {
                    TcpClient player = await tcpListener.AcceptTcpClientAsync(ct);
                    try
                    {
                        Console.WriteLine($"Player joined from {player.Client.RemoteEndPoint}!");
                        session.IsHost = true;
                        session.AddAndListenToPlayer(player);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to add player: {ex.Message}");
                        player.Close();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Lobby closed normally.
            }
            finally
            {
                tcpListener?.Stop();
                udpServer?.Dispose();
            }
        }
    }

    public class LobbyClient
    {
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
            try
            {
                await tcpClient.ConnectAsync(lobby.IpAddress, lobby.Port);
            }
            catch
            {
                tcpClient.Dispose();
                throw;
            }
            session.IsHost = false;
            session.ClientConnection = tcpClient;
            return tcpClient;
        }
    }

}
