using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using Test.Windows;

namespace Test.Connection
{
    public partial class Client : Form
    {

        // This window's own session (passed on to ClientBattle)
        readonly NetworkSession session = new NetworkSession();
        public Client()
        {
            InitializeComponent();
            joinBtn.Visible = false;
            this.Load += Client_Load;
        }

        private async void Client_Load(object sender, EventArgs e)
        {
            if (!TeamValidator.CheckSavedTeam(this, "join a lobby"))
            {
                BeginInvoke(new Action(Close));
                return;
            }

            session.LocalName = NetworkSession.CleanName(Host.ShowInputDialog("Enter your name:", "Player name"), "Client");
            await RefreshLobbiesAsync();
        }

        private async void refreshBtn_Click(object sender, EventArgs e)
        {
            await RefreshLobbiesAsync();
        }

        private async Task RefreshLobbiesAsync()
        {
            refreshBtn.Enabled = false;   // prevent overlapping scans
            joinBtn.Enabled = false;
            refreshBtn.Text = "Searching...";

            try
            {
                var lobbies = await LobbyClient.FindLobbiesAsync();

                if (IsDisposed) return; // form closed while searching

                int hidden = LobbyClient.LastHiddenCount;
                Text = hidden > 0 ? $"Client ({hidden} lobby(s) hidden: different version {Test.Version.Current} needed)" : "Client";

                listBox1.Items.Clear();

                if (lobbies == null || lobbies.Count == 0)
                {
                    joinBtn.Visible = false;
                    // No MessageBox here, so repeated refreshes aren't annoying.
                    // Optionally show a label instead: statusLabel.Text = "No lobbies found.";
                    return;
                }

                listBox1.Items.AddRange(lobbies.ToArray());
                listBox1.SelectedIndex = 0;
                joinBtn.Visible = true;
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show($"Could not search for lobbies: {ex.Message}");
            }
            finally
            {
                if (!IsDisposed)
                {
                    refreshBtn.Enabled = true;
                    joinBtn.Enabled = true;
                    refreshBtn.Text = "Refresh";
                }
            }
        }

        private async void joinBtn_Click(object sender, EventArgs e)
        {
            // Re-check: the team may have been edited in the Team Builder since this window opened.
            if (!TeamValidator.CheckSavedTeam(this, "join a lobby")) return;

            // Read the selection at click time so it always matches what the user picked.
            if (listBox1.SelectedItem is not LobbyClient.LobbyInfo selectedLobby)
            {
                MessageBox.Show("Please select a lobby first.");
                return;
            }

            joinBtn.Enabled = false; // Prevent double-clicking while connecting

            try
            {
                // 1. Connect and WAIT for it to finish before opening the next form
                await LobbyClient.JoinLobbyAsync(selectedLobby, session);

                // 2. Create the battle window first so it can subscribe to session.OnMessageReceived,
                //    then start listening so no early messages are missed.
                ClientBattle clientBattleWindow = new ClientBattle(session, false, 0);
                session.StartClientListener();

                // 3. Use Show() + Hide() instead of ShowDialog() so forms transition cleanly
                clientBattleWindow.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to join lobby: {ex.Message}");
                joinBtn.Enabled = true;
            }
        }
    }
}
