using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Test
{
    // Showdown-style teambuilder. Layout lives in the .Designer.cs (open it in the designer).
    // Usage:  new TeamBuilder().Show();
    public partial class TeamBuilder : Form
    {
        // ---- data loaded from pokemon.db (filled in TeamBuilder_Load, never at design time) ----
        readonly List<string> species = new();
        readonly List<string> moves = new();
        // species name -> its abilities (Ability, Ability2, Ability3 where present and non-empty)
        readonly Dictionary<string, List<string>> abilitiesBySpecies = new(StringComparer.OrdinalIgnoreCase);

        // pokemon.db has no Items table, so this stays a code list. Add more as you like.
        static readonly string[] Items =
        {
            "", "Leftovers", "Choice Band", "Choice Specs", "Choice Scarf", "Life Orb", "Focus Sash",
            "Sitrus Berry", "Lum Berry", "Shell Bell", "Scope Lens", "Quick Claw", "Light Ball", "Soul Dew"
        };

        static readonly string[] StatNames = { "HP", "Atk", "Def", "SpA", "SpD", "Spe" };
        const int MaxTotalEv = 510;

        readonly List<SetData> team = Enumerable.Range(0, 6).Select(_ => new SetData()).ToList();
        int current = 0;
        bool loading = true;   // true while InitializeComponent / setup runs, so event handlers stay quiet

        ComboBox[] moveBoxes = null!;
        NumericUpDown[] evBoxes = null!;

        public TeamBuilder()
        {
            InitializeComponent();

            moveBoxes = new[] { move1Box, move2Box, move3Box, move4Box };
            evBoxes = new[] { evHp, evAtk, evDef, evSpa, evSpd, evSpe };

            foreach (var s in team) slotsList.Items.Add(SlotText(s));
            itemBox.Items.AddRange(Items);

            // Database access happens in Load, which the Visual Studio designer never raises,
            // so the form still opens in the designer even when pokemon.db is missing.
            Load += TeamBuilder_Load;
        }

        private void TeamBuilder_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            try
            {
                ReadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Couldn't read pokemon.db:\n{ex.Message}", "Team Builder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            speciesBox.Items.AddRange(species.ToArray());
            foreach (var m in moveBoxes)
            {
                m.Items.Add("");
                m.Items.AddRange(moves.ToArray());
            }

            loading = false;
            slotsList.SelectedIndex = 0;   // fires slotsList_SelectedIndexChanged -> LoadCurrent
        }

        // ---------- database ----------

        static string DbPath()
        {
            // The app creates/uses "pokemon.db" next to the exe (relative to the working directory).
            string next2Exe = Path.Combine(AppContext.BaseDirectory, "pokemon.db");
            return File.Exists(next2Exe) ? next2Exe : "pokemon.db";
        }

        void ReadData()
        {
            string path = DbPath();
            if (!File.Exists(path))
                throw new FileNotFoundException("pokemon.db was not found next to the application.", path);

            // ReadOnly so a missing/wrong path can never silently create an empty database.
            var cs = new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly }.ToString();
            using var connection = new SqliteConnection(cs);
            connection.Open();

            // ---- Pokémon + abilities (one query; columns are looked up by name) ----
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Pokemon ORDER BY Name";
                using var r = cmd.ExecuteReader();

                // Ability3 only exists in some versions of the table, so check which columns are there.
                var columns = Enumerable.Range(0, r.FieldCount)
                    .ToDictionary(r.GetName, i => i, StringComparer.OrdinalIgnoreCase);
                string[] abilityColumns = { "Ability", "Ability2", "Ability3" };

                while (r.Read())
                {
                    string name = r.GetString(columns["Name"]);

                    var abilities = new List<string>();
                    foreach (var col in abilityColumns)
                    {
                        if (!columns.TryGetValue(col, out int idx) || r.IsDBNull(idx)) continue;
                        string a = r.GetString(idx).Trim();
                        if (a.Length > 0 && !abilities.Contains(a)) abilities.Add(a);
                    }

                    species.Add(name);
                    abilitiesBySpecies[name] = abilities;
                }
            }

            // ---- Moves ----
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Name FROM Moves ORDER BY Name";
                using var r = cmd.ExecuteReader();
                while (r.Read()) moves.Add(r.GetString(0));
            }
        }

        // ---------- event handlers (wired in the designer) ----------

        private void slotsList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (loading || slotsList.SelectedIndex < 0) return;
            current = slotsList.SelectedIndex;
            LoadCurrent();
        }

        private void speciesBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Field_Changed (TextChanged) already refreshes the ability list; nothing extra needed here.
        }

        private void Field_Changed(object? sender, EventArgs e)
        {
            if (loading) return;
            if (sender == speciesBox)
                RebuildAbilityList(speciesBox.Text.Trim(), abilityBox.Text.Trim());
            SaveCurrent();
        }

        // keep total EVs <= 510 by trimming the box that was just changed
        private void Ev_ValueChanged(object? sender, EventArgs e)
        {
            if (loading || evBoxes == null) return;
            var box = (NumericUpDown)sender!;
            int total = evBoxes.Sum(b => (int)b.Value);
            if (total > MaxTotalEv)
            {
                loading = true;
                box.Value = Math.Max(0, box.Value - (total - MaxTotalEv));
                loading = false;
            }
            SaveCurrent();
        }

        private void clearBtn_Click(object? sender, EventArgs e)
        {
            team[current] = new SetData();
            LoadCurrent();
            RefreshSlotText();
            RefreshExport();
        }

        // ---------- logic ----------

        static string SlotText(SetData s) =>
            string.IsNullOrWhiteSpace(s.Species) ? "(empty)" : s.Species;

        // Fill the ability dropdown with the selected species' abilities.
        // Keeps the current ability if it is valid, otherwise picks the first one.
        // If the species text isn't a known species yet (e.g. half-typed), leaves the list alone.
        void RebuildAbilityList(string speciesName, string keep)
        {
            if (!abilitiesBySpecies.TryGetValue(speciesName, out var list)) return;

            bool prev = loading;
            loading = true;   // clearing/setting items fires TextChanged; don't save half-states
            abilityBox.Items.Clear();
            abilityBox.Items.AddRange(list.ToArray());
            abilityBox.Text = list.Contains(keep, StringComparer.OrdinalIgnoreCase)
                ? keep
                : (list.Count > 0 ? list[0] : "");
            loading = prev;
        }

        // team -> controls
        void LoadCurrent()
        {
            loading = true;
            var s = team[current];
            speciesBox.Text = s.Species;
            nickBox.Text = s.Nickname;
            levelBox.Value = s.Level;
            RebuildAbilityList(s.Species, s.Ability);
            if (!abilitiesBySpecies.ContainsKey(s.Species))
            {
                abilityBox.Items.Clear();
                abilityBox.Text = s.Ability;
            }
            itemBox.Text = s.Item;
            for (int i = 0; i < 4; i++) moveBoxes[i].Text = s.Moves[i];
            for (int i = 0; i < 6; i++) evBoxes[i].Value = s.Evs[i];
            loading = false;
            UpdateEvTotal();
            RefreshExport();
        }

        // controls -> team
        void SaveCurrent()
        {
            if (loading || evBoxes == null) return;
            var s = team[current];
            s.Species = speciesBox.Text.Trim();
            s.Nickname = nickBox.Text.Trim();
            s.Level = (int)levelBox.Value;
            s.Ability = abilityBox.Text.Trim();
            s.Item = itemBox.Text.Trim();
            for (int i = 0; i < 4; i++) s.Moves[i] = moveBoxes[i].Text.Trim();
            for (int i = 0; i < 6; i++) s.Evs[i] = (int)evBoxes[i].Value;
            RefreshSlotText();
            UpdateEvTotal();
            RefreshExport();
        }

        void UpdateEvTotal()
        {
            int total = evBoxes.Sum(b => (int)b.Value);
            evTotalLabel.Text = $"Total: {total} / {MaxTotalEv}";
            evTotalLabel.ForeColor = total >= MaxTotalEv ? Color.Firebrick : SystemColors.ControlText;
        }

        void RefreshSlotText()
        {
            loading = true;                       // setting Items[i] can re-fire SelectedIndexChanged
            slotsList.Items[current] = SlotText(team[current]);
            slotsList.SelectedIndex = current;
            loading = false;
        }

        // Showdown import/export text format
        void RefreshExport()
        {
            var sb = new StringBuilder();
            foreach (var s in team.Where(t => !string.IsNullOrWhiteSpace(t.Species)))
            {
                sb.Append(string.IsNullOrWhiteSpace(s.Nickname) ? s.Species : $"{s.Nickname} ({s.Species})");
                if (!string.IsNullOrWhiteSpace(s.Item)) sb.Append($" @ {s.Item}");
                sb.AppendLine();
                if (!string.IsNullOrWhiteSpace(s.Ability)) sb.AppendLine($"Ability: {s.Ability}");
                if (s.Level != 100) sb.AppendLine($"Level: {s.Level}");

                var evs = Enumerable.Range(0, 6).Where(i => s.Evs[i] > 0).Select(i => $"{s.Evs[i]} {StatNames[i]}").ToList();
                if (evs.Count > 0) sb.AppendLine("EVs: " + string.Join(" / ", evs));

                foreach (var m in s.Moves.Where(m => !string.IsNullOrWhiteSpace(m)))
                    sb.AppendLine($"- {m}");
                sb.AppendLine();
            }
            exportBox.Text = sb.ToString();
        }
    }

    // One team slot's data
    public class SetData
    {
        public string Species = "";
        public string Nickname = "";
        public int Level = 100;
        public string Ability = "";
        public string Item = "";
        public string[] Moves = { "", "", "", "" };
        public int[] Evs = new int[6];   // HP, Atk, Def, SpA, SpD, Spe
    }
}
