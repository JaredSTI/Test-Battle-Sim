using System;
using System.Collections.Generic;
using System.Data.SqlTypes;

namespace Test.Pkms
{

    public class Pkmon
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public string Type1 { get; set; }
        public string Type2 { get; set; }
        public string Ability { get; set; }
        public string Ability2 { get; set; }
        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int SpA { get; set; }
        public int SpD { get; set; }

        public int Speed { get; set; }
        public int EvasionStage { get; set; }
        public int AccuracyStage { get; set; }
        public int SpeedStage { get; set; }
        public int AtkStage { get; set; }
        public int DefStage { get; set; }
        public int SpAStage { get; set; }
        public int SpDStage { get; set; }
        public bool IsBurned { get; set; }
        public int id { get; set; }
        public string Status { get; set; } = "";   // "", Burn, Poison, Paralyze, Sleep, Freeze
        public bool BadlyPoisoned { get; set; }
        public int ToxicCounter { get; set; }
        public int SleepTurns { get; set; }
        public int ConfuseTurns { get; set; }
        public int SubstituteHP { get; set; }
        public bool Protected { get; set; }
        public int ProtectStreak { get; set; }   // Protect / Detect successes in a row
        public List<Move> Moves { get; set; }

        public bool IsFainted => CurrentHP <= 0;

        public Pkmon(string name, int hp, int atk, int def, int spd, List<Move> moves)
        {
            //run 6 times till team formed
            Name = name;
            MaxHP = hp;
            CurrentHP = hp;
            Atk = atk;
            Def = def;
            Speed = spd;
            Moves = moves;
        }
    }
}