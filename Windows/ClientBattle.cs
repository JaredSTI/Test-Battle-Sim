using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Test.Connection;
using static System.Collections.Specialized.BitVector32;
using System.Drawing.Drawing2D;

namespace Test.Windows
{
    public partial class ClientBattle : Form
    {
        private readonly NetworkSession session;
        PlyerClient player = new PlyerClient();
        public ClientBattle(NetworkSession session, bool isHost, int id)
        {

            InitializeComponent();
            this.session = session;

            teamLoad();
            SendClient("");
            session.OnMessageReceived += Session_OnMessageReceived;
            FormClosed += (_, _) => session.OnMessageReceived -= Session_OnMessageReceived;
            
        }

        private void Session_OnMessageReceived(string message)
        {
            // Messages arrive on a background thread; marshal to the UI thread before touching controls.
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => Session_OnMessageReceived(message)); return; }
            if (message.ToString().Equals("1"))
            {
                player.LobbyId = 1;
            }
            else if (message.ToString().Equals("2"))
            {
                player.LobbyId = 2;
            }
            else if (message.ToString().Equals("3"))
            {
                player.LobbyId = 3;
            }
            else if (message.ToString().Equals("4"))
            {
                player.LobbyId = 4;
            }
            else
            {
                // Handle other messages as needed
            }
            // TODO: handle the incoming message here
        }
        // Sending: type tag + JSON (System.Text.Json writes compact JSON on one line by default)
        private async void SendMessage(string typeTag, object payload)
        {
            var message = $"{typeTag}:{JsonSerializer.Serialize(payload)}";
            await session.BroadcastAsync(message);
        }
        private async void SendClient(string message)
        {
            string json = JsonSerializer.Serialize(player);
            await session.BroadcastAsync($"PLAYER|{json}");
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

        // Receiving

    }

}

