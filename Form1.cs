using Test.Connection;
using Test;
using Test.Sqlclientbattlerecord;
namespace Test
{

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

        private void button1_Click(object sender, EventArgs e)
        {
            BattleRecord recordWindown = new BattleRecord();
            recordWindown.ShowDialog();
        }
    }
    public class Version
    {
        public const string Current = "1.0.3";

    }
}
