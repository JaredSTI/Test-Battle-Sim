using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Test.Sqlclientbattlerecord
{
    public partial class BattleRecord : Form
    {
        public BattleRecord()
        {
            InitializeComponent();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Load += (_, _) => Try(Reload);
            addRecordbtn.Click += (_, _) => Try(AddRecord);
            modifyExistingRecordbtn.Click += (_, _) => Try(ModifyRecord);
            deleteRecordbtn.Click += (_, _) => Try(DeleteRecord);
        }

        void Reload() => dataGridView1.DataSource = BattleRecordDb.GetAll();

        DataRow? Selected => (dataGridView1.CurrentRow?.DataBoundItem as DataRowView)?.Row;

        void Try(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Battle Record"); }
        }

        void AddRecord()
        {
            if (Edit(null)) Reload();
        }

        void ModifyRecord()
        {
            if (Selected is { } row && Edit(row)) Reload();
        }

        void DeleteRecord()
        {
            if (Selected is not { } row) return;
            int id = (int)row["BattleId"];
            if (MessageBox.Show(this, $"Delete battle #{id}?", "Delete", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            BattleRecordDb.Delete(id);
            Reload();
        }

        // Small window
        bool Edit(DataRow? row)
        {
            using var dialog = new Form
            {
                Text = row == null ? "Add Record" : "Modify Record",
                ClientSize = new Size(320, 230),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
            };
            var host = new TextBox { MaxLength = 50 };
            var client = new TextBox { MaxLength = 50 };
            var winner = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var score = new TextBox { MaxLength = 20, PlaceholderText = "e.g. 2 - 0" };
            var date = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            winner.Items.AddRange(["Host", "Client", "Draw"]);
            winner.SelectedIndex = 0;

            if (row != null)
            {
                host.Text = (string)row["HostPlayer"];
                client.Text = (string)row["ClientPlayer"];
                score.Text = (string)row["FinalScore"];
                date.Value = (DateTime)row["BattleDate"];
                string w = (string)row["Winner"];
                winner.SelectedIndex = w == "Draw" ? 2 : w == host.Text ? 0 : 1;
            }

            (string, Control)[] fields = [("Host", host), ("Client", client), ("Winner", winner), ("Score", score), ("Date", date)];
            int y = 15;
            foreach (var (label, box) in fields)
            {
                dialog.Controls.Add(new Label { Text = label, Location = new Point(15, y + 3), AutoSize = true });
                box.SetBounds(90, y, 210, 23);
                dialog.Controls.Add(box);
                y += 33;
            }
            var save = new Button { Text = "Save", DialogResult = DialogResult.OK, Location = new Point(225, 190) };
            dialog.Controls.Add(save);
            dialog.AcceptButton = save;

            if (dialog.ShowDialog(this) != DialogResult.OK) return false;
            string h = host.Text.Trim(), c = client.Text.Trim();
            if (h == "" || c == "" || score.Text.Trim() == "")
            {
                MessageBox.Show(this, "Host, client and score are required.", "Battle Record");
                return false;
            }
            string? won = winner.SelectedIndex == 0 ? h : winner.SelectedIndex == 1 ? c : null;
            if (row == null) BattleRecordDb.Add(h, c, won, score.Text.Trim(), date.Value);
            else BattleRecordDb.Update((int)row["BattleId"], h, c, won, score.Text.Trim(), date.Value);
            return true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
