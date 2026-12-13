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
        public string Item { get; set; } = "";
        public Move? LockedMove { get; set; }   // Choice Band
        public string UsedItem { get; set; } = "";   // Recycle
        public bool ItemKnockedOff { get; set; }

        // ---- ability / on-field state (managed by BattleEngine) ----
        public string BaseAbility { get; set; }   // restored on leaving the field (Trace)
        public string BaseType1 { get; set; }     // restored on leaving the field (Color Change, Forecast)
        public string BaseType2 { get; set; }
        public bool Loafing { get; set; }         // Truant: skips this turn
        public bool Flinched { get; set; }
        public bool MovedThisTurn { get; set; }
        public bool JustSwitched { get; set; }    // switched in during this turn
        public bool Attracted { get; set; }       // Cute Charm
        public string AnnouncedWeather { get; set; }   // stops Swift Swim etc. popping up twice

        // ---- special damage moves (BattleEngine.SMoves) ----
        public int? Happiness { get; set; }    // 0-255; null = whatever makes Return / Frustration strongest
        public int PhysicalTaken { get; set; }   // this turn, for Counter
        public int SpecialTaken { get; set; }    // this turn, for Mirror Coat
        public int BideTurns { get; set; }
        public int BideDamage { get; set; }
        public int StockpileCount { get; set; }

        public MonState V { get; set; } = new();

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

    // State that is lost when a Pokemon leaves the field
    public class MonState
    {
        public Move? LastMove, Disabled, Encore;
        public int DisableTurns, EncoreTurns, TauntTurns, ChargeTurns, LockOnTurns, PerishCount, SpriteId;
        public bool Tormented, Imprison, Seeded, Nightmare, Trapped, Ingrain, FocusEnergy, Identified,
                    DestinyBond, Grudge, Enduring, MagicCoat, Snatch, MudSport, WaterSport;
        public string LastHitType = "";
        public Action? Restore;

        // what Baton Pass hands to the next Pokemon
        public MonState Passed() => new()
        {
            Seeded = Seeded,
            Trapped = Trapped,
            Ingrain = Ingrain,
            FocusEnergy = FocusEnergy,
            PerishCount = PerishCount,
            LockOnTurns = LockOnTurns,
        };
    }
}
