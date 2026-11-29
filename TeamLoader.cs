using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Test.Pkms;

namespace Test
{
    // Turns the team saved by the Team Builder (team.json -> SetData) into the game's Team / Pkmon objects.
    // Fields the Team Builder doesn't have (stat stages, burn, current status...) keep their defaults.
    public static class TeamLoader
    {
        const int Iv = 31;   // same default as Team.ivs; the Team Builder has no IV or nature fields

        class Species
        {
            public string Name = "", Type1 = "", Type2 = "";
            public int HP, Atk, Def, SpA, SpD, Speed;
        }

        // Loads and checks the saved team, then builds it.
        //   makeMove: builds your Move object from a move NAME (see the example in the comment below).
        // Returns false (team = null) if the team is missing or illegal; the windows already show a message
        // for that via TeamValidator.CheckSavedTeam, so call that first if you want the user to see why.
        public static bool TryLoad(Func<string, Move> makeMove, out Team? team)
        {
            team = null;

            ReferenceData data;
            List<SetData>? sets = null;
            try
            {
                data = ReferenceData.Load();
                if (File.Exists(TeamBuilder.TeamPath))
                    sets = JsonSerializer.Deserialize<List<SetData>>(File.ReadAllText(TeamBuilder.TeamPath), TeamBuilder.JsonOpts);
            }
            catch (Exception) { return false; }

            if (sets == null || TeamValidator.Validate(sets, data).Count > 0) return false;

            var species = LoadSpecies();
            var built = new Team();                       // party = Pkmon[6]; unused slots stay null
            int slot = 0;

            foreach (var s in sets)
            {
                if (s == null || string.IsNullOrWhiteSpace(s.Species) || slot >= built.party.Length) continue;
                if (!species.TryGetValue(s.Species.Trim(), out var b)) return false;

                int[] ev = s.Evs;
                int hp = HpStat(b.HP, ev[0], s.Level);
                int atk = OtherStat(b.Atk, ev[1], s.Level);
                int def = OtherStat(b.Def, ev[2], s.Level);
                int spa = OtherStat(b.SpA, ev[3], s.Level);
                int spd = OtherStat(b.SpD, ev[4], s.Level);
                int spe = OtherStat(b.Speed, ev[5], s.Level);

                var moves = s.Moves.Where(m => !string.IsNullOrWhiteSpace(m))
                                   .Select(m => makeMove(m.Trim())).ToList();

                built.party[slot++] = new Pkmon(s.Species.Trim(), hp, atk, def, spe, moves)
                {
                    Level = s.Level,
                    Type1 = b.Type1,
                    Type2 = b.Type2,          // "" when single-typed
                    Ability = s.Ability,
                    SpA = spa,
                    SpD = spd,
                };
            }

            team = built;
            return slot > 0;
        }

        // Gen 3 formulas, neutral nature (the builder has no nature field).
        static int HpStat(int baseStat, int ev, int level) =>
            ((2 * baseStat + Iv + ev / 4) * level) / 100 + level + 10;

        static int OtherStat(int baseStat, int ev, int level) =>
            ((2 * baseStat + Iv + ev / 4) * level) / 100 + 5;

        static Dictionary<string, Species> LoadSpecies()
        {
            string next2Exe = Path.Combine(AppContext.BaseDirectory, "pokemon.db");
            string path = File.Exists(next2Exe) ? next2Exe : "pokemon.db";
            var cs = new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly }.ToString();

            var map = new Dictionary<string, Species>(StringComparer.OrdinalIgnoreCase);
            using var connection = new SqliteConnection(cs);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Name, Type1, Type2, HP, Atk, Def, SpA, SpD, Speed FROM Pokemon";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                map[r.GetString(0)] = new Species
                {
                    Name = r.GetString(0),
                    Type1 = r.GetString(1),
                    Type2 = r.IsDBNull(2) ? "" : r.GetString(2),
                    HP = r.GetInt32(3),
                    Atk = r.GetInt32(4),
                    Def = r.GetInt32(5),
                    SpA = r.GetInt32(6),
                    SpD = r.GetInt32(7),
                    Speed = r.GetInt32(8),
                };
            }
            return map;
        }
    }
}
