using System;
using System.Collections.Generic;
using System.Data.SqlTypes;

namespace BasicShowdownSim
{

    public class Pkmon
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public string Type1 { get; set; }
        public string Type2 { get; set; }
        public string Ability { get; set; }
        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int SpA{ get; set; }
        public int SpD { get; set; }

        public int Speed { get; set; }
        public int AtkStage { get; set; }
        public int DefStage { get; set; }
        public int SpAStage { get; set; }
        public int SpDStage { get; set; }
        public bool IsBurned { get; set; }

        public List<Move> Moves { get; set; }

        public bool IsFainted => CurrentHP <= 0;

        public Pkmon(string name, int hp, int atk, int def, int spd, List<Move> moves)
        {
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