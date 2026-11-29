using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using Test.Windows;

namespace Test.Connection
{
    public partial class Client : Form
    {
        TcpClient tcpInfoClient;
        LobbyClient.LobbyInfo lobbyStored;
        // This window's own session (passed on to ClientBattle)
        readonly NetworkSession session = new NetworkSession();
        public Client()
        {

            InitializeComponent();
            joinBtn.Visible = false;
            this.Load += Client_Load;
            if (listBox1.SelectedItem != null)
            {
                lobbyStored = (LobbyClient.LobbyInfo)listBox1.SelectedItem;
            }
        }

        private async void Client_Load(object sender, EventArgs e)
        {
            // Don't let anyone browse lobbies with a missing or illegal team.
            if (!TeamValidator.CheckSavedTeam(this, "join a lobby"))
            {
                BeginInvoke(new Action(Close));
                return;
            }

            // 1. Await the async method to get the actual result
            var lobbies = await LobbyClient.FindLobbiesAsync();

            // 2. Clear and populate the ListBox
            listBox1.Items.Clear();

            if (lobbies != null)
            {

                joinBtn.Visible = true;
                // Use AddRange if FindLobbiesAsync returns a collection/array
                listBox1.Items.AddRange(lobbies.ToArray());
                listBox1.SelectedIndex = 0;
                if (listBox1.SelectedIndex >= 0)
                {
                    lobbyStored = lobbies[listBox1.SelectedIndex]; // Store the first lobby for later use
                }

            }
        }
        private async void Client_Join(object sender, EventArgs e)
        {
            await LobbyClient.JoinLobbyAsync(lobbyStored, session);
            session.StartClientListener();

            //var tcpClient = await LobbyClient.JoinLobbyAsync(lobbyStored);
            //tcpInfoClient = tcpClient;
        }

        /*private void joinBtn_Click(object sender, EventArgs e)
        {
            this.Load += Client_Join;

            ClientBattle clientBattleWindow = new ClientBattle(session, false, 0);
            clientBattleWindow.ShowDialog();
        }*/
        private async void joinBtn_Click(object sender, EventArgs e)
        {
            // Re-check: the team may have been edited in the Team Builder since this window opened.
            if (!TeamValidator.CheckSavedTeam(this, "join a lobby")) return;

            if (lobbyStored == null)
            {
                MessageBox.Show("Please select a lobby first.");
                return;
            }

            joinBtn.Enabled = false; // Prevent double-clicking while connecting

            try
            {
                // 1. Connect and WAIT for it to finish before opening the next form
                await LobbyClient.JoinLobbyAsync(lobbyStored, session);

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
