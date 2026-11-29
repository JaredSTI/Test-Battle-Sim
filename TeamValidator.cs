using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace Test
{
    // Everything the legality check needs to know, read from pokemon.db.
    public class ReferenceData
    {
        public Dictionary<string, List<string>> AbilitiesBySpecies { get; }
        public Dictionary<string, List<string>> MovesBySpecies { get; }
        public List<string> AllMoves { get; }

        public ReferenceData(Dictionary<string, List<string>> abilitiesBySpecies,
                             Dictionary<string, List<string>> movesBySpecies,
                             List<string> allMoves)
        {
            AbilitiesBySpecies = abilitiesBySpecies;
            MovesBySpecies = movesBySpecies;
            AllMoves = allMoves;
        }

        // Same rule the Team Builder uses: a species with no learnset entry may use every move.
        public IEnumerable<string> LegalMoves(string species) =>
            MovesBySpecies.TryGetValue(species, out var list) && list.Count > 0 ? list : AllMoves;

        public static ReferenceData Load()
        {
            string next2Exe = Path.Combine(AppContext.BaseDirectory, "pokemon.db");
            string path = File.Exists(next2Exe) ? next2Exe : "pokemon.db";
            if (!File.Exists(path))
                throw new FileNotFoundException("pokemon.db was not found next to the application.", path);

            var cs = new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly }.ToString();
            using var connection = new SqliteConnection(cs);
            connection.Open();

            var abilities = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var learnsets = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            var moves = new List<string>();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Pokemon";
                using var r = cmd.ExecuteReader();
                var columns = Enumerable.Range(0, r.FieldCount)
                    .ToDictionary(r.GetName, i => i, StringComparer.OrdinalIgnoreCase);
                while (r.Read())
                {
                    var list = new List<string>();
                    foreach (var col in new[] { "Ability", "Ability2", "Ability3" })
                    {
                        if (!columns.TryGetValue(col, out int idx) || r.IsDBNull(idx)) continue;
                        string a = r.GetString(idx).Trim();
                        if (a.Length > 0 && !list.Contains(a)) list.Add(a);
                    }
                    abilities[r.GetString(columns["Name"])] = list;
                }
            }

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT Name FROM Moves";
                using var r = cmd.ExecuteReader();
                while (r.Read()) moves.Add(r.GetString(0));
            }

            try
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"SELECT p.Name, m.Name FROM Learnset l
                                    JOIN Pokemon p ON p.Id = l.PokemonId
                                    JOIN Moves   m ON m.Id = l.MoveId";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    string sp = r.GetString(0);
                    if (!learnsets.TryGetValue(sp, out var list)) learnsets[sp] = list = new List<string>();
                    list.Add(r.GetString(1));
                }
            }
            catch (SqliteException) { /* no Learnset table yet -> no move restriction */ }

            return new ReferenceData(abilities, learnsets, moves);
        }
    }

    public static class TeamValidator
    {
        public const int MaxTotalEv = 510;
        public const int MaxSingleEv = 255;
        public const int MaxIv = 31;
        const int MaxProblemsShown = 12;

        // Returns a list of human-readable problems; an empty list means the team is legal.
        public static List<string> Validate(IList<SetData> team, ReferenceData data)
        {
            var problems = new List<string>();
            int filled = 0;

            for (int i = 0; i < team.Count; i++)
            {
                var s = team[i];
                if (s == null || string.IsNullOrWhiteSpace(s.Species)) continue;
                filled++;

                string species = s.Species.Trim();
                string label = $"Slot {i + 1} ({species})";

                if (!data.AbilitiesBySpecies.TryGetValue(species, out var abilities))
                {
                    problems.Add($"{label}: not a known Pokémon.");
                    continue;
                }

                // ability
                string ability = (s.Ability ?? "").Trim();
                if (abilities.Count > 0 && !abilities.Contains(ability, StringComparer.OrdinalIgnoreCase))
                    problems.Add(ability.Length == 0
                        ? $"{label}: no ability chosen."
                        : $"{label}: '{ability}' isn't one of its abilities ({string.Join(", ", abilities)}).");

                // item
                string item = (s.Item ?? "").Trim();
                if (item.Length > 0 && !TeamBuilder.Items.Contains(item, StringComparer.OrdinalIgnoreCase))
                    problems.Add($"{label}: unknown item '{item}'.");

                // level
                if (s.Level < 1 || s.Level > 100)
                    problems.Add($"{label}: level {s.Level} is out of range (1-100).");

                // moves
                var chosen = (s.Moves ?? Array.Empty<string>())
                    .Select(m => (m ?? "").Trim()).Where(m => m.Length > 0).ToList();
                if (chosen.Count == 0)
                    problems.Add($"{label}: has no moves.");
                if (chosen.Count > 4)
                    problems.Add($"{label}: has more than 4 moves.");
                foreach (var dup in chosen.GroupBy(m => m, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
                    problems.Add($"{label}: knows {dup.Key} more than once.");

                var legal = new HashSet<string>(data.LegalMoves(species), StringComparer.OrdinalIgnoreCase);
                foreach (var m in chosen.Distinct(StringComparer.OrdinalIgnoreCase))
                    if (!legal.Contains(m))
                        problems.Add($"{label}: can't learn {m} in Gen 3.");

                // EVs
                var evs = s.Evs ?? new int[6];
                if (evs.Any(e => e < 0 || e > MaxSingleEv))
                    problems.Add($"{label}: each EV must be between 0 and {MaxSingleEv}.");
                int total = evs.Sum();
                if (total > MaxTotalEv)
                    problems.Add($"{label}: EVs total {total}, max is {MaxTotalEv}.");

                // IVs (a missing array means "all 31", e.g. teams saved before IVs existed)
                var ivs = s.Ivs ?? new[] { 31, 31, 31, 31, 31, 31 };
                if (ivs.Length != 6)
                    problems.Add($"{label}: needs exactly 6 IVs.");
                else if (ivs.Any(v => v < 0 || v > MaxIv))
                    problems.Add($"{label}: each IV must be between 0 and {MaxIv}.");
            }

            if (filled == 0) problems.Add("The team is empty.");
            return problems;
        }

        public static string Format(IList<string> problems)
        {
            var shown = problems.Take(MaxProblemsShown).Select(p => "• " + p);
            string text = string.Join("\n", shown);
            if (problems.Count > MaxProblemsShown) text += $"\n…and {problems.Count - MaxProblemsShown} more.";
            return text;
        }

        // Loads the team saved by the Team Builder and checks it.
        // Shows a message and returns false when the team is missing or illegal, so callers can bail out.
        //   action: what the user was trying to do, e.g. "host a lobby" / "join a lobby".
        public static bool CheckSavedTeam(IWin32Window? owner, string action)
        {
            ReferenceData data;
            try { data = ReferenceData.Load(); }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Couldn't read pokemon.db to check your team:\n{ex.Message}",
                    "Team check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            List<SetData>? team = null;
            try
            {
                if (File.Exists(TeamBuilder.TeamPath))
                    team = JsonSerializer.Deserialize<List<SetData>>(File.ReadAllText(TeamBuilder.TeamPath), TeamBuilder.JsonOpts);
            }
            catch (Exception) { /* unreadable file -> treated as no team */ }

            if (team == null || team.All(s => s == null || string.IsNullOrWhiteSpace(s.Species)))
            {
                MessageBox.Show(owner,
                    $"You don't have a saved team, so you can't {action}.\nBuild one in the Team Builder first.",
                    "Team check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var problems = Validate(team, data);
            if (problems.Count == 0) return true;

            MessageBox.Show(owner,
                $"Your team isn't legal, so you can't {action}:\n\n{Format(problems)}\n\nFix it in the Team Builder.",
                "Illegal team", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
