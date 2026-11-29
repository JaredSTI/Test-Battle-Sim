using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Test.Connection
{
    public class NetworkSession
    {
        public bool IsHost { get; set; }
        public TcpClient? ClientConnection { get; set; }
        public List<TcpClient> ConnectedPlayers { get; } = new();

        // Instance event: only fires for the window(s) subscribed to THIS specific session
        public event Action<string>? OnMessageReceived;

        // Fires (on a background thread) whenever a player joins or leaves. Read ConnectedPlayers.Count for the new total.
        public event Action? ConnectedPlayersChanged;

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

        public async Task BroadcastAsync(string message)
        {
            if (IsHost)
            {
                await SendToAllClientsAsync(message);
            }
            else if (ClientConnection != null && ClientConnection.Connected)
            {
                var writer = new StreamWriter(ClientConnection.GetStream(), Encoding.UTF8) { AutoFlush = true };
                await writer.WriteLineAsync(message);
            }
        }

        private async Task SendToAllClientsAsync(string message, TcpClient? excludeClient = null)
        {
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
                    ConnectedPlayers.RemoveAt(i);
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
