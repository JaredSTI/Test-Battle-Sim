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

        public Move(string Name, int Power, int Accuracy, string Type, int PP, string Category, int Priority, bool hasStatusEffect, int StatusEffectChance, bool isBurn, bool isPoison, bool isParalyze, bool isConfuse, bool isFreeze,
            bool isSleep, bool AtkStage, bool DefStage, bool SpAStage, bool SpDStage, bool SpeedStage, bool EvasionStage, bool hasOtherSpecialEffect)
        {
            this.Name = Name; this.Power = Power; this.Accuracy = Accuracy; this.Type = Type; this.PP = PP;
            this.Category = Category; this.Priority = Priority;
            this.hasStatusEffect = hasStatusEffect; this.StatusEffectChance = StatusEffectChance;
            this.isBurn = isBurn; this.isPoison = isPoison; this.isParalyze = isParalyze;
            this.isConfuse = isConfuse; this.isFreeze = isFreeze; this.isSleep = isSleep;
            this.AtkStage = AtkStage; this.DefStage = DefStage; this.SpAStage = SpAStage;
            this.SpDStage = SpDStage; this.SpeedStage = SpeedStage; this.EvasionStage = EvasionStage;
            this.hasOtherSpecialEffect = hasOtherSpecialEffect;
        }
    }

}
