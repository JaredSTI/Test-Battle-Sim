using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Test.Connection;

namespace Test.Windows
{
    public partial class HostBattle : Form
    {
        public NetworkSession Session => session ?? throw new InvalidOperationException("Session is not initialized.");
        public List<PlyerClient> Players;
        public BattleEngine Engine = new BattleEngine();
        PlyerClient player = new PlyerClient();

        private readonly NetworkSession? session;

        public HostBattle(NetworkSession session, bool isHost, int lobbyId)
        {
            InitializeComponent();
            player.LobbyId = lobbyId;
        }

        public HostBattle(NetworkSession session)
        {
            this.session = session;
            session.OnMessageReceived += Session_OnMessageReceived;
            //public List<PlyerClient> Players => Session.ConnectedPlayers;
            FormClosed += (_, _) => session.OnMessageReceived -= Session_OnMessageReceived;
        }

        private void Session_OnMessageReceived(string message)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => Session_OnMessageReceived(message)); return; }
            HandleMessage(message);
            // TODO: handle the incoming message here
        }
        private void HandleMessage(string msg)
        {
            int sep = msg.IndexOf('|');
            string type = msg[..sep];
            string payload = msg[(sep + 1)..];

            if (type == "PLAYER")
            {
                PlyerClient? p = JsonSerializer.Deserialize<PlyerClient>(payload);
                Players.Add(p);
            }
        }
    }
}
