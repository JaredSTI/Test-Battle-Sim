using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Test.Connection
{
    public partial class Client : Form
    {
        public Client()
        {
            InitializeComponent();
            this.Load += Client_Load;
        }

        private async void Client_Load(object sender, EventArgs e)
        {
            // 1. Await the async method to get the actual result
            var lobbies = await LobbyClient.FindLobbiesAsync();

            // 2. Clear and populate the ListBox
            listBox1.Items.Clear();

            if (lobbies != null)
            {
                // Use AddRange if FindLobbiesAsync returns a collection/array
                listBox1.Items.AddRange(lobbies.ToArray());
            }
        }

    }
}
