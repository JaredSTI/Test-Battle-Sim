using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Test.Connection
{
    public partial class Host : Form
    {
        public Host()
        {
            InitializeComponent();
            this.Load += Host_Load;
        }

        private async void Host_Load(object sender, EventArgs e)
        {
            // 1. Await the async method to get the actual result
            await LobbyHost.StartLobbyAsync("default");

            
        }
    }
}
