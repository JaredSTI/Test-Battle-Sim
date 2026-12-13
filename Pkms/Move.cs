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

        public int PP { get; set; }          // total, from the Moves table
        public int CurrentPP { get; set; }   // what is left this battle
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

        // Stage change this move applies to the USER (e.g. Swords Dance: AtkStage = +2). 0 = unchanged.
        public int AtkStage { get; set; }
        public int DefStage { get; set; }
        public int SpAStage { get; set; }
        public int SpDStage { get; set; }
        public int SpeedStage { get; set; }
        public int EvasionStage { get; set; }
        public int AccuracyStage { get; set; }

        // Stage change this move applies to the TARGET (e.g. Growl: OppAtkStage = -1).
        public int OppAtkStage { get; set; }
        public int OppDefStage { get; set; }
        public int OppSpAStage { get; set; }
        public int OppSpDStage { get; set; }
        public int OppSpeedStage { get; set; }
        public int OppEvasionStage { get; set; }
        public int OppAccuracyStage { get; set; }

        // Same order as the engine's stat table: Atk, Def, SpA, SpD, Speed, Evasion, Accuracy
        public int[] SelfStages => new[] { AtkStage, DefStage, SpAStage, SpDStage, SpeedStage, EvasionStage, AccuracyStage };
        public int[] OppStages => new[] { OppAtkStage, OppDefStage, OppSpAStage, OppSpDStage, OppSpeedStage, OppEvasionStage, OppAccuracyStage };

        public bool hasOtherSpecialEffect { get; set; }

        public Move Copy() => (Move)MemberwiseClone();

        public Move(string Name, int Power, int Accuracy, string Type, int PP, string Category, int Priority, bool hasStatusEffect, int StatusEffectChance, bool isBurn, bool isPoison, bool isParalyze, bool isConfuse, bool isFreeze,
            bool isSleep, int AtkStage, int DefStage, int SpAStage, int SpDStage, int SpeedStage, int EvasionStage, bool hasOtherSpecialEffect)
        {
            this.Name = Name; this.Power = Power; this.Accuracy = Accuracy; this.Type = Type; this.PP = PP; CurrentPP = PP;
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
