using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Test.Windows
{
    public partial class ClientBattle : Form
    {
        public ClientBattle(TcpClient tcpinfo, bool isHost, int id)
        {
            InitializeComponent();
        }
    }
}
