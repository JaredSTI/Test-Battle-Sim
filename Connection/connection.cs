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
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(ct, session.Closed);
            ct = linked.Token;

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
                                    // Reply with Lobby Name, the dynamic TCP port and our game version
                                    string reply = $"{NetworkSession.CleanName(lobbyName, "Lobby")}|{assignedTcpPort}|{Test.Version.Current}";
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
                    _ = HandleJoinAsync(player, session);   // handshake runs on its own so one slow client can't block the lobby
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

        // Checks the joining player's version, swaps names, and only then adds them to the session.
        static async Task HandleJoinAsync(TcpClient player, NetworkSession session)
        {
            try
            {
                var stream = player.GetStream();
                string? hello = await Handshake.ReadLineAsync(stream);
                var parts = hello?.Split('|', 3);

                if (parts == null || parts.Length < 3 || parts[0] != "HELLO")
                {
                    await Handshake.WriteLineAsync(stream, "REJECT|Not a valid join request.");
                    player.Close();
                    return;
                }
                if (parts[1] != Test.Version.Current)
                {
                    await Handshake.WriteLineAsync(stream, $"REJECT|Version mismatch: host runs {Test.Version.Current}, you run {parts[1]}.");
                    player.Close();
                    return;
                }

                string hostName = NetworkSession.CleanName(session.LocalName, "Host");
                session.RemoteName = NetworkSession.CleanName(parts[2], "Client");
                await Handshake.WriteLineAsync(stream, $"WELCOME|{hostName}");

                Console.WriteLine($"{session.RemoteName} joined from {player.Client.RemoteEndPoint}!");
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

    // Join handshake (one line each way, read byte by byte so no later message is swallowed):
    //   client -> host:  HELLO|<version>|<client name>
    //   host -> client:  WELCOME|<host name>    or    REJECT|<reason>
    public static class Handshake
    {
        static readonly UTF8Encoding Utf8NoBom = new(false);

        public static async Task WriteLineAsync(NetworkStream s, string line)
        {
            await s.WriteAsync(Utf8NoBom.GetBytes(line + "\n"));
        }

        public static async Task<string?> ReadLineAsync(NetworkStream s, int timeoutMs = 5000)
        {
            using var cts = new CancellationTokenSource(timeoutMs);
            var bytes = new List<byte>();
            var one = new byte[1];
            try
            {
                while (true)
                {
                    int n = await s.ReadAsync(one, cts.Token);
                    if (n == 0) return null;
                    if (one[0] == (byte)'\n') break;
                    bytes.Add(one[0]);
                    if (bytes.Count > 512) return null;
                }
            }
            catch (OperationCanceledException) { return null; }
            return Utf8NoBom.GetString(bytes.ToArray()).TrimEnd('\r');
        }
    }

    public class LobbyClient
    {
        public record LobbyInfo(string Name, IPAddress IpAddress, int Port, string Version);

        // How many lobbies the last scan found but hid because they run a different game version.
        public static int LastHiddenCount { get; private set; }

        // Method 1: Scans the LAN and returns all found lobbies
        public static async Task<List<LobbyInfo>> FindLobbiesAsync(int timeoutMs = 3000)
        {
            var foundLobbies = new List<LobbyInfo>();
            int hidden = 0;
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

                if (data.Length == 3 && int.TryParse(data[1], out int hostTcpPort))
                {
                    var lobby = new LobbyInfo(data[0], result.RemoteEndPoint.Address, hostTcpPort, data[2]);

                    // only lobbies running the same game version are offered
                    if (lobby.Version != Test.Version.Current) { hidden++; continue; }

                    // Avoid adding duplicate entries from the same host
                    if (!foundLobbies.Any(l => l.IpAddress.Equals(lobby.IpAddress) && l.Port == lobby.Port))
                    {
                        foundLobbies.Add(lobby);
                    }
                }
            }

            LastHiddenCount = hidden;
            return foundLobbies;
        }

        // Method 2: Connects to a specific lobby and attaches the connection to the given session.
        // Call session.StartClientListener() afterwards (once your form has subscribed to OnMessageReceived).
        public static async Task<TcpClient> JoinLobbyAsync(LobbyInfo lobby, NetworkSession session)
        {
            if (lobby.Version != Test.Version.Current)
                throw new InvalidOperationException($"That lobby runs version {lobby.Version}, you have {Test.Version.Current}.");

            var tcpClient = new TcpClient();
            try
            {
                await tcpClient.ConnectAsync(lobby.IpAddress, lobby.Port);

                // handshake: send our version + name, wait for the host's verdict + name
                var stream = tcpClient.GetStream();
                string myName = NetworkSession.CleanName(session.LocalName, "Client");
                await Handshake.WriteLineAsync(stream, $"HELLO|{Test.Version.Current}|{myName}");
                string? reply = await Handshake.ReadLineAsync(stream);
                if (reply == null) throw new InvalidOperationException("The host did not answer.");
                var parts = reply.Split('|', 2);
                if (parts[0] == "REJECT") throw new InvalidOperationException(parts.Length > 1 ? parts[1] : "The host refused the connection.");
                if (parts[0] != "WELCOME") throw new InvalidOperationException("Unexpected answer from the host.");
                session.LocalName = myName;
                session.RemoteName = NetworkSession.CleanName(parts.Length > 1 ? parts[1] : "", "Host");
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
