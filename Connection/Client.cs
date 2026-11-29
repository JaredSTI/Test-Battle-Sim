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
        public Client()
        {
            
            InitializeComponent();
            joinBtn.Visible = false;
            this.Load += Client_Load;
            if(listBox1.SelectedItem != null)
            { 
                lobbyStored = (LobbyClient.LobbyInfo)listBox1.SelectedItem;
            }
        }

        private async void Client_Load(object sender, EventArgs e)
        {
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
            NetworkSession.IsHost = false;
            NetworkSession.ClientConnection = await LobbyClient.JoinLobbyAsync(lobbyStored);
            NetworkSession.StartClientListener();

            //var tcpClient = await LobbyClient.JoinLobbyAsync(lobbyStored);
            //tcpInfoClient = tcpClient;
        }

        /*private void joinBtn_Click(object sender, EventArgs e)
        {
            this.Load += Client_Join;

            ClientBattle clientBattleWindow = new ClientBattle(NetworkSession.ClientConnection, false, 0);
            clientBattleWindow.ShowDialog();
        }*/
        private async void joinBtn_Click(object sender, EventArgs e)
        {
            if (lobbyStored == null)
            {
                MessageBox.Show("Please select a lobby first.");
                return;
            }

            joinBtn.Enabled = false; // Prevent double-clicking while connecting

            try
            {
                // 1. Connect and WAIT for it to finish before opening the next form
                NetworkSession.IsHost = false;
                NetworkSession.ClientConnection = await LobbyClient.JoinLobbyAsync(lobbyStored);
                NetworkSession.StartClientListener();

                // 2. Now NetworkSession.ClientConnection is guaranteed to be connected!
                ClientBattle clientBattleWindow = new ClientBattle(NetworkSession.ClientConnection, false, 0);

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
