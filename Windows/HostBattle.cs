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
        public List<PlyerClient>? Players;
        public BattleEngine Engine = new BattleEngine();
        PlyerClient player = new PlyerClient();

        private readonly NetworkSession? session;

        public HostBattle(NetworkSession session, bool isHost, int lobbyId)
        {
            InitializeComponent();
            player.LobbyId = lobbyId;
            teamLoad();
            Players?.Add(player);
            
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
            if (message.ToString().Contains("PLAYER"))
            {
                HandleMessage(message);

            }
            else if (message.ToString().Contains("MOVE"))
            {
                compileActions(message);
            }
            else
            {
                // Handle other messages as needed
                HandleMessage(message);
            }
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
                p.LobbyId = player.LobbyId;
                Players?.Add(p);
            }
        }
        private void startBtn_Click(object sender, EventArgs e)
        {
            Engine.playerData(Players);
        }
        private void compileActions(string msg)
        {
            int sep = msg.IndexOf('|');
            string type = msg[..sep];
            string payload = msg[(sep + 1)..];
            if (type == "MOVE")
            {
                
                //Engine.CompileActions(move);
            }
        }
        private void compileActionsBtn_Click(object sender, EventArgs e)
        {
            
        }
        void teamLoad()
        {
            if (TeamLoader.TryLoad(out var team))
            {
                player.currentTeam = team;            // may warn about null, since out is Team?; use team! to silence it
                player.currentMon = team!.party[0];  // lead Pokémon, so the engine has something to fight with
            }
            else
            {
                // no saved team, or it failed validation (TryLoad returns false instead of throwing)
            }
        }
    }
}
