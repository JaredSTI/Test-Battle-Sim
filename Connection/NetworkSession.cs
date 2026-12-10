using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Test.Connection
{
    public class NetworkSession
    {
        public bool IsHost { get; set; }
        public TcpClient? ClientConnection { get; set; }
        public List<TcpClient> ConnectedPlayers { get; } = new();

        // Player names, swapped during the join handshake (see LobbyHost / LobbyClient in connection.cs).
        public string LocalName { get; set; } = "";    // this window's player
        public string RemoteName { get; set; } = "";   // the other player (host: the client's name, client: the host's name)

        // Names travel inside '|'-separated one-line messages, so strip anything that would break that.
        public static string CleanName(string? name, string fallback)
        {
            name = (name ?? "").Replace("|", "").Replace("\r", "").Replace("\n", "").Trim();
            if (name.Length > 20) name = name[..20];
            return name.Length == 0 ? fallback : name;
        }

        // Instance event: only fires for the window(s) subscribed to THIS specific session
        public event Action<string>? OnMessageReceived;

        // Fires (on a background thread) whenever a player joins or leaves. Read ConnectedPlayers.Count for the new total.
        public event Action? ConnectedPlayersChanged;

        private CancellationTokenSource lifetime = new();
        public CancellationToken Closed => lifetime.Token;

        public void Close()
        {
            var old = lifetime;
            lifetime = new CancellationTokenSource();
            old.Cancel();

            foreach (var player in ConnectedPlayers.ToArray())
                player.Close();
            ConnectedPlayers.Clear();

            ClientConnection?.Close();
            ClientConnection = null;
            ConnectedPlayersChanged?.Invoke();
        }

        /// <summary>
        /// Call this once on the Client right after JoinLobbyAsync succeeds
        /// (and after your form has subscribed to OnMessageReceived).
        /// </summary>
        public void StartClientListener()
        {
            if (ClientConnection == null) return;
            _ = ListenToStreamAsync(ClientConnection, isHostRelay: false);
        }

        /// <summary>
        /// Call this on the Host for each player that joins.
        /// </summary>
        public void AddAndListenToPlayer(TcpClient player)
        {
            ConnectedPlayers.Add(player);
            ConnectedPlayersChanged?.Invoke();
            _ = ListenToStreamAsync(player, isHostRelay: true);
        }

        // UTF-8 WITHOUT a byte-order mark.
        private static readonly UTF8Encoding Utf8NoBom = new(false);
        private readonly SemaphoreSlim sendLock = new(1, 1);

        // Sends one whole line in ONE write, one at a time.
        // The old code made a new StreamWriter(stream, Encoding.UTF8) per message. On a network stream that writes a
        // UTF-8 BOM before EVERY message, and the receiving StreamReader only strips the first one, so every message
        // after the first arrived starting with an invisible U+FEFF character and no longer matched "STATE|", "ACTION|"...
        // Big messages could also interleave when two were sent at once.
        private async Task SendLineAsync(TcpClient target, string message)
        {
            var bytes = Utf8NoBom.GetBytes(message + "\n");
            await sendLock.WaitAsync();
            try { await target.GetStream().WriteAsync(bytes); }
            finally { sendLock.Release(); }
        }

        public async Task BroadcastAsync(string message)
        {
            if (IsHost)
            {
                await SendToAllClientsAsync(message);
            }
            else if (ClientConnection != null && ClientConnection.Connected)
            {
                await SendLineAsync(ClientConnection, message);
            }
        }

        private async Task SendToAllClientsAsync(string message, TcpClient? excludeClient = null)
        {
            foreach (var player in ConnectedPlayers.ToArray())
            {
                if (player == excludeClient) continue;

                try
                {
                    if (player.Connected)
                    {
                        await SendLineAsync(player, message);
                    }
                }
                catch
                {
                    if (ConnectedPlayers.Remove(player))
                        ConnectedPlayersChanged?.Invoke();
                }
            }
        }

        private async Task ListenToStreamAsync(TcpClient sender, bool isHostRelay)
        {
            try
            {
                using var reader = new StreamReader(sender.GetStream(), Encoding.UTF8);
                while (sender.Connected)
                {
                    string? message = await reader.ReadLineAsync();
                    if (message == null) break;
                    message = message.TrimStart('\uFEFF');   // belt and braces: drop any stray BOM character

                    OnMessageReceived?.Invoke(message);

                    if (isHostRelay)
                    {
                        await SendToAllClientsAsync(message, excludeClient: sender);
                    }
                }
            }
            catch { /* Handle disconnect */ }
            finally
            {
                if (isHostRelay && ConnectedPlayers.Remove(sender))
                    ConnectedPlayersChanged?.Invoke();
            }
        }
    }
}
