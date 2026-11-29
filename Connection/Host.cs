using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Test.Windows;
using static System.Collections.Specialized.BitVector32;

namespace Test.Connection
{
    public partial class Host : Form
    {
        string lobbyName;
        public int id;

        // This window's own session (not shared with any other window)
        public NetworkSession Session { get; } = new NetworkSession();

        public Host()
        {
            InitializeComponent();
            lobbyName = ShowInputDialog("Enter Lobby Name:", "NGGER");
            this.Load += Host_Load;
            Session.IsHost = true;
            totalPlayers.Text = $"Total Players: {1}";
        }

        private async void Host_Load(object sender, EventArgs e)
        {
            // Subscribe BEFORE starting the lobby: StartLobbyAsync runs forever, so code after the await never executes.
            Session.ConnectedPlayersChanged += Session_ConnectedPlayersChanged;
            FormClosed += (_, _) => Session.ConnectedPlayersChanged -= Session_ConnectedPlayersChanged;

            await LobbyHost.StartLobbyAsync(lobbyName, Session);
        }

        private async void Session_ConnectedPlayersChanged()
        {
            // Raised on a background thread, so hop to the UI thread first.
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(Session_ConnectedPlayersChanged); return; }
            int i = 0;
            if (Session.IsHost) i = 1; else i = 0;
            totalPlayers.Text = $"Total Players: {Session.ConnectedPlayers.Count + i}";
            await Session.BroadcastAsync($"{Session.ConnectedPlayers.Count + i}");

        }
        public static string ShowInputDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 260, Width = 100, Top = 85, DialogResult = DialogResult.OK };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private async void StartBtn_Click(object sender, EventArgs e)
        {
            HostBattle hostBattleWindow = new HostBattle(Session, false, 1);
            //Session.StartHostListener();
        }
    }
}