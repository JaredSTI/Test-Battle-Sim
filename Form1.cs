using Test.Connection;
using Test;

namespace Test
{
    public class Version
    {
        public const string Current = "1.0.0";
    }
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Client clientLobbyWindow = new Client();
            clientLobbyWindow.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Teambuilderbtn_Click(object sender, EventArgs e)
        {
            //Teambuilder teamWindow = new Teambuilder();
            //teamWindow.ShowDialog();
            TeamBuilder teamWindow = new TeamBuilder();
            teamWindow.ShowDialog();
        }

        private void Hostbtn_Click(object sender, EventArgs e)
        {
            Host hostingWindow = new Host();
            hostingWindow.Show();
        }
    }
}
