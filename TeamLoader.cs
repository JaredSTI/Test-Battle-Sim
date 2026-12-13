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
        const int DefaultIv = 31;   // used only if a set has no IV data; the Team Builder has no nature field

        class Species
        {
            public int Id;                                // matches Sprites\ani\{Id}.gif
            public string Name = "", Type1 = "", Type2 = "";
            public int HP, Atk, Def, SpA, SpD, Speed;
        }

        // Loads and checks the saved team, then builds it; moves come straight from the Moves table in pokemon.db.
        // Returns false (team = null) if the team is missing or illegal; the windows already show a message
        // for that via TeamValidator.CheckSavedTeam, so call that first if you want the user to see why.
        public static bool TryLoad(out Team? team)
        {
            Dictionary<string, MoveRow> rows;
            try { rows = LoadMoveRows(); }
            catch (Exception) { team = null; return false; }

            // every call builds a NEW Move, so two Pokemon with the same move don't share PP
            return TryLoad(name => rows[name].ToMove(), out team);
        }

        // Same, but you supply the Move builder (makeMove: move NAME -> Move) if you don't want the database version.
        public static bool TryLoad(Func<string, Move> makeMove, out Team? team)
        {
            team = null;
            var sets = ReadSavedSets();
            if (sets == null) return false;
            return TryBuild(sets, makeMove, out team);
        }

        // The raw saved sets (team.json), or null if there is no readable saved team. The client sends these to the host.
        public static List<SetData>? ReadSavedSets()
        {
            try
            {
                return File.Exists(TeamBuilder.TeamPath)
                    ? JsonSerializer.Deserialize<List<SetData>>(File.ReadAllText(TeamBuilder.TeamPath), TeamBuilder.JsonOpts)
                    : null;
            }
            catch (Exception) { return null; }
        }

        // Builds a team from sets that came from somewhere else (e.g. the opponent over the network).
        // The sets are validated again here, so a hacked client can't sneak in an illegal team. Never throws.
        public static bool TryBuild(List<SetData>? sets, out Team? team)
        {
            team = null;
            try
            {
                var rows = LoadMoveRows();
                BattleEngine.MovePool = rows.Values.Select(r => r.ToMove()).ToList();
                return TryBuild(sets, name => rows[name].ToMove(), out team);
            }
            catch (Exception) { team = null; return false; }
        }

        public static bool TryBuild(List<SetData>? sets, Func<string, Move> makeMove, out Team? team)
        {
            team = null;
            if (sets == null) return false;

            ReferenceData data;
            try { data = ReferenceData.Load(); }
            catch (Exception) { return false; }

            if (TeamValidator.Validate(sets, data).Count > 0) return false;

            var species = LoadSpecies();
            var built = new Team();                       // party = Pkmon[6]; unused slots stay null
            int slot = 0;

            foreach (var s in sets)
            {
                if (s == null || string.IsNullOrWhiteSpace(s.Species) || slot >= built.party.Length) continue;
                if (!species.TryGetValue(s.Species.Trim(), out var b)) return false;

                int[] ev = s.Evs;
                int[] iv = s.Ivs is { Length: 6 } ? s.Ivs : Enumerable.Repeat(DefaultIv, 6).ToArray();
                int hp = HpStat(b.HP, iv[0], ev[0], s.Level);
                int atk = OtherStat(b.Atk, iv[1], ev[1], s.Level);
                int def = OtherStat(b.Def, iv[2], ev[2], s.Level);
                int spa = OtherStat(b.SpA, iv[3], ev[3], s.Level);
                int spd = OtherStat(b.SpD, iv[4], ev[4], s.Level);
                int spe = OtherStat(b.Speed, iv[5], ev[5], s.Level);

                var moves = s.Moves.Where(m => !string.IsNullOrWhiteSpace(m))
                                   .Select(m => makeMove(m.Trim())).ToList();

                foreach (var mv in moves.Where(x => string.Equals(x.Name, "Hidden Power", StringComparison.OrdinalIgnoreCase)))
                    (mv.Type, mv.Power) = IvEditor.HiddenPower(iv);

                string name = string.IsNullOrWhiteSpace(s.Nickname) ? s.Species.Trim() : s.Nickname.Trim();

                built.party[slot++] = new Pkmon(name, hp, atk, def, spe, moves)
                {
                    id = b.Id,
                    Level = s.Level,
                    Type1 = b.Type1,
                    Type2 = b.Type2,          // "" when single-typed
                    Ability = s.Ability,
                    Item = s.Item?.Trim() ?? "",
                    SpA = spa,
                    SpD = spd,
                };
            }

            team = built;
            return slot > 0;
        }

        // Gen 3 formulas, neutral nature (the builder has no nature field).
        static int HpStat(int baseStat, int iv, int ev, int level) =>
            ((2 * baseStat + iv + ev / 4) * level) / 100 + level + 10;

        static int OtherStat(int baseStat, int iv, int ev, int level) =>
            ((2 * baseStat + iv + ev / 4) * level) / 100 + 5;

        // One row of the Moves table; ToMove() turns it into the game's Move class.
        class MoveRow
        {
            public string Name = "", Type = "", Category = "";
            public int Power, Accuracy, PP, Priority, StatusEffectChance;
            public bool HasStatusEffect, Burn, Poison, Paralyze, Confuse, Freeze, Sleep, OtherEffect;
            // stage changes in stages (+2, -1 ...): the user's own, then the target's (Opp*)
            public int AtkStage, DefStage, SpAStage, SpDStage, SpeedStage, EvasionStage, AccuracyStage;
            public int OppAtkStage, OppDefStage, OppSpAStage, OppSpDStage, OppSpeedStage, OppEvasionStage, OppAccuracyStage;

            public Move ToMove() => new Move(Name, Power, Accuracy, Type, PP, Category, Priority,
                HasStatusEffect, StatusEffectChance, Burn, Poison, Paralyze, Confuse, Freeze, Sleep,
                AtkStage, DefStage, SpAStage, SpDStage, SpeedStage, EvasionStage, OtherEffect)
            {
                AccuracyStage = AccuracyStage,
                OppAtkStage = OppAtkStage,
                OppDefStage = OppDefStage,
                OppSpAStage = OppSpAStage,
                OppSpDStage = OppSpDStage,
                OppSpeedStage = OppSpeedStage,
                OppEvasionStage = OppEvasionStage,
                OppAccuracyStage = OppAccuracyStage,
            };
        }

        static Dictionary<string, MoveRow> LoadMoveRows()
        {
            string next2Exe = Path.Combine(AppContext.BaseDirectory, "pokemon.db");
            string path = File.Exists(next2Exe) ? next2Exe : "pokemon.db";
            var cs = new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly }.ToString();

            var map = new Dictionary<string, MoveRow>(StringComparer.OrdinalIgnoreCase);
            using var connection = new SqliteConnection(cs);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Moves";   // columns are read by name below
            using var r = cmd.ExecuteReader();

            int Col(string n) => r.GetOrdinal(n);
            int Int(string n) { int i = Col(n); return r.IsDBNull(i) ? 0 : r.GetInt32(i); }   // NULL -> 0
            bool Flag(string n) => Int(n) != 0;

            while (r.Read())
            {
                var m = new MoveRow
                {
                    Name = r.GetString(Col("Name")),
                    Type = r.GetString(Col("Type")),
                    Category = r.GetString(Col("Category")),
                    Power = Int("Power"),
                    Accuracy = Int("Accuracy"),
                    PP = Int("PP"),
                    Priority = Int("Priority"),
                    HasStatusEffect = Flag("hasStatusEffect"),
                    StatusEffectChance = Int("StatusEffectChance"),
                    Burn = Flag("isBurn"),
                    Poison = Flag("isPoison"),
                    Paralyze = Flag("isParalyze"),
                    Confuse = Flag("isConfuse"),
                    Freeze = Flag("isFreeze"),
                    Sleep = Flag("isSleep"),
                    OtherEffect = Flag("hasOtherSpecialEffect"),
                    AtkStage = Int("AtkStage"),
                    DefStage = Int("DefStage"),
                    SpAStage = Int("SpAStage"),
                    SpDStage = Int("SpDStage"),
                    SpeedStage = Int("SpeedStage"),
                    EvasionStage = Int("EvasionStage"),
                    AccuracyStage = Int("AccuracyStage"),
                    OppAtkStage = Int("OppAtkStage"),
                    OppDefStage = Int("OppDefStage"),
                    OppSpAStage = Int("OppSpAStage"),
                    OppSpDStage = Int("OppSpDStage"),
                    OppSpeedStage = Int("OppSpeedStage"),
                    OppEvasionStage = Int("OppEvasionStage"),
                    OppAccuracyStage = Int("OppAccuracyStage"),
                };
                map[m.Name] = m;
            }
            return map;
        }

        static Dictionary<string, Species> LoadSpecies()
        {
            string next2Exe = Path.Combine(AppContext.BaseDirectory, "pokemon.db");
            string path = File.Exists(next2Exe) ? next2Exe : "pokemon.db";
            var cs = new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly }.ToString();

            var map = new Dictionary<string, Species>(StringComparer.OrdinalIgnoreCase);
            using var connection = new SqliteConnection(cs);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Id, Name, Type1, Type2, HP, Atk, Def, SpA, SpD, Speed FROM Pokemon";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                map[r.GetString(1)] = new Species
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Type1 = r.GetString(2),
                    Type2 = r.IsDBNull(3) ? "" : r.GetString(3),
                    HP = r.GetInt32(4),
                    Atk = r.GetInt32(5),
                    Def = r.GetInt32(6),
                    SpA = r.GetInt32(7),
                    SpD = r.GetInt32(8),
                    Speed = r.GetInt32(9),
                };
            }
            return map;
        }
    }
}
