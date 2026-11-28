using System;
using System.Collections.Generic;

namespace Test.Pkms
{
    public class Move
    {
        public string Name { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public string Type { get; set; }

        public int PP { get; set; }
        public string Category { get; set; }
        public int Priority { get; set; }
        public bool hasStatusEffect { get; set; }
        public int StatusEffectChance { get; set; }

        public bool isBurn { get; set; }
        public bool isPoison { get; set; }
        public bool isParalyze { get; set; }
        public bool isConfuse { get; set; }
        public bool isFreeze { get; set; }
        public bool isSleep { get; set; }
        
        public bool AtkStage { get; set; }
        public bool DefStage { get; set; }
        public bool SpAStage { get; set; }
        public bool SpDStage { get; set; }
        public bool SpeedStage { get; set; }
        public bool EvasionStage { get; set; }

        public bool hasOtherSpecialEffect { get; set; }

        public Move(string name, int power, int accuracy = 100)
        {
            Name = name;
            Power = power;
            Accuracy = accuracy;
        }
    }

}
