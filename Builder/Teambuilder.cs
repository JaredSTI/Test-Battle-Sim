using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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
        // species name -> moves it can learn in gens 1-3 (from the Learnset table).
        // A species with no entry here (or an empty/missing Learnset table) is not restricted.
        readonly Dictionary<string, List<string>> movesBySpecies = new(StringComparer.OrdinalIgnoreCase);

        // pokemon.db has no Items table, so this stays a code list. Add more as you like.
        internal static readonly string[] Items =
        {
            "", "Leftovers", "Choice Band", "Lum Berry", "Chesto Berry",
            "Salac Berry", "Liechi Berry", "Petaya Berry",
        };

        static readonly string[] StatNames = { "HP", "Atk", "Def", "SpA", "SpD", "Spe" };
        const int MaxTotalEv = 510;
        const int MaxIv = 31;

        readonly List<SetData> team = Enumerable.Range(0, 6).Select(_ => new SetData()).ToList();
        int current = 0;

        // ---- saved team (survives pokemon.db rebuilds because it lives in %AppData%) ----
        internal static readonly string TeamPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Test", "team.json");

        // SetData uses public fields, so IncludeFields is required or nothing gets written.
        internal static readonly JsonSerializerOptions JsonOpts = new() { IncludeFields = true, WriteIndented = true };
        bool loading = true;   // true while InitializeComponent / setup runs, so event handlers stay quiet

        ComboBox[] moveBoxes = null!;
        NumericUpDown[] evBoxes = null!;
        NumericUpDown[] ivBoxes = null!;   // created in code, next to the EV boxes
        ComboBox natureBox = null!;        // created in code (CreateNatureBox)

        public TeamBuilder()
        {
            InitializeComponent();

            moveBoxes = new[] { move1Box, move2Box, move3Box, move4Box };
            evBoxes = new[] { evHp, evAtk, evDef, evSpa, evSpd, evSpe };
            CreateIvBoxes();
            CreateNatureBox();

            foreach (var s in team) slotsList.Items.Add(SlotText(s));
            itemBox.Items.AddRange(Items);

            // typed moves must be ones the Pokémon can actually learn
            foreach (var m in moveBoxes) m.Leave += MoveBox_Leave;
            speciesBox.Leave += (_, _) => CommitSpecies();

            // Database access happens in Load, which the Visual Studio designer never raises,
            // so the form still opens in the designer even when pokemon.db is missing.
            Load += TeamBuilder_Load;

            // save the team whenever the form closes
            FormClosing += (_, _) => { SaveCurrent(); SaveTeamToFile(TeamPath); };
        }

        // IV boxes are added in code, one beside each EV box (same size/font), so no designer change is needed.
        // Move them in the designer later if you like: just replace this with real controls named the same.
        void CreateIvBoxes()
        {
            ivBoxes = new NumericUpDown[6];
            for (int i = 0; i < 6; i++)
            {
                var ev = evBoxes[i];
                var iv = new NumericUpDown
                {
                    Minimum = 0,
                    Maximum = MaxIv,
                    Value = MaxIv,
                    Size = ev.Size,
                    Font = ev.Font,
                    Location = new Point(ev.Right + 8, ev.Top),
                    TabIndex = ev.TabIndex + 50
                };
                iv.ValueChanged += Field_Changed;
                //ev.Parent!.Controls.Add(iv);
                ivBoxes[i] = iv;
            }
            var header = new Label { Text = "IVs", AutoSize = true, Location = new Point(evBoxes[0].Right + 8, evBoxes[0].Top - 18) };
            evBoxes[0].Parent!.Controls.Add(header);

            var customise = new Button
            {
                Text = "IVs Herre",
                AutoSize = true,
                Location = new Point(ivBoxes[0].Left + 200, ivBoxes[5].Bottom - 100)
            };
            customise.Click += ivEditBtn_Click;
            evBoxes[0].Parent!.Controls.Add(customise);
        }

        // Nature dropdown, added in code just above the IV button. Change Location if it overlaps something.
        void CreateNatureBox()
        {
            var parent = evBoxes[0].Parent!;
            var spot = new Point(evBoxes[0].Right + 208, ivBoxes[5].Bottom - 145);

            natureBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = evBoxes[0].Font,
                Width = 170,
                Location = spot
            };
            natureBox.Items.AddRange(Natures.Names.Select(Natures.Describe).ToArray());
            natureBox.SelectedIndex = 0;
            natureBox.SelectedIndexChanged += Field_Changed;

            var label = new Label { Text = "Nature", AutoSize = true, Location = new Point(spot.X, spot.Y - 18) };

            parent.Controls.Add(natureBox);
            parent.Controls.Add(label);
            natureBox.BringToFront();
            label.BringToFront();
        }

        // Opens the IV customiser (sliders, presets, Hidden Power helper) for the selected slot.
        private void ivEditBtn_Click(object? sender, EventArgs e)
        {
            using var dlg = new IvEditor(ivBoxes.Select(b => (int)b.Value).ToArray(), speciesBox.Text.Trim());
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            loading = true;   // set all six quietly, then save once
            for (int i = 0; i < 6; i++) ivBoxes[i].Value = dlg.Ivs[i];
            loading = false;
            SaveCurrent();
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
            RebuildMoveLists("", clearIllegal: false);   // all moves until a species is chosen

            bool restored = LoadTeamFromFile(TeamPath);  // restore last session's team (loading is still true)

            loading = false;
            slotsList.SelectedIndex = 0;   // fires slotsList_SelectedIndexChanged -> LoadCurrent

            if (restored) WarnIfIllegal();
        }

        // Checks the whole team against the database and tells the user what's wrong.
        // Nothing is changed or deleted - the team stays as it is so it can be fixed here.
        void WarnIfIllegal()
        {
            if (species.Count == 0) return;                                   // database couldn't be read
            if (team.All(t => string.IsNullOrWhiteSpace(t.Species))) return;  // nothing to check yet

            var problems = TeamValidator.Validate(team, new ReferenceData(abilitiesBySpecies, movesBySpecies, moves));
            if (problems.Count == 0) return;

            MessageBox.Show(this,
                "Your saved team has problems:\n\n" + TeamValidator.Format(problems) +
                "\n\nYou won't be able to host or join until they're fixed.",
                "Illegal team", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            // ---- Learnsets (older databases have no Learnset table -> no restriction) ----
            try
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    SELECT p.Name, m.Name
                    FROM Learnset l
                    JOIN Pokemon p ON p.Id = l.PokemonId
                    JOIN Moves   m ON m.Id = l.MoveId
                    ORDER BY m.Name";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    string sp = r.GetString(0);
                    if (!movesBySpecies.TryGetValue(sp, out var list))
                        movesBySpecies[sp] = list = new List<string>();
                    list.Add(r.GetString(1));
                }
            }
            catch (SqliteException)
            {
                // no Learnset table yet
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
            CommitSpecies();   // picked from the dropdown
        }

        // Typed moves: accept only moves in the (already filtered) list, fixing the casing;
        // anything else - unknown or not learnable by this Pokémon - is cleared.
        private void MoveBox_Leave(object? sender, EventArgs e)
        {
            var box = (ComboBox)sender!;
            string text = box.Text.Trim();
            if (text.Length == 0 || box.Items.Count <= 1) return;   // nothing typed / data not loaded

            string? match = box.Items.Cast<string>()
                .FirstOrDefault(i => i.Equals(text, StringComparison.OrdinalIgnoreCase));
            box.Text = match ?? "";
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

        // ---------- saving / loading the team ----------

        void SaveTeamToFile(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, JsonSerializer.Serialize(team, JsonOpts));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Couldn't save the team:\n{ex.Message}", "Team Builder",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Returns false if there was no file or it couldn't be read; the current team is left alone then.
        bool LoadTeamFromFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return false;
                var saved = JsonSerializer.Deserialize<List<SetData>>(File.ReadAllText(path), JsonOpts);
                if (saved == null) return false;

                for (int i = 0; i < team.Count; i++)
                {
                    var s = i < saved.Count && saved[i] != null ? saved[i] : new SetData();

                    // sanitise in case the file was edited or is from an older version
                    s.Species ??= ""; s.Nickname ??= ""; s.Ability ??= ""; s.Item ??= "";
                    var mv = new string[4];
                    for (int k = 0; k < 4; k++) mv[k] = s.Moves != null && k < s.Moves.Length ? s.Moves[k] ?? "" : "";
                    s.Moves = mv;
                    var ev = new int[6];
                    for (int k = 0; k < 6; k++)
                        ev[k] = s.Evs != null && k < s.Evs.Length ? Math.Clamp(s.Evs[k], 0, 255) : 0;
                    s.Evs = ev;
                    var iv = new int[6];
                    for (int k = 0; k < 6; k++)   // files saved before IVs existed (or missing values) -> 31
                        iv[k] = s.Ivs != null && k < s.Ivs.Length ? Math.Clamp(s.Ivs[k], 0, MaxIv) : MaxIv;
                    s.Ivs = iv;
                    s.Nature = Natures.Normalize(s.Nature);   // older files have none -> Hardy
                    s.Level = Math.Clamp(s.Level, (int)levelBox.Minimum, (int)levelBox.Maximum);

                    team[i] = s;
                    slotsList.Items[i] = SlotText(s);
                }
                return true;
            }
            catch (Exception)   // corrupt JSON etc. -> keep the current team
            {
                return false;
            }
        }

        // Optional: add two buttons in the designer (saveBtn / loadBtn) and wire their Click events to these.
        private void saveBtn_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "Team (*.json)|*.json", FileName = "myteam.json" };
            if (dlg.ShowDialog(this) == DialogResult.OK) { SaveCurrent(); SaveTeamToFile(dlg.FileName); }
        }

        private void loadBtn_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Team (*.json)|*.json" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            loading = true;
            bool ok = LoadTeamFromFile(dlg.FileName);
            loading = false;
            if (!ok) { MessageBox.Show("Couldn't read that team file.", "Team Builder"); return; }
            LoadCurrent();
            RefreshSlotText();
            WarnIfIllegal();
        }

        // ---------- logic ----------

        static string SlotText(SetData s) =>
            string.IsNullOrWhiteSpace(s.Species) ? "(empty)" : s.Species;

        // Moves the given species can learn; every move when the species or its learnset is unknown.
        List<string> LegalMoves(string speciesName) =>
            movesBySpecies.TryGetValue(speciesName, out var list) && list.Count > 0 ? list : moves;

        // Called once a species has been chosen (picked from the list, or typed and left):
        // restricts the four move dropdowns to its learnset and clears moves it can't have.
        void CommitSpecies()
        {
            if (loading) return;
            string name = (speciesBox.SelectedItem?.ToString() ?? speciesBox.Text).Trim();
            if (!abilitiesBySpecies.ContainsKey(name)) return;   // not a known species (yet)

            RebuildMoveLists(name, clearIllegal: true);
            SaveCurrent();
        }

        void RebuildMoveLists(string speciesName, bool clearIllegal)
        {
            var legal = LegalMoves(speciesName);

            bool prev = loading;
            loading = true;   // don't save half-states while items are replaced
            foreach (var box in moveBoxes)
            {
                string keep = box.Text.Trim();
                box.Items.Clear();
                box.Items.Add("");
                box.Items.AddRange(legal.ToArray());
                bool ok = keep.Length == 0 || legal.Contains(keep, StringComparer.OrdinalIgnoreCase);
                box.Text = ok || !clearIllegal ? keep : "";
            }
            loading = prev;
        }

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
            RebuildMoveLists(s.Species, clearIllegal: false);   // texts are set just below
            if (!abilitiesBySpecies.ContainsKey(s.Species))
            {
                abilityBox.Items.Clear();
                abilityBox.Text = s.Ability;
            }
            itemBox.Text = s.Item;
            natureBox.SelectedIndex = Natures.IndexOf(s.Nature);
            for (int i = 0; i < 4; i++) moveBoxes[i].Text = s.Moves[i];
            for (int i = 0; i < 6; i++) evBoxes[i].Value = s.Evs[i];
            for (int i = 0; i < 6; i++) ivBoxes[i].Value = Math.Clamp(s.Ivs[i], 0, MaxIv);
            loading = false;
            UpdateEvTotal();
            RefreshExport();
        }

        // controls -> team
        void SaveCurrent()
        {
            if (loading || evBoxes == null || ivBoxes == null) return;
            var s = team[current];
            s.Species = speciesBox.Text.Trim();
            s.Nickname = nickBox.Text.Trim();
            s.Level = (int)levelBox.Value;
            s.Ability = abilityBox.Text.Trim();
            s.Item = itemBox.Text.Trim();
            s.Nature = Natures.Names[Math.Max(0, natureBox.SelectedIndex)];
            for (int i = 0; i < 4; i++) s.Moves[i] = moveBoxes[i].Text.Trim();
            for (int i = 0; i < 6; i++) s.Evs[i] = (int)evBoxes[i].Value;
            for (int i = 0; i < 6; i++) s.Ivs[i] = (int)ivBoxes[i].Value;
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
                sb.AppendLine($"{s.Nature} Nature");

                var ivs = Enumerable.Range(0, 6).Where(i => s.Ivs[i] != MaxIv).Select(i => $"{s.Ivs[i]} {StatNames[i]}").ToList();
                if (ivs.Count > 0) sb.AppendLine("IVs: " + string.Join(" / ", ivs));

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
        public int[] Ivs = { 31, 31, 31, 31, 31, 31 };   // same order, 0-31
        public string Nature = "Hardy";
    }

    // The 25 natures. Stat indexes match Evs/Ivs: 0 HP, 1 Atk, 2 Def, 3 SpA, 4 SpD, 5 Spe.
    public static class Natures
    {
        // 5x5 grid: the row is the raised stat, the column is the lowered stat
        public static readonly string[] Names =
        {
            "Hardy",  "Lonely", "Brave",   "Adamant", "Naughty",
            "Bold",   "Docile", "Relaxed", "Impish",  "Lax",
            "Timid",  "Hasty",  "Serious", "Jolly",   "Naive",
            "Modest", "Mild",   "Quiet",   "Bashful", "Rash",
            "Calm",   "Gentle", "Sassy",   "Careful", "Quirky"
        };

        static readonly int[] GridStats = { 1, 2, 5, 3, 4 };   // Atk, Def, Spe, SpA, SpD
        static readonly string[] StatLabels = { "HP", "Atk", "Def", "SpA", "SpD", "Spe" };

        // unknown or missing names count as Hardy (neutral)
        public static int IndexOf(string? name) =>
            Math.Max(0, Array.FindIndex(Names, n => n.Equals(name?.Trim(), StringComparison.OrdinalIgnoreCase)));

        public static string Normalize(string? name) => Names[IndexOf(name)];

        // 1.1 for the raised stat, 0.9 for the lowered one, otherwise 1
        public static double Multiplier(string? nature, int stat)
        {
            int i = IndexOf(nature);
            int up = GridStats[i / 5], down = GridStats[i % 5];
            if (up == down) return 1.0;
            return stat == up ? 1.1 : stat == down ? 0.9 : 1.0;
        }

        public static string Describe(string name)
        {
            int i = IndexOf(name);
            int up = GridStats[i / 5], down = GridStats[i % 5];
            return up == down ? $"{name} (neutral)" : $"{name} (+{StatLabels[up]}, -{StatLabels[down]})";
        }
    }
}
