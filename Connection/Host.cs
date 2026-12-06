using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Test.Windows;
using static System.Collections.Specialized.BitVector32;

namespace Test.Connection
{
    public partial class Host : Form
    {
        string lobbyName;
        public int lobbyId = 0;
        public int id;
        readonly bool teamOk;   // false -> window closes itself as soon as it loads

        // Cancelled when this window closes so the lobby's sockets get released
        readonly CancellationTokenSource lobbyCts = new CancellationTokenSource();

        // This window's own session (not shared with any other window)
        public NetworkSession Session { get; } = new NetworkSession();

        public Host()
        {
            lobbyId++;
            InitializeComponent();
            teamOk = TeamValidator.CheckSavedTeam(null, "host a lobby");
            lobbyName = teamOk ? ShowInputDialog("Enter Lobby Name:", "Lobby") : "";
            if (teamOk) Session.LocalName = NetworkSession.CleanName(ShowInputDialog("Enter your name:", "Player name"), "Host");
            this.Load += Host_Load;
            Session.IsHost = true;
            totalPlayers.Text = $"Total Players: {1}";
            forceStart();
        }

        private async void Host_Load(object sender, EventArgs e)
        {
            if (!teamOk)
            {
                BeginInvoke(new Action(Close));
                return;
            }

            // Subscribe BEFORE starting the lobby: StartLobbyAsync runs forever, so code after the await never executes.
            Session.ConnectedPlayersChanged += Session_ConnectedPlayersChanged;
            FormClosed += (_, _) =>
            {
                Session.ConnectedPlayersChanged -= Session_ConnectedPlayersChanged;
                lobbyCts.Cancel(); // stops the listeners and frees the ports
            };

            try
            {
                await LobbyHost.StartLobbyAsync(lobbyName, Session, lobbyCts.Token);
            }
            catch (OperationCanceledException)
            {
                // Window closed; nothing to report.
            }
            catch (SocketException ex)
            {
                if (IsDisposed) return;
                MessageBox.Show(
                    $"Could not start the lobby. A port may already be in use (is another lobby running?).\n\n{ex.Message}",
                    "Lobby error");
                Close();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Lobby stopped unexpectedly: {ex.Message}", "Lobby error");
                Close();
            }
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
            // Re-check: the team may have been edited in the Team Builder since this window opened.
            if (!TeamValidator.CheckSavedTeam(this, "start the battle")) return;

            //HostBattle hostBattleWindow = new HostBattle(Session, true, lobbyId);
            //hostBattleWindow.Show();
            //Session.StartHostListener();
        }
        private async void forceStart()
        {
            if (!TeamValidator.CheckSavedTeam(this, "start the battle")) return;

            HostBattle hostBattleWindow = new HostBattle(Session, true, lobbyId);
            hostBattleWindow.Show();
        }
    }
}
