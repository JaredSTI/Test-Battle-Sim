using Test.Pkms;

namespace Test
{
    // Special damage moves, Gen III rules.
    public partial class BattleEngine
    {
        // ------------------------------------------------------------------
        //  Step 1 (before the Protect / ability / accuracy checks): give the move its power for this use.
        //  The database has these as NULL (0). ExecuteMovePipeline puts the old value back afterwards.
        //  Fixed-damage moves get 1, which only marks them as attacks so the normal checks apply to them.
        // ------------------------------------------------------------------
        static void PreparePower(PlyerClient a, PlyerClient d, Move move)
        {
            var user = a.currentMon;
            switch (Key(move))
            {
                case "seismictoss" or "nightshade" or "sonicboom" or "dragonrage" or "psywave"
                    or "superfang" or "endeavor" or "counter" or "mirrorcoat":
                    move.Power = 1;
                    break;
                case "bide":
                    // 0 = start storing, then one more turn of storing, then release
                    if (user.BideTurns == 0) { user.BideTurns = 2; user.BideDamage = 0; move.Power = 0; }
                    else move.Power = --user.BideTurns == 0 ? 1 : 0;
                    break;
                case "flail" or "reversal":
                    move.Power = FlailPower(user);
                    break;
                case "return":
                    move.Power = Math.Max(1, Math.Clamp(user.Happiness ?? 255, 0, 255) * 10 / 25);
                    break;
                case "frustration":
                    move.Power = Math.Max(1, (255 - Math.Clamp(user.Happiness ?? 0, 0, 255)) * 10 / 25);
                    break;
                case "lowkick":
                    move.Power = LowKickPower(d.currentMon);
                    break;
                case "magnitude":
                    var (level, power) = Rng(a).Next(100) switch
                    {
                        < 5 => (4, 10),
                        < 15 => (5, 30),
                        < 35 => (6, 50),
                        < 65 => (7, 70),
                        < 85 => (8, 90),
                        < 95 => (9, 110),
                        _ => (10, 150)
                    };
                    move.Power = power;
                    Say(a, $"Magnitude {level}!");
                    break;
                case "present":
                    // out of 256: 40 power 102, 80 power 76, 120 power 26, heals the target 52
                    int roll = Rng(a).Next(256);
                    move.Power = roll < 102 ? 40 : roll < 178 ? 80 : roll < 204 ? 120 : 1;
                    presentHeals = roll >= 204;
                    break;
                case "spitup":
                    move.Power = 100 * user.StockpileCount;
                    break;
            }
        }

        static bool presentHeals;   // set by PreparePower, read right after by SpecialMove

        // ------------------------------------------------------------------
        //  Step 2 (after the checks): moves that don't use the damage formula. true = handled.
        // ------------------------------------------------------------------
        static bool SpecialMove(PlyerClient a, PlyerClient d, Move move)
        {
            var user = a.currentMon;
            var target = d.currentMon;

            switch (Key(move))
            {
                case "seismictoss" or "nightshade":
                    FixedDamage(a, d, move, user.Level);
                    return true;
                case "sonicboom":
                    FixedDamage(a, d, move, 20);
                    return true;
                case "dragonrage":
                    FixedDamage(a, d, move, 40);
                    return true;
                case "psywave":   // 50% to 150% of the user's level, in steps of 10%
                    FixedDamage(a, d, move, Math.Max(1, user.Level * (Rng(a).Next(11) * 10 + 50) / 100));
                    return true;
                case "superfang":
                    FixedDamage(a, d, move, Math.Max(1, target.CurrentHP / 2));
                    return true;
                case "endeavor":
                    FixedDamage(a, d, move, target.CurrentHP - user.CurrentHP);
                    return true;
                case "counter":
                    FixedDamage(a, d, move, user.PhysicalTaken * 2);
                    return true;
                case "mirrorcoat":
                    FixedDamage(a, d, move, user.SpecialTaken * 2);
                    return true;

                case "bide":
                    if (user.BideTurns > 0) { Say(a, $"{user.Name} is storing energy!"); return true; }
                    Say(a, $"{user.Name} unleashed energy!");
                    int stored = user.BideDamage;
                    user.BideDamage = 0;
                    FixedDamage(a, d, move, stored * 2);
                    return true;

                case "present" when presentHeals:
                    if (GetTypeEffectiveness(move.Type, target.Type1, target.Type2) == 0)
                        Say(d, $"It doesn't affect {target.Name}...");
                    else if (target.CurrentHP >= target.MaxHP)
                        Say(d, $"{target.Name} couldn't receive the gift!");
                    else
                        Apply(d, Math.Max(1, target.MaxHP / 4), $"{target.Name} regained health!");
                    return true;

                case "stockpile":
                    if (user.StockpileCount >= 3) Say(a, "But it failed!");
                    else Say(a, $"{user.Name} stockpiled {++user.StockpileCount}!");
                    return true;

                case "spitup":
                    if (user.StockpileCount == 0) { Say(a, "But it failed to spit up a thing!"); return true; }
                    return false;   // power is already set: the normal damage pipeline does the rest
            }
            return false;
        }

        // A set amount of damage: no STAB, crits, stat stages or effectiveness multiplier, but immunities still apply.
        static void FixedDamage(PlyerClient a, PlyerClient d, Move move, int damage)
        {
            var target = d.currentMon;
            if (damage <= 0) { Say(a, "But it failed!"); return; }
            if (GetTypeEffectiveness(move.Type, target.Type1, target.Type2) == 0)
            {
                Emit(BattleEventType.Effectiveness, d, text: $"It doesn't affect {target.Name}...");
                return;
            }

            if (target.SubstituteHP > 0)
            {
                target.SubstituteHP = Math.Max(0, target.SubstituteHP - damage);
                Say(d, target.SubstituteHP > 0 ? "The substitute took the hit!" : $"{target.Name}'s substitute faded!");
                return;
            }

            int dealt = Endured(d, Math.Min(damage, target.CurrentHP));
            if (dealt <= 0) return;
            target.CurrentHP -= dealt;
            Emit(BattleEventType.Damage, d, dealt, heavy: dealt * 2 >= target.MaxHP);
            RecordDamage(target, move, dealt);
            OnHitAbilities(a, d, move);   // contact abilities, Color Change
        }

        // Remembers what a Pokemon was hit for, for Counter / Mirror Coat (this turn) and Bide (while storing)
        static void RecordDamage(Pkmon target, Move move, int dealt)
        {
            // Gen III quirk: Hidden Power always counts as physical here
            target.V.LastHitType = move.Type;
            if (IsPhysical(move.Type) || Key(move) == "hiddenpower") target.PhysicalTaken += dealt;
            else target.SpecialTaken += dealt;
            if (target.BideTurns > 0) target.BideDamage += dealt;
        }

        // A Pokemon that is storing energy uses Bide again, whatever was picked (forfeit still works)
        static void ForceBide(PlyerClient c)
        {
            var m = c.currentMon;
            if (m == null || m.BideTurns <= 0 || c.Type == ActionType.Forfeit) return;
            var bide = m.Moves?.FirstOrDefault(x => Key(x) == "bide");
            if (bide == null) { m.BideTurns = 0; return; }
            c.Type = ActionType.Move;
            c.currentMove = bide;
        }

        static int FlailPower(Pkmon m) => (48 * m.CurrentHP / Math.Max(1, m.MaxHP)) switch
        {
            <= 1 => 200,
            <= 4 => 150,
            <= 9 => 100,
            <= 16 => 80,
            <= 32 => 40,
            _ => 20
        };

        static int LowKickPower(Pkmon target)
        {
            double kg = target.id >= 1 && target.id <= WeightKg.Length ? WeightKg[target.id - 1] : 50;
            return kg < 10 ? 20 : kg < 25 ? 40 : kg < 50 ? 60 : kg < 100 ? 80 : kg < 200 ? 100 : 120;
        }

        // Species weight in kg, by National Dex number (1-386), ten per line
        static readonly double[] WeightKg =
        {
            /*  1*/ 6.9, 13, 100, 8.5, 19, 90.5, 9, 22.5, 85.5, 2.9,
            /* 11*/ 9.9, 32, 3.2, 10, 29.5, 1.8, 30, 39.5, 3.5, 18.5,
            /* 21*/ 2, 38, 6.9, 65, 6, 30, 12, 29.5, 7, 20,
            /* 31*/ 60, 9, 19.5, 62, 7.5, 40, 9.9, 19.9, 5.5, 12,
            /* 41*/ 7.5, 55, 5.4, 8.6, 18.6, 5.4, 29.5, 30, 12.5, 0.8,
            /* 51*/ 33.3, 4.2, 32, 19.6, 76.6, 28, 32, 19, 155, 12.4,
            /* 61*/ 20, 54, 19.5, 56.5, 48, 19.5, 70.5, 130, 4, 6.4,
            /* 71*/ 15.5, 45.5, 55, 20, 105, 300, 30, 95, 36, 78.5,
            /* 81*/ 6, 60, 15, 39.2, 85.2, 90, 120, 30, 30, 4,
            /* 91*/ 132.5, 0.1, 0.1, 40.5, 210, 32.4, 75.6, 6.5, 60, 10.4,
            /*101*/ 66.6, 2.5, 120, 6.5, 45, 49.8, 50.2, 65.5, 1, 9.5,
            /*111*/ 115, 120, 34.6, 35, 80, 8, 25, 15, 39, 34.5,
            /*121*/ 80, 54.5, 56, 40.6, 30, 44.5, 55, 88.4, 10, 235,
            /*131*/ 220, 4, 6.5, 29, 24.5, 25, 36.5, 7.5, 35, 11.5,
            /*141*/ 40.5, 59, 460, 55.4, 52.6, 60, 3.3, 16.5, 210, 122,
            /*151*/ 4, 6.4, 15.8, 100.5, 7.9, 19, 79.5, 9.5, 25, 88.8,
            /*161*/ 6, 32.5, 21.2, 40.8, 10.8, 35.6, 8.5, 33.5, 75, 12,
            /*171*/ 22.5, 2, 3, 1, 1.5, 3.2, 2, 15, 7.8, 13.3,
            /*181*/ 61.5, 5.8, 8.5, 28.5, 38, 33.9, 0.5, 1, 3, 11.5,
            /*191*/ 1.8, 8.5, 38, 8.5, 75, 26.5, 27, 2.1, 79.5, 1,
            /*201*/ 5, 28.5, 41.5, 7.2, 125.8, 14, 64.8, 400, 7.8, 48.7,
            /*211*/ 3.9, 118, 20.5, 54, 28, 8.8, 125.8, 35, 55, 6.5,
            /*221*/ 55.8, 5, 12, 28.5, 16, 220, 50.5, 10.8, 35, 152,
            /*231*/ 33.5, 120, 32.5, 71.2, 58, 21, 48, 6, 23.5, 21.4,
            /*241*/ 75.5, 46.8, 178, 198, 187, 72, 152, 202, 216, 199,
            /*251*/ 5, 5, 21.6, 52.2, 2.5, 19.5, 52, 7.6, 28, 81.9,
            /*261*/ 13.6, 37, 17.5, 32.5, 3.6, 10, 28.4, 11.5, 31.6, 2.6,
            /*271*/ 32.5, 55, 4, 28, 59.6, 2.3, 19.8, 9.5, 28, 6.6,
            /*281*/ 20.2, 48.4, 1.7, 3.6, 4.5, 39.2, 24, 46.5, 130.5, 5.5,
            /*291*/ 12, 1.2, 16.3, 40.5, 84, 86.4, 253.8, 2, 97, 11,
            /*301*/ 32.6, 11, 11.5, 60, 120, 360, 11.2, 31.5, 15.2, 40.2,
            /*311*/ 4.2, 4.2, 17.7, 17.7, 2, 10.3, 80, 20.8, 88.8, 130,
            /*321*/ 398, 24, 220, 80.4, 30.6, 71.5, 5, 15, 15.3, 82,
            /*331*/ 51.3, 77.4, 1.2, 20.6, 40.3, 52.5, 168, 154, 1.9, 23.6,
            /*341*/ 11.5, 32.8, 21.5, 108, 23.8, 60.4, 12.5, 68.2, 7.4, 162,
            /*351*/ 0.8, 22, 2.3, 12.5, 15, 30.6, 100, 1, 47, 14,
            /*361*/ 16.8, 256.5, 39.5, 87.6, 150.6, 52.5, 27, 22.6, 23.4, 8.7,
            /*371*/ 42.1, 110.5, 102.6, 95.2, 202.5, 550, 230, 175, 205, 40,
            /*381*/ 60, 352, 950, 206.5, 1.1, 60.8,
        };
    }
}
