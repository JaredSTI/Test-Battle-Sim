using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Policy;
using System.Text;
using Test.Pkms;

namespace Test
{
    // ASSUMED shapes (adapt names to your project):
    //   PokemonInstance: Level, Type1, Type2 (string, null/"" if none), Atk, Def, SpA, SpD,
    //                    AtkStage, DefStage, SpAStage, SpDStage (-6..+6), IsBurned, Ability, Item
    //   Move: Type (string), Power (int), Name (string)
    public sealed class DamageContext
    {
        public bool IsCritical;
        public bool ReflectUp;        // on the defender's side
        public bool LightScreenUp;    // on the defender's side
        public bool IsDoubleBattle;
        public bool HitsMultipleTargets;   // spread move in doubles
        public string Weather = "";        // "Rain", "Sun", "" (Sandstorm/Hail don't boost damage)
        public bool FlashFireActive;       // attacker boosted by Flash Fire and move is Fire
        public bool ChargeActive;          // attacker used Charge and move is Electric
        public bool IsSelfDestructLike;    // Explosion / Selfdestruct halve target Defense
        public Random Rng = Random.Shared; // pass a seeded RNG for tests
        public int? FixedRoll;             // 85..100 for deterministic tests
    }

    public class BattleEngine
    {
        public List<PlyerClient> Players;
        
        public void playerData(List<PlyerClient> data)
        {
            foreach (var player in data)
            {
                Players.Add(player);
                Players.Sort((p1, p2) => p1.PlayerId.CompareTo(p2.PlayerId));
            }
            Players.Sort((p1, p2) => p1.PlayerId.CompareTo(p2.PlayerId));
        }
        //Field field = new Field();
        public static void BattleStart(Field currentField)
        {
           
        }
        public static void BattleLoop(Field currentField, PlyerClient side1, PlyerClient side2)
        {
            //switchIn();
            //entryHazards();
            //abilityCheck();
            //turnFirst();
            //beforeMove(turnfirst(), turnLast());
            //tryMove(turnfirst(), turnLast()); If pokemon can even do it or other conditions;
            //prepareMove(turnfirst(), turnLast()); for multi-turn moves, charging, etc.
            //tryMove(turnfirst(), turnLast()); accuracy/Protect/immunities
            //CalculateDamage(turnfirst(), turnLast()); damage calculation
            //AfterMove(turnfirst(), turnLast()); status effects, recoil, etc.
            //AfterMoveSecondary(turnfirst(), turnLast()); secondary effects, abilities, etc.
            //beforeMove(turnLast(), turnFirst());
            //tryMove(turnLast(), turnFirst()); If pokemon can even do it or other conditions;
            //prepareMove(turnLast(), turnFirst()); for multi-turn moves, charging, etc.
            //tryMove(turnLast(), turnFirst()); accuracy/Protect/immunities
            //CalculateDamage(turnLast(), turnFirst()); damage calculation
            //AfterMove(turnLast(), turnFirst()); status effects, recoil, etc.
            //AfterMoveSecondary(turnLast(), turnFirst()); secondary effects, abilities, etc.

            /*Random rng = new Random();
            var context = new DamageContext
            {
                IsCritical = rng.Next(16) == 0, // Gen 3-5 standard 1/16 crit rate
                ReflectUp = defender.ReflectTurns > 0,
                LightScreenUp = defender.LightScreenTurns > 0,
                Weather = Field.Weather,
                FlashFireActive = attacker.currentMon.FlashFireActive,
                ChargeActive = attacker.currentMon.ChargeActive,
                Rng = rng
            };*/

            /*
        public static void ExecuteTurn(List<PlyrClient> clients, Field currentField)
        {
            //var clients = new List<PlyerClient> { side1, side2 };
            var switchActions = clients
            .Where(c => c.selectedActionType == selectedActionType.Switch)
            .OrderByDescending(c => c.currentMon.Speed) // Faster switches resolve first
            .ToList();

            // 1. Pre-Turn Phase: Handle all switches first
            var switchActions = clients
                .Where(c => IsSwitchAction(c))
                .OrderByDescending(c => c.currentMon.Speed) // Faster switches resolve first
                .ToList();

            foreach (var client in switchActions)
            {
                switchIn(client);
                EntryHazards(client);
                AbilityCheck(side1, side2); // e.g., Intimidate, Drizzle
            }

            // 2. Turn Order Calculation: Sort remaining active attackers
            // Re-evaluate speed dynamically in case Paralysis, etc. changed it
            var turnOrder = clients
                .Where(c => IsMoveAction(c) && c.currentMove != null && !c.currentMon.IsFainted)
                .OrderByDescending(c => c.currentMove.Priority)
                .ThenByDescending(c => GetEffectiveSpeed(c))
                .ThenBy(_ => Random.Shared.Next()) // Speed tie breaker
                .ToList();

            // 3. Execution Phase: one loop over the attackers
            foreach (var attackerClient in turnOrder)
            {
                var attacker = attackerClient.currentMon;

                // Skip if fainted earlier in this same turn
                if (attacker.IsFainted) continue;

                // Resolve targets (single target, spread moves, redirection like Follow Me)
                var targets = ResolveTargets(attackerClient, clients);

                ExecuteMovePipeline(attacker, targets, attackerClient.currentMove);
            }

            // 4. End-of-Turn Phase (Weather, Leftovers, Burn/Poison damage)
            ResolveEndOfTurnEffects(side1, side2, currentField);
        }

        // ---- Placeholders used by ExecuteTurn ----

        private static bool IsSwitchAction(PlyerClient client)
        {
            return false; // TODO: check client.Type once ActionType has values
        }

        private static bool IsMoveAction(PlyerClient client)
        {
            return true; // TODO: check client.Type once ActionType has values
        }

        private static void EntryHazards(PlyerClient client)
        {
            // TODO: Spikes damage on switch-in
        }

        private static int GetEffectiveSpeed(PlyerClient client)
        {
            return client.currentMon.Speed; // TODO: speed stages, paralysis, abilities
        }

        private static List<Pkmon> ResolveTargets(PlyerClient attackerClient, List<PlyerClient> clients)
        {
            // TODO: handle move targeting; for now, every other active Pokemon
            return clients
                .Where(c => c != attackerClient && !c.currentMon.IsFainted)
                .Select(c => c.currentMon)
                .ToList();
        }

        private static void ExecuteMovePipeline(Pkmon attacker, List<Pkmon> targets, Move move)
        {
            // TODO: beforeMove, tryMove, prepareMove, CalculateDamage,
            //       AfterMove, AfterMoveSecondary
        }
        
        private static void ResolveEndOfTurnEffects(PlyerClient side1, PlyerClient side2, Field currentField)
        {
            Weather(side1, side2, currentField);
            // TODO: Leftovers, burn/poison damage
        }*/
        }
        public static void PreSwitch(PlyerClient side1, PlyerClient side2, Field currentField)
        {
            //Happens before the switch, like for pursuit
        }
        public static void Weather(PlyerClient side1, PlyerClient side2, Field currentField)
        {
            bool weatherActive = currentField.isWeather;
            
            if (weatherActive)
            {
                currentField.WeatherDamage(currentField.isWeather, currentField.Weather);
            }
            else
            {

            }
        }
        public static void AbilityCheck(PlyerClient side1, PlyerClient side2)
        {
            //check for abilities that affect the battle
        }
        public static void switchIn(PlyerClient client)
        {
            //client.switchInPosition = new Point(100, 100); // TODO: Set actual position
        }
        public static void switchOut(Field currentField)
        {

        }


        public static PlyerClient turnFirst(PlyerClient side1, PlyerClient side2)
        {
            Random rng = new Random();

            if (side1.currentMove.Priority > 0 || side2.currentMove.Priority > 0)
            {
                if (side1.currentMove.Priority > side2.currentMove.Priority)
                {
                    return side1;
                }
                else if (side2.currentMove.Priority > side1.currentMove.Priority)
                {
                    return side2;
                }
                else
                {
                    return null;
                }
                
            }
            else
            {
                if (side1.currentMon.Speed > side2.currentMon.Speed)
                {
                    return side1;
                }
                else if (side2.currentMon.Speed > side1.currentMon.Speed)
                {
                    return side2;
                }
                else if (side2.currentMon.Speed == side1.currentMon.Speed)
                {
                    int speedTie = rng.Next(0, 2);
                    if (speedTie == 0)
                    {
                        return side1;
                    }
                    else if (speedTie == 1)
                    {
                        return side2;
                    }

                }
                
            }
            return null;
        }
        //move initiator
        public static PlyerClient turnSecond(PlyerClient sidelast)
        {
            return sidelast;
        }
        private static void side1MoveFirst(PlyerClient side1, PlyerClient side2, DamageContext context)
        {
            CalculateDamage(side1.currentMon, side2.currentMon, side1.currentMove, context);
        }
        private static void side2MoveFirst(PlyerClient side1, PlyerClient side2, DamageContext context)
        {
            CalculateDamage(side2.currentMon, side1.currentMon, side2.currentMove, context);
        }

        // Gen III: category is decided by the move's TYPE, not per-move.
        private static readonly HashSet<string> PhysicalTypes = new()
    {
        "Normal", "Fighting", "Flying", "Poison", "Ground", "Rock", "Bug", "Ghost", "Steel"
    };

        public static bool IsPhysical(string moveType) => PhysicalTypes.Contains(moveType);

        public static int CalculateDamage(Pkmon attacker, Pkmon defender,
                                          Move move, DamageContext ctx)
        {
            if (move.Power <= 0) return 0;

            // Type immunity check first (0x means no damage, never bumped to 1)
            int effTenths = GetTypeEffectiveness(move.Type, defender.Type1, defender.Type2);
            if (effTenths == 0) return 0;

            bool physical = IsPhysical(move.Type);

            // --- Stats with stage modifiers (crits ignore unhelpful stages) ---
            int atkStage = physical ? attacker.AtkStage : attacker.SpAStage;
            int defStage = physical ? defender.DefStage : defender.SpDStage;
            if (ctx.IsCritical)
            {
                if (atkStage < 0) atkStage = 0;   // ignore attacker's drops
                if (defStage > 0) defStage = 0;   // ignore defender's boosts
            }

            int attackStat = ApplyStage(physical ? attacker.Atk : attacker.SpA, atkStage);
            int defenseStat = ApplyStage(physical ? defender.Def : defender.SpD, defStage);

            // Explosion / Selfdestruct halve Defense in Gen III
            if (ctx.IsSelfDestructLike) defenseStat = Math.Max(1, defenseStat / 2);
            defenseStat = Math.Max(1, defenseStat);

            // --- Base damage (each division truncates) ---
            int level = attacker.Level;
            int levelFactor = (2 * level) / 5 + 2;                       // 22 at L50
            int damage = levelFactor * move.Power * attackStat / defenseStat;
            damage /= 50;

            // --- Modifiers applied BEFORE the +2 ---
            if (attacker.IsBurned && physical && attacker.Ability != "Guts")
                damage /= 2;

            if (!ctx.IsCritical)   // screens are ignored by crits
            {
                bool screened = physical ? ctx.ReflectUp : ctx.LightScreenUp;
                if (screened)
                    damage = ctx.IsDoubleBattle ? damage * 2 / 3 : damage / 2;
            }

            if (ctx.IsDoubleBattle && ctx.HitsMultipleTargets)
                damage /= 2;

            if (ctx.Weather == "Rain")
            {
                if (move.Type == "Water") damage = damage * 3 / 2;
                else if (move.Type == "Fire") damage /= 2;
            }
            else if (ctx.Weather == "Sun")
            {
                if (move.Type == "Fire") damage = damage * 3 / 2;
                else if (move.Type == "Water") damage /= 2;
            }

            if (ctx.FlashFireActive && move.Type == "Fire")
                damage = damage * 3 / 2;

            damage += 2;

            // --- Modifiers applied AFTER the +2 ---
            if (ctx.IsCritical) damage *= 2;           // Gen III crit is x2
            if (ctx.ChargeActive && move.Type == "Electric") damage *= 2;

            // Random roll: 85..100 inclusive
            int roll = ctx.FixedRoll ?? ctx.Rng.Next(85, 101);
            damage = damage * roll / 100;

            // STAB (x1.5, truncated)
            if (IsStab(attacker, move.Type))
                damage = damage * 3 / 2;

            // Type effectiveness, applied per defending type with truncation
            damage = ApplyEffectiveness(damage, move.Type, defender.Type1);
            damage = ApplyEffectiveness(damage, move.Type, defender.Type2);

            return Math.Max(1, damage);   // anything that isn't immune deals at least 1
        }

        private static int ApplyStage(int stat, int stage)
        {
            stage = Math.Clamp(stage, -6, 6);
            return stage >= 0
                ? stat * (2 + stage) / 2
                : stat * 2 / (2 - stage);
        }

        private static bool IsStab(Pkmon p, string moveType) =>
            (!string.IsNullOrEmpty(p.Type1) && p.Type1 == moveType) ||
            (!string.IsNullOrEmpty(p.Type2) && p.Type2 == moveType);

        private static int ApplyEffectiveness(int damage, string moveType, string defType)
        {
            if (string.IsNullOrEmpty(defType)) return damage;
            return damage * TypeMultiplierTenths(moveType, defType) / 10;
        }

        // Combined effectiveness in tenths (0, 2/5, 5, 10, 20, 40...) for immunity checks / UI
        public static int GetTypeEffectiveness(string moveType, string type1, string type2)
        {
            int a = string.IsNullOrEmpty(type1) ? 10 : TypeMultiplierTenths(moveType, type1);
            int b = string.IsNullOrEmpty(type2) ? 10 : TypeMultiplierTenths(moveType, type2);
            return a * b / 10;
        }

        // Gen III chart (no Fairy; Steel resists Ghost and Dark)
        private static readonly Dictionary<string, Dictionary<string, int>> Chart = BuildChart();

        private static int TypeMultiplierTenths(string atk, string def) =>
            Chart.TryGetValue(atk, out var row) && row.TryGetValue(def, out var m) ? m : 10;

        private static Dictionary<string, Dictionary<string, int>> BuildChart()
        {
            var c = new Dictionary<string, Dictionary<string, int>>();
            void Set(string atk, int mult, params string[] defs)
            {
                if (!c.TryGetValue(atk, out var row)) c[atk] = row = new();
                foreach (var d in defs) row[d] = mult;
            }

            Set("Normal", 5, "Rock", "Steel"); Set("Normal", 0, "Ghost");
            Set("Fire", 20, "Grass", "Ice", "Bug", "Steel");
            Set("Fire", 5, "Fire", "Water", "Rock", "Dragon");
            Set("Water", 20, "Fire", "Ground", "Rock");
            Set("Water", 5, "Water", "Grass", "Dragon");
            Set("Electric", 20, "Water", "Flying");
            Set("Electric", 5, "Electric", "Grass", "Dragon"); Set("Electric", 0, "Ground");
            Set("Grass", 20, "Water", "Ground", "Rock");
            Set("Grass", 5, "Fire", "Grass", "Poison", "Flying", "Bug", "Dragon", "Steel");
            Set("Ice", 20, "Grass", "Ground", "Flying", "Dragon");
            Set("Ice", 5, "Fire", "Water", "Ice", "Steel");
            Set("Fighting", 20, "Normal", "Ice", "Rock", "Dark", "Steel");
            Set("Fighting", 5, "Poison", "Flying", "Psychic", "Bug"); Set("Fighting", 0, "Ghost");
            Set("Poison", 20, "Grass");
            Set("Poison", 5, "Poison", "Ground", "Rock", "Ghost"); Set("Poison", 0, "Steel");
            Set("Ground", 20, "Fire", "Electric", "Poison", "Rock", "Steel");
            Set("Ground", 5, "Grass", "Bug"); Set("Ground", 0, "Flying");
            Set("Flying", 20, "Grass", "Fighting", "Bug");
            Set("Flying", 5, "Electric", "Rock", "Steel");
            Set("Psychic", 20, "Fighting", "Poison");
            Set("Psychic", 5, "Psychic", "Steel"); Set("Psychic", 0, "Dark");
            Set("Bug", 20, "Grass", "Psychic", "Dark");
            Set("Bug", 5, "Fire", "Fighting", "Poison", "Flying", "Ghost", "Steel");
            Set("Rock", 20, "Fire", "Ice", "Flying", "Bug");
            Set("Rock", 5, "Fighting", "Ground", "Steel");
            Set("Ghost", 20, "Ghost", "Psychic");
            Set("Ghost", 5, "Dark", "Steel"); Set("Ghost", 0, "Normal");
            Set("Dragon", 20, "Dragon"); Set("Dragon", 5, "Steel");
            Set("Dark", 20, "Ghost", "Psychic");
            Set("Dark", 5, "Fighting", "Dark", "Steel");
            Set("Steel", 20, "Ice", "Rock");
            Set("Steel", 5, "Fire", "Water", "Electric", "Steel");
            return c;
        }
    }
    public class Field
    {
        public bool isWeather { get; set; }

        public string Weather { get; set; }
        public void WeatherDamage(bool isWeather, string Weather)
        {
            if (isWeather)
            {
                switch (Weather)
                {
                    case "Sandstorm":
                        //none yet
                        break;
                    case "Hail":
                        //none yet
                        break;
                    case "Rain":
                        //none yet
                        break;
                    case "Sun":
                        //none yet
                        break;
                }
            }
        }
    }


}
