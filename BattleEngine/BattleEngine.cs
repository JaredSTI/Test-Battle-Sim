using System;
using System.Collections.Generic;
using System.Linq;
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
        public bool PlusMinusActive;       // attacker has Plus / Minus and its partner ability is on the field
        public bool IsSelfDestructLike;    // Explosion / Selfdestruct halve target Defense
        public Random Rng = Random.Shared; // pass a seeded RNG for tests
        public int? FixedRoll;             // 85..100 for deterministic tests
    }

    public partial class BattleEngine
    {
        // Every connected client, across all lobbies. A battle is 1v1: the first two clients sharing a LobbyId fight each other.
        public List<PlyerClient> Players { get; } = new();

        public void playerData(List<PlyerClient> data)
        {
            if (data == null) return;

            foreach (var player in data)
            {
                if (player != null && !Players.Contains(player))
                    Players.Add(player);
            }

            // Every client gets a unique PlayerId (>0). Ids already set are kept; missing/duplicate ones are filled in.
            var used = new HashSet<int>();
            foreach (var p in Players)
            {
                if (p.PlayerId <= 0 || !used.Add(p.PlayerId)) p.PlayerId = 0;
            }
            int next = 1;
            foreach (var p in Players)
            {
                if (p.PlayerId != 0) continue;
                while (used.Contains(next)) next++;
                p.PlayerId = next;
                used.Add(next);
            }

            // Lowest PlayerId = Player1, next = Player2
            Players.Sort((a, c) => a.PlayerId.CompareTo(c.PlayerId));
        }

        public PlyerClient GetPlayer(int playerId) => Players.FirstOrDefault(p => p.PlayerId == playerId);

        /// <summary>Runs one full turn for the lobby with this LobbyId.</summary>
        public void RunTurn(int lobbyId, Field field) => BattleLoop(field, Players, lobbyId);

        /// <summary>True when the lobby's battle is over (or it doesn't have two clients). winner is null on a draw.</summary>
       /* public bool IsLobbyOver(int lobbyId, out PlyerClient winner)
        {
            var lobby = GetLobby(Players, lobbyId);
            winner = null;
            return lobby.Count < 2 || IsBattleOver(lobby[0], lobby[1], out winner);
        }*/

        /// <summary>Drops every client of a finished lobby.</summary>
        public void RemoveLobby(int lobbyId) => Players.RemoveAll(c => c.LobbyId == lobbyId);

        //Field field = new Field();
        public static void BattleStart(Field currentField)
        {

        }

        // ------------------------------------------------------------------
        //  Animation events
        //  The engine decides WHEN something animates; the windows only play what it reports.
        //  Emit() queues an event, the host calls DrainEvents() after BattleStart / ExecuteTurn and sends them
        //  to both windows in order. Each event carries a snapshot of the Pokemon right after it happened.
        // ------------------------------------------------------------------
        private static readonly List<BattleEvent> pendingEvents = new();

        /// <summary>Returns everything the engine queued since the last call, in order, and clears the queue.</summary>
        public static List<BattleEvent> DrainEvents()
        {
            var list = new List<BattleEvent>(pendingEvents);
            pendingEvents.Clear();
            return list;
        }

        private static void Emit(BattleEventType type, PlyerClient who, int amount = 0, string text = "", bool heavy = false, string weather = "", string move = "", string source = "")
        {
            pendingEvents.Add(new BattleEvent
            {
                Type = type,
                PlayerId = who.PlayerId,
                Amount = amount,
                Heavy = heavy,
                Text = text,
                Weather = weather,
                Move = move,
                Source = source,
                Mon = who.currentMon != null ? MonView.From(who.currentMon) : new MonView(),
            });
        }

        /// <summary>Both leads enter the field (faster one first). Call once, after playerData has given out PlayerIds.</summary>
        public static void BattleStart(PlyerClient p1, PlyerClient p2, Field currentField)
        {
            pendingEvents.Clear();
            turnQueue.Clear();
            TurnPaused = false;
            if (p1?.currentMon == null || p2?.currentMon == null) return;

            sides = new[] { p1, p2 };
            battleField = currentField;

            // both leads are on the field BEFORE any ability acts, so Intimidate / Trace have a target
            var leads = SpeedOrder(p1, p2).ToList();
            foreach (var client in leads)
            {
                EnterField(client.currentMon);
                Emit(BattleEventType.SwitchIn, client, text: $"{client.currentMon.Name} entered the battle!");
            }
            foreach (var client in leads) AbilityCheck(client, Opponent(client, p1, p2), currentField);
        }

        // One round for one lobby; call again after both clients have submitted their next action / forced replacement.
        public static void BattleLoop(Field currentField, List<PlyerClient> clients, int lobbyId)
        {
            //var lobby = GetLobby(clients, lobbyId);
            //if (lobby.Count == 2) ExecuteTurn(lobby[0], lobby[1], currentField);
        }

        // ------------------------------------------------------------------
        //  Turn resolution (1v1)
        // ------------------------------------------------------------------
        public static void ExecuteTurn(PlyerClient p1, PlyerClient p2, Field currentField)
        {
            if (p1 == null || p2 == null) return;
            if (p1.PlayerId <= 0 || p1.PlayerId == p2.PlayerId) { p1.PlayerId = 1; p2.PlayerId = 2; } // called without playerData

            // 0. Forfeit ends that client's battle immediately.
            if (p1.Type == ActionType.Forfeit) p1.teamFainted = true;
            if (p2.Type == ActionType.Forfeit) p2.teamFainted = true;
            if (IsBattleOver(p1, p2, out _)) return;

            sides = new[] { p1, p2 };
            battleField = currentField;
            foreach (var c in sides)
            {
                if (c.currentMon == null) continue;
                c.currentMon.JustSwitched = c.currentMon.MovedThisTurn = c.currentMon.Flinched = false;
                c.currentMon.PhysicalTaken = c.currentMon.SpecialTaken = 0;
                c.currentMon.Protected = c.currentMon.V.Enduring = c.currentMon.V.MagicCoat = c.currentMon.V.Snatch = false;
                ForceBide(c);
            }

            // 1. Pre-Turn Phase: switches, faster client first (random on speed tie)
            PlyerClient pursued = null;
            foreach (var client in SpeedOrder(p1, p2).Where(IsSwitchAction))
            {
                var foe = Opponent(client, p1, p2);
                if (Pursue(client, foe, currentField)) pursued = foe;
                if (!switchIn(client)) continue;   // illegal slot / fainted target: switch is ignored
                EntryHazards(client);
                if (client.currentMon.IsFainted) continue;
                AbilityCheck(client, foe, currentField);   // e.g., Intimidate, Drizzle
            }
            if (IsBattleOver(p1, p2, out _)) return;

            // 2. Execution phase: priority, then speed (after switches), then random
            var order = GetTurnOrder(p1, p2).Where(IsMoveAction).ToList();
            lastMover = order.LastOrDefault();   // Protect / Detect fail for whoever acts last
            turnQueue.Clear();
            foreach (var c in order)
                if (c != pursued) turnQueue.Enqueue(c);
            TurnPaused = true;
            ResumeTurn(p1, p2, currentField);
        }

        static readonly Queue<PlyerClient> turnQueue = new();
        public static bool TurnPaused { get; private set; }

        // Runs what is left of the turn; stops early while a Baton Pass is waiting for its replacement
        public static void ResumeTurn(PlyerClient p1, PlyerClient p2, Field currentField)
        {
            while (turnQueue.Count > 0)
            {
                var attacker = turnQueue.Dequeue();
                var defender = Opponent(attacker, p1, p2);

                // Gen III: if a client fainted earlier this turn, it gets no move
                // and a faint on the other side means this move simply never happens.
                // JustSwitched here = dragged in by Roar / Whirlwind, so it has no move of its own this turn
                if (!CanAct(attacker) || !CanAct(defender) || attacker.currentMon.JustSwitched) continue;

                attacker.currentMon.MovedThisTurn = true;
                ExecuteMovePipeline(attacker, defender, currentField);

                UpdateFaintState(p1);
                UpdateFaintState(p2);

                // Last Pokemon down: the battle ends right now, no end-of-turn effects.
                if (IsBattleOver(p1, p2, out _)) { TurnPaused = false; return; }
                foreach (var c in SpeedOrder(p1, p2)) CheckBerries(c);
                if (p1.BatonPassing || p2.BatonPassing) return;
            }

            // 3. End-of-Turn Phase (Weather, Leftovers, Burn/Poison damage)
            TurnPaused = false;
            ResolveEndOfTurnEffects(p1, p2, currentField);
            UpdateFaintState(p1);
            UpdateFaintState(p2);
        }

        // ---- Battle state helpers ----

        // Decided by PlayerId, not by object reference.
        private static PlyerClient Opponent(PlyerClient c, PlyerClient p1, PlyerClient p2) =>
            c.PlayerId == p1.PlayerId ? p2 : p1;

        /// <summary>Client hasn't been eliminated (still has a Pokemon able to fight, or at least reserves).</summary>
        private static bool InBattle(PlyerClient c) => c != null && !c.teamFainted;

        /// <summary>Client has an active Pokemon that can act right now.</summary>
        private static bool CanAct(PlyerClient c) => InBattle(c) && c.currentMon != null && !c.currentMon.IsFainted;

        /// <summary>True when either client is out. winner is null on a draw (both out).</summary>
        public static bool IsBattleOver(PlyerClient p1, PlyerClient p2, out PlyerClient winner)
        {
            bool a = InBattle(p1), b = InBattle(p2);
            winner = a && !b ? p1 : (!a && b ? p2 : null);
            return !(a && b);
        }

        private static void UpdateFaintState(PlyerClient c)
        {
            if (c?.currentMon == null || !c.currentMon.IsFainted) return;

            if (!c.currentMonFainted) Emit(BattleEventType.Faint, c, text: $"{c.currentMon.Name} fainted!");   // only once per Pokemon
            c.currentMonFainted = true;
            var party = c.currentTeam?.party;
            bool hasReserve = party != null && party.Any(p => p != null && !p.IsFainted);
            if (!hasReserve) c.teamFainted = true;
        }

        private static bool IsSwitchAction(PlyerClient client) =>
            InBattle(client) && client.Type == ActionType.Switch;

        private static bool IsMoveAction(PlyerClient client) =>
            InBattle(client) && client.Type == ActionType.Move;

        private static IEnumerable<PlyerClient> SpeedOrder(PlyerClient p1, PlyerClient p2)
        {
            return new[] { p1, p2 }
                .Select(c => (client: c, speed: GetEffectiveSpeed(c), tie: Random.Shared.Next()))
                .OrderByDescending(x => x.speed)
                .ThenBy(x => x.tie)               // 50/50 on a speed tie
                .Select(x => x.client)
                .ToList();
        }

        private static List<PlyerClient> GetTurnOrder(PlyerClient p1, PlyerClient p2)
        {
            return new[] { p1, p2 }
                .Where(c => IsMoveAction(c) && c.currentMove != null && CanAct(c))
                .Select(c => (client: c,
                              priority: c.currentMove.Priority,
                              speed: GetEffectiveSpeed(c),
                              tie: Random.Shared.Next()))
                .OrderByDescending(x => x.priority)
                .ThenByDescending(x => x.speed)
                .ThenBy(x => x.tie)               // 50/50 on a speed tie
                .Select(x => x.client)
                .ToList();
        }

        private static int GetEffectiveSpeed(PlyerClient client)
        {
            int speed = ApplyStage(client.currentMon?.Speed ?? 0, client.currentMon?.SpeedStage ?? 0);
            if (client.currentMon != null && WeatherSpeedBoost(client.currentMon)) speed *= 2;   // Swift Swim / Chlorophyll
            if (client.currentMon?.Status == "Paralyze") speed /= 4;   // Gen III: paralysis quarters Speed (halved only from Gen VII)
            return speed;
        }

        private static bool IsSelfDestructLike(Move move) =>
            Key(move) is "explosion" or "selfdestruct";   // the database spells it "Self-Destruct"

        // ---- Move execution ----

        private static void ExecuteMovePipeline(PlyerClient attackerClient, PlyerClient defenderClient, Field currentField)
        {
            var user = attackerClient.currentMon;
            var target = defenderClient.currentMon;
            var encore = user?.V.Encore;
            if (encore != null && encore.CurrentPP > 0 && attackerClient.currentMove?.Name != "Struggle")
                attackerClient.currentMove = encore;

            var chosen = attackerClient.currentMove;
            int basePower = chosen?.Power ?? 0;
            bool targetAlive = target != null && !target.IsFainted;
            try { RunMove(attackerClient, defenderClient, currentField); }
            finally { if (chosen != null) chosen.Power = basePower; }   // undo PreparePower
            if (targetAlive && user != null && chosen != null) AfterFaintEffects(attackerClient, user, target!, chosen);
        }

        private static void RunMove(PlyerClient attackerClient, PlyerClient defenderClient, Field currentField)
        {
            var attacker = attackerClient.currentMon;
            var defender = defenderClient.currentMon;
            var move = attackerClient.currentMove;
            if (attacker == null || defender == null || move == null) return;

            attacker.V.DestinyBond = attacker.V.Grudge = false;

            bool canMove = TryMove(attackerClient, move);
            if (canMove && attacker.BideTurns == 0 && Restriction(attacker, defender, move) is { } reason) { Say(attackerClient, reason); canMove = false; }
            // Protect's streak ends when anything else happens: another move, or a lost turn
            if (!canMove || Key(move) is not ("protect" or "detect" or "endure")) attacker.ProtectStreak = 0;
            if (!canMove) { attacker.BideTurns = 0; return; }   // a lost turn also ends Bide

            // PP is only spent when the move is actually used (misses and failures count, lost turns don't)
            bool storing = Key(move) == "bide" && attacker.BideTurns > 0;   // Bide only costs PP when it starts
            if (!storing && move.CurrentPP > 0) move.CurrentPP--;
            if (HasItem(attacker, "Choice Band") && Key(move) != "struggle") attacker.LockedMove = move;
            attacker.V.LastMove = move;

            UseMove(attackerClient, defenderClient, currentField, move, storing);
        }

        private static void UseMove(PlyerClient attackerClient, PlyerClient defenderClient, Field currentField, Move move, bool storing)
        {
            var attacker = attackerClient.currentMon;
            var defender = defenderClient.currentMon;
            var types = (defender.Type1, defender.Type2);
            bool exposed = defender.V.Identified && move.Type is "Normal" or "Fighting" && HasType(defender, "Ghost");
            if (exposed)
            {
                if (defender.Type1 == "Ghost") defender.Type1 = "";
                if (defender.Type2 == "Ghost") defender.Type2 = "";
            }
            try { ResolveMove(attackerClient, defenderClient, currentField, move, storing); }
            finally { if (exposed) (defender.Type1, defender.Type2) = types; }
        }

        private static void ResolveMove(PlyerClient attackerClient, PlyerClient defenderClient, Field currentField, Move move, bool storing)
        {
            var attacker = attackerClient.currentMon;
            var defender = defenderClient.currentMon;

            Emit(BattleEventType.MoveUsed, attackerClient, text: $"{attacker.Name} used {move.Name}!", move: move.Name);

            // Damp (either side) stops Explosion / Self-Destruct before anything happens, so the user survives
            if (IsSelfDestructLike(move) && DampHolder(attackerClient, defenderClient) is { } damp)
            {
                ShowAbility(damp);
                Say(damp, $"{damp.currentMon.Name}'s Damp prevents {attacker.Name} from using {move.Name}!");
                return;
            }

            PreparePower(attackerClient, defenderClient, move);
            if (sides.Any(c => CanAct(c) && ((c.currentMon.V.MudSport && move.Type == "Electric") || (c.currentMon.V.WaterSport && move.Type == "Fire"))))
                move.Power /= 2;

            bool targetsFoe = move.Power > 0 || move.hasStatusEffect || move.OppStages.Any(d => d != 0)
                              || Key(move) is "roar" or "whirlwind" or "trick" || IsOneHitKO(move) || FoeUtility.Contains(Key(move));

            // Pressure: a move aimed at it costs one extra PP
            if (targetsFoe && Has(defender, "Pressure") && !storing && move.CurrentPP > 0) move.CurrentPP--;

            // Weather moves (Rain Dance, Sunny Day, Sandstorm, Hail): replace the weather, which then lasts until replaced again
            string? moveWeather = WeatherFromMove(move.Name);
            if (moveWeather != null)
            {
                if (!SetWeather(currentField, moveWeather, attackerClient, WeatherStartText(moveWeather)))
                    Emit(BattleEventType.MoveUsed, attackerClient, text: "But it failed!");   // that weather is already active
                return;
            }

            if (Intercepted(attackerClient, defenderClient, currentField, move)) return;

            if (UniqueMove(attackerClient, defenderClient, currentField, move)) return;

            if (targetsFoe && defender.Protected) { Say(defenderClient, $"{defender.Name} protected itself!"); return; }
            if (targetsFoe && BlockedByAbility(attackerClient, defenderClient, move))
            {
                if (IsSelfDestructLike(move)) attacker.CurrentHP = 0;
                return;
            }
            if (targetsFoe && !Hits(attackerClient, defenderClient, move))
            {
                MarkMissed();
                Say(attackerClient, $"{attacker.Name}'s attack missed!");
                if (IsSelfDestructLike(move)) attacker.CurrentHP = 0;
                return;
            }

            // fixed damage, Counter, Bide, Present's heal, Stockpile (BattleEngine.SMoves.cs)
            if (SpecialMove(attackerClient, defenderClient, move)) return;
            if (UtilityMove(attackerClient, defenderClient, currentField, move)) return;

            // Status moves that only change stats (Swords Dance, Growl, ...) have nothing else to do
            if (move.Power <= 0)
            {
                if (defender.SubstituteHP > 0 && targetsFoe) { Say(attackerClient, "But it failed!"); return; }
                if (Key(move) == "trick") { Trick(attackerClient, defenderClient); return; }
                ApplyMoveStages(move, attackerClient, defenderClient, hit: true);
                TryStatus(attackerClient, defenderClient, move);
            }

            // TODO: beforeMove, tryMove (paralysis/sleep/flinch), prepareMove (charging), accuracy/Protect,
            //       AfterMove (status, recoil), AfterMoveSecondary (secondary effects, abilities)

            if (move.Power > 0)
            {
                var rng = attackerClient.Rng ?? Random.Shared;
                int eff = GetTypeEffectiveness(move.Type, defender.Type1, defender.Type2);
                bool spitUp = Key(move) == "spitup";                // Gen III: no crit and no random roll
                bool crit = !spitUp && rng.Next(attacker.V.FocusEnergy ? 4 : 16) == 0;
                if (crit && eff != 0 && (Has(defender, "Battle Armor") || Has(defender, "Shell Armor")))
                {
                    crit = false;
                    ShowAbility(defenderClient);
                }
                if (eff != 0 && Key(move) == "brickbreak" && (defenderClient.ReflectUp || defenderClient.LightScreenUp))
                {
                    defenderClient.ReflectUp = defenderClient.LightScreenUp = false;
                    defenderClient.ReflectTurns = defenderClient.LightScreenTurns = 0;
                    Say(defenderClient, "The barrier was shattered!");
                }
                var ctx = new DamageContext
                {
                    IsCritical = crit,
                    ReflectUp = defenderClient.ReflectUp,           // screens belong to the DEFENDER's side
                    LightScreenUp = defenderClient.LightScreenUp,
                    IsDoubleBattle = false,
                    HitsMultipleTargets = false,
                    Weather = EffectiveWeather(),
                    PlusMinusActive = PlusMinusPartner(attacker),
                    FlashFireActive = attackerClient.FlashFireActive,
                    ChargeActive = attackerClient.ChargeActive,
                    IsSelfDestructLike = IsSelfDestructLike(move),
                    Rng = rng,
                    FixedRoll = spitUp ? 100 : attackerClient.FixedRoll
                };
                if (spitUp) attacker.StockpileCount = 0;

                int damage = CalculateDamage(attacker, defender, move, ctx);
                if (damage > 0) AnnounceDamageAbilities(attackerClient, defenderClient, move, ctx);
                int hpBefore = defender.CurrentHP;
                bool subHit = defender.SubstituteHP > 0;
                if (subHit)
                {
                    defender.SubstituteHP = Math.Max(0, defender.SubstituteHP - damage);
                    Say(defenderClient, defender.SubstituteHP > 0 ? "The substitute took the hit!" : $"{defender.Name}'s substitute faded!");
                }
                else defender.CurrentHP = Math.Max(0, defender.CurrentHP - Endured(defenderClient, damage));
                if (move.Type == "Electric") attackerClient.ChargeActive = false;

                // "heavy" = took a quarter of its max HP or more in one hit (picks the big impact animation)
                int dealt = hpBefore - defender.CurrentHP;
                if (dealt > 0 && !subHit) RecordDamage(defender, move, dealt);
                bool superEffective = eff >= 20;
                if (dealt > 0) Emit(BattleEventType.Damage, defenderClient, dealt, heavy: superEffective || dealt * 2 >= defender.MaxHP);

                // Dialogue line after the hit: nothing at all for normal (1x) effectiveness.
                // Tenths: 20+ = 2x or more, 1..5 = 0.5x or less, 0 = immune.
                if (eff >= 20) Emit(BattleEventType.Effectiveness, defenderClient, text: "It's super effective!");
                else if (eff == 0) Emit(BattleEventType.Effectiveness, defenderClient, text: $"It doesn't affect {defender.Name}...");
                else if (eff <= 5) Emit(BattleEventType.Effectiveness, defenderClient, text: "It's not very effective...");

                // stat drops / boosts that come with a damaging move (Psychic, Overheat, Ancientpower, ...)
                ApplyMoveStages(move, attackerClient, defenderClient, hit: eff != 0 && !subHit);   // a substitute blocks drops; the user's own changes still happen
                if (eff != 0 && !subHit)
                {
                    if (move.Type == "Fire" && defender.Status == "Freeze") { defender.Status = ""; Say(defenderClient, $"{defender.Name} thawed out!"); }
                    TryStatus(attackerClient, defenderClient, move);
                    TryFlinch(attackerClient, defenderClient, move);
                }
                if (eff != 0 && Key(move) == "rapidspin" && attackerClient.SpikeLayers > 0)
                {
                    attackerClient.SpikeLayers = 0;
                    Emit(BattleEventType.Hazard, attackerClient, 0, $"{attacker.Name} blew away the spikes!");
                }
                if (Key(move) == "rapidspin" && eff != 0) attacker.V.Seeded = false;
                if (dealt > 0 && !subHit) ItemMoves(attackerClient, defenderClient, move);
                if (dealt > 0 && !subHit) OnHitAbilities(attackerClient, defenderClient, move);   // contact, Color Change
                AfterDamage(attackerClient, defenderClient, move, dealt);
            }

            // Explosion / Selfdestruct: the user faints even if the target was immune
            if (IsSelfDestructLike(move)) attacker.CurrentHP = 0;
        }

        // ------------------------------------------------------------------
        //  Stat stages from moves (amounts come from the Moves table: Atk/Def/SpA/SpD/Speed/Evasion/Accuracy for the
        //  user, Opp* for the target). Each group that really changes emits one StatChange event (dialogue + icons).
        // ------------------------------------------------------------------

        static readonly (string Label, Func<Pkmon, int> Get, Action<Pkmon, int> Set)[] StatTable =
        {
            ("Attack",      m => m.AtkStage,      (m, v) => m.AtkStage = v),
            ("Defense",     m => m.DefStage,      (m, v) => m.DefStage = v),
            ("Sp. Atk",     m => m.SpAStage,      (m, v) => m.SpAStage = v),
            ("Sp. Def",     m => m.SpDStage,      (m, v) => m.SpDStage = v),
            ("Speed",       m => m.SpeedStage,    (m, v) => m.SpeedStage = v),
            ("evasiveness", m => m.EvasionStage,  (m, v) => m.EvasionStage = v),
            ("accuracy",    m => m.AccuracyStage, (m, v) => m.AccuracyStage = v),
        };

        // The DB has no chance column for these, so: damaging moves that drop the TARGET's stats default to 10%
        // (override per move here); a user's own drops (Overheat, Superpower) always happen; own boosts on a damaging
        // move (Metal Claw, Steel Wing, Ancientpower) are 10%. Pure status moves always apply.
        static readonly Dictionary<string, int> StageChanceOverride = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Mud-Slap"] = 100,
            ["Octazooka"] = 50,
            ["Crunch"] = 20,
            ["Shadow Ball"] = 20,
            ["Crush Claw"] = 50,
            ["Iron Tail"] = 30,
            ["Rock Smash"] = 50,
        };

        private static void ApplyMoveStages(Move move, PlyerClient attackerClient, PlyerClient defenderClient, bool hit)
        {
            bool damaging = move.Power > 0;
            var rng = attackerClient.Rng ?? Random.Shared;

            var own = move.SelfStages;
            if (own.Any(d => d != 0))
            {
                int chance = !damaging ? 100 : own.Any(d => d > 0) ? 10 : 100;
                if (rng.Next(100) < chance * SereneGrace(attackerClient)) ApplyStages(attackerClient, own);
            }

            var opp = move.OppStages;
            // Shield Dust blocks the side effects of damaging moves
            if (hit && opp.Any(d => d != 0) && !(damaging && Has(defenderClient.currentMon, "Shield Dust")))
            {
                int chance = !damaging ? 100
                    : StageChanceOverride.TryGetValue(move.Name ?? "", out int c) ? c
                    : move.StatusEffectChance > 0 ? move.StatusEffectChance : 10;
                if (rng.Next(100) < chance * SereneGrace(attackerClient)) ApplyStages(defenderClient, opp, fromFoe: true);
            }
        }

        private static void ApplyStages(PlyerClient target, int[] deltas, bool fromFoe = false)
        {
            var mon = target.currentMon;
            if (mon == null || mon.CurrentHP <= 0) return;

            var upLines = new List<string>();
            var downLines = new List<string>();
            var blocked = new List<string>();
            if (fromFoe) deltas = BlockStatDrops(target, deltas);   // Clear Body, White Smoke, Hyper Cutter, Keen Eye

            for (int i = 0; i < StatTable.Length; i++)
            {
                int d = deltas[i];
                if (d == 0) continue;

                var (label, get, set) = StatTable[i];
                int cur = get(mon);
                if (d > 0 && cur >= 6) { blocked.Add($"{mon.Name}'s {label} won't go any higher!"); continue; }
                if (d < 0 && cur <= -6) { blocked.Add($"{mon.Name}'s {label} won't go any lower!"); continue; }

                int now = Math.Clamp(cur + d, -6, 6);
                set(mon, now);
                int size = Math.Abs(now - cur);
                if (d > 0) upLines.Add($"{mon.Name}'s {label} {(size >= 3 ? "rose drastically!" : size == 2 ? "sharply rose!" : "rose!")}");
                else downLines.Add($"{mon.Name}'s {label} {(size >= 3 ? "severely fell!" : size == 2 ? "harshly fell!" : "fell!")}");
            }

            if (upLines.Count > 0) Emit(BattleEventType.StatChange, target, upLines.Count, string.Join("\n", upLines));
            if (downLines.Count > 0) Emit(BattleEventType.StatChange, target, -downLines.Count, string.Join("\n", downLines));
            foreach (var line in blocked) Emit(BattleEventType.MoveUsed, target, text: line);
        }

        // ---- Accuracy, status conditions and unique move effects (Gen III rules) ----
        static PlyerClient lastMover;   // set each turn by the execution phase

        static string Key(Move m) => (m.Name ?? "").Replace(" ", "").Replace("-", "").ToLowerInvariant();
        static Random Rng(PlyerClient c) => c.Rng ?? Random.Shared;
        static void Say(PlyerClient who, string text) => Emit(BattleEventType.Effectiveness, who, text: text);
        static bool HasType(Pkmon m, string t) =>
            string.Equals(m.Type1, t, StringComparison.OrdinalIgnoreCase) || string.Equals(m.Type2, t, StringComparison.OrdinalIgnoreCase);

        static void Hurt(PlyerClient c, int amount, string text, string source = "") =>
            Apply(c, -Math.Max(1, amount), text, source);

        static void Apply(PlyerClient c, int delta, string text, string source = "")
        {
            var m = c.currentMon;
            m.CurrentHP = Math.Clamp(m.CurrentHP + delta, 0, m.MaxHP);
            if (delta < 0) Emit(BattleEventType.Damage, c, -delta, text: text, source: source);
            else Say(c, text);
        }

        static void ClearVolatile(Pkmon m)
        {
            if (m == null) return;
            m.ConfuseTurns = 0; m.SubstituteHP = 0; m.ToxicCounter = 0; m.Protected = false; m.ProtectStreak = 0;
            m.LockedMove = null;
            m.BideTurns = m.BideDamage = m.StockpileCount = 0;
            m.V = new MonState();
        }

        // sleep / freeze / confusion / paralysis: false = the Pokemon loses its turn
        static bool TryMove(PlyerClient c, Move move)
        {
            var m = c.currentMon;
            if (m.Status == "Sleep")
            {
                if (Has(m, "Early Bird")) { ShowAbility(c); m.SleepTurns--; }   // sleep wears off twice as fast
                if (--m.SleepTurns <= 0) { m.Status = ""; Say(c, $"{m.Name} woke up!"); }
                else { Emit(BattleEventType.Sleep, c, text: $"{m.Name} is fast asleep."); if (Key(move) is not ("snore" or "sleeptalk")) return false; }
            }
            if (m.Status == "Freeze")
            {
                if (Rng(c).Next(100) >= 20 && Key(move) is not ("flamewheel" or "sacredfire")) { Emit(BattleEventType.Freeze, c, text: $"{m.Name} is frozen solid!"); return false; }
                m.Status = ""; Say(c, $"{m.Name} thawed out!");
            }
            if (m.Loafing && Has(m, "Truant")) { ShowAbility(c); Say(c, $"{m.Name} is loafing around!"); return false; }
            if (m.Flinched) { Say(c, $"{m.Name} flinched!"); return false; }
            if (m.ConfuseTurns > 0)
            {
                if (--m.ConfuseTurns == 0) Say(c, $"{m.Name} snapped out of confusion!");
                else
                {
                    Emit(BattleEventType.Confused, c, text: $"{m.Name} is confused!");   // animation before it moves
                    if (Rng(c).Next(2) == 0)
                    {
                        int atk = ApplyStage(m.Atk, m.AtkStage), def = Math.Max(1, ApplyStage(m.Def, m.DefStage));
                        if (HasItem(m, "Choice Band")) atk = atk * 3 / 2;
                        Emit(BattleEventType.ConfusionHit, c, text: "It hurt itself in its confusion!");
                        Hurt(c, ((2 * m.Level / 5 + 2) * 40 * atk / def) / 50 + 2, "");
                        return false;
                    }
                }
            }
            if (m.Status == "Paralyze" && Rng(c).Next(4) == 0)
            {
                Emit(BattleEventType.Paralyze, c, text: $"{m.Name} is paralyzed and can't move!");
                return false;
            }
            if (m.Attracted)
            {
                Say(c, $"{m.Name} is in love!");
                if (Rng(c).Next(2) == 0) { Say(c, $"{m.Name} is immobilized by love!"); return false; }
            }
            return true;
        }

        // Accuracy 0 (NULL in the database) = never misses
        static bool Hits(PlyerClient a, PlyerClient d, Move move)
        {
            if (move.Accuracy <= 0 || a.currentMon.V.LockOnTurns > 0) return true;
            var user = a.currentMon;
            var target = d.currentMon;
            int s = Math.Clamp(user.AccuracyStage - (target.V.Identified ? 0 : target.EvasionStage), -6, 6);
            double mult = s >= 0 ? (3.0 + s) / 3 : 3.0 / (3 - s);
            if (Has(user, "Compound Eyes")) mult *= 1.3;
            if (Has(user, "Hustle") && IsPhysical(move.Type)) mult *= 0.8;

            int needed = (int)(move.Accuracy * mult);
            bool veil = Has(target, "Sand Veil") && EffectiveWeather() == "Sandstorm";
            int roll = Rng(a).Next(100);
            if (!veil) return roll < needed;
            if (roll < needed * 4 / 5) return true;
            if (roll < needed) ShowAbility(d);   // only pops up when Sand Veil is what caused the miss
            return false;
        }

        static void TryStatus(PlyerClient a, PlyerClient d, Move move)
        {
            var t = d.currentMon;
            bool pure = move.Power <= 0;
            if (t.IsFainted || t.SubstituteHP > 0) { if (pure && move.hasStatusEffect) Say(a, "But it failed!"); return; }
            if (!move.hasStatusEffect) return;
            if (d.SafeguardTurns > 0)
            {
                if (pure) Say(d, $"{t.Name} is protected by Safeguard!");
                return;
            }
            if (!pure && (Has(t, "Shield Dust") || Rng(a).Next(100) >= move.StatusEffectChance * SereneGrace(a))) return;

            if (move.isConfuse && t.ConfuseTurns == 0)
            {
                if (Has(t, "Own Tempo")) { ShowAbility(d); Say(d, $"{t.Name}'s Own Tempo prevents confusion!"); }
                else { t.ConfuseTurns = Rng(a).Next(2, 6); Say(d, $"{t.Name} became confused!"); CureBerry(d); }
            }

            string s = move.isBurn ? "Burn" : move.isPoison ? "Poison" : move.isParalyze ? "Paralyze" : move.isFreeze ? "Freeze" : move.isSleep ? "Sleep" : "";
            if (s == "") return;
            if (pure && s == "Paralyze" && GetTypeEffectiveness(move.Type, t.Type1, t.Type2) == 0) { Say(a, "But it failed!"); return; }
            Inflict(d, s, s == "Poison" && Key(move) is "toxic" or "poisonfang", a, announceFail: pure);
        }

        // Can this Pokémon be given the status at all (ignoring abilities)?
        static bool CanTakeStatus(Pkmon t, string s) =>
            !t.IsFainted && t.Status == "" && !t.IsBurned
            && !(s == "Burn" && HasType(t, "Fire")) && !(s == "Freeze" && HasType(t, "Ice"))
            && !(s == "Poison" && (HasType(t, "Poison") || HasType(t, "Steel")));

        // The one place a status is applied: immunity abilities and Synchronize live here.
        static void Inflict(PlyerClient d, string s, bool bad, PlyerClient source, bool announceFail)
        {
            var t = d.currentMon;
            if (!CanTakeStatus(t, s)) { if (announceFail) Say(source, "But it failed!"); return; }
            if (source != d && d.SafeguardTurns > 0) { if (announceFail) Say(d, $"{t.Name} is protected by Safeguard!"); return; }
            if (AbilityPreventsStatus(t, s))
            {
                ShowAbility(d);
                Say(d, $"{t.Name}'s {t.Ability} prevents {StatusNoun(s)}!");
                return;
            }

            t.Status = s;
            t.IsBurned = s == "Burn";
            if (s == "Sleep") t.SleepTurns = Rng(source).Next(2, 6);
            t.ToxicCounter = bad ? 1 : 0;
            t.BadlyPoisoned = bad;
            string text = $"{t.Name} " + s switch
            {
                "Burn" => "was burned!",
                "Poison" => bad ? "was badly poisoned!" : "was poisoned!",
                "Paralyze" => "is paralyzed!",
                "Freeze" => "was frozen solid!",
                _ => "fell asleep!"
            };
            if (Enum.TryParse(s, out BattleEventType ev)) Emit(ev, d, text: text); else Say(d, text);

            // Synchronize passes burn / paralysis / poison back (Toxic comes back as regular poison)
            if (Has(t, "Synchronize") && s is "Burn" or "Paralyze" or "Poison" && source != d
                && CanAct(source) && CanTakeStatus(source.currentMon, s))
            {
                ShowAbility(d);
                Inflict(source, s, false, d, announceFail: false);
            }
            CureBerry(d);
        }

        // moves that replace the normal pipeline; true = handled
        static bool UniqueMove(PlyerClient a, PlyerClient d, Field field, Move move)
        {
            var m = a.currentMon;
            string k = Key(move);
            bool full = m.CurrentHP >= m.MaxHP;
            switch (k)
            {
                case "recover" or "softboiled" or "milkdrink" or "slackoff" or "moonlight" or "synthesis" or "morningsun":
                    if (full) { Say(a, "But it failed!"); return true; }
                    int heal = m.MaxHP / 2;
                    string sky = EffectiveWeather();
                    if (k is "moonlight" or "synthesis" or "morningsun" && sky != "")
                        heal = sky == "Sun" ? m.MaxHP * 2 / 3 : m.MaxHP / 4;
                    Apply(a, heal, $"{m.Name} regained health!");
                    return true;
                case "rest":
                    if (full) { Say(a, "But it failed!"); return true; }
                    if (AbilityPreventsStatus(m, "Sleep")) { ShowAbility(a); Say(a, "But it failed!"); return true; }
                    m.Status = "Sleep"; m.SleepTurns = 3; m.IsBurned = false; m.BadlyPoisoned = false;
                    Apply(a, m.MaxHP, $"{m.Name} slept and became healthy!");
                    CureBerry(a);
                    return true;
                case "substitute":
                    int cost = m.MaxHP / 4;
                    if (m.SubstituteHP > 0 || m.CurrentHP <= cost) { Say(a, "But it failed!"); return true; }
                    m.SubstituteHP = cost;
                    Hurt(a, cost, $"{m.Name} made a substitute!");
                    return true;
                case "protect" or "detect" or "endure":
                    // Gen III: each use in a row halves the success chance (100%, 50%, 25%, then 12.5%)
                    if (a == lastMover || Rng(a).Next(1 << Math.Min(m.ProtectStreak, 3)) != 0)
                    {
                        m.ProtectStreak = 0;
                        Say(a, "But it failed!");
                        return true;
                    }
                    m.ProtectStreak++;
                    if (k == "endure") m.V.Enduring = true;
                    else m.Protected = true;
                    Say(a, k == "endure" ? $"{m.Name} braced itself!" : $"{m.Name} protected itself!");
                    return true;
                case "spikes":
                    if (d.SpikeLayers >= 3) { Say(a, "But it failed!"); return true; }
                    d.SpikeLayers++;
                    Emit(BattleEventType.Hazard, d, d.SpikeLayers, $"Spikes were scattered around the feet of {d.currentMon.Name}'s team!");
                    return true;
                case "recycle":
                    Recycle(a);
                    return true;
                case "roar" or "whirlwind":
                    DragOut(a, d, field, move);
                    return true;
                case "guillotine" or "horndrill" or "fissure" or "sheercold":
                    OneHitKO(a, d, move);
                    return true;
            }
            return false;
        }

        static void AfterDamage(PlyerClient a, PlyerClient d, Move move, int dealt)
        {
            if (dealt <= 0) return;
            var m = a.currentMon;
            switch (Key(move))
            {
                case "absorb" or "megadrain" or "gigadrain" or "leechlife" or "drainpunch":
                    if (Has(d.currentMon, "Liquid Ooze")) { ShowAbility(d); Hurt(a, dealt / 2, $"{m.Name} sucked up the liquid ooze!"); }
                    else Apply(a, Math.Max(1, dealt / 2), $"{m.Name} drained energy!");
                    break;
                case "struggle":   // Rock Head does not stop Struggle's recoil
                    Hurt(a, dealt / 4, $"{m.Name} is hit with recoil!"); break;
                case "takedown" or "submission":
                    if (Has(m, "Rock Head")) ShowAbility(a);
                    else Hurt(a, dealt / 4, $"{m.Name} is hit with recoil!");
                    break;
                case "doubleedge" or "volttackle" or "bravebird" or "flareblitz":
                    if (Has(m, "Rock Head")) ShowAbility(a);
                    else Hurt(a, dealt / 3, $"{m.Name} is hit with recoil!");
                    break;
            }
        }

        static void StatusDamage(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            m.Protected = false;
            if (m.Status == "Burn" || m.IsBurned)
            {
                Emit(BattleEventType.Burn, c, text: $"{m.Name} is hurt by its burn!");
                Hurt(c, m.MaxHP / 8, "");
            }
            else if (m.Status == "Poison")
            {
                int hp;
                if (m.BadlyPoisoned)
                {
                    int counter = Math.Max(1, m.ToxicCounter);
                    hp = counter * Math.Max(1, m.MaxHP / 16);
                    m.ToxicCounter = Math.Min(15, counter + 1);
                }
                else
                {
                    hp = Math.Max(1, m.MaxHP / 8);
                }
                Emit(BattleEventType.Poison, c, text: $"{m.Name} is hurt by poison!");   // poison and Toxic
                Hurt(c, hp, "", source: "Poison");
            }

        }

        // Pursuit hits a Pokemon that is switching out, at double power, before it leaves
        static bool Pursue(PlyerClient switcher, PlyerClient foe, Field field)
        {
            if (!IsMoveAction(foe) || !CanAct(foe) || !CanAct(switcher) || foe.currentMove == null || Key(foe.currentMove) != "pursuit") return false;
            var move = foe.currentMove;
            int power = move.Power;
            move.Power = power * 2;
            try { ExecuteMovePipeline(foe, switcher, field); }
            finally { move.Power = power; }
            UpdateFaintState(switcher);
            CheckBerries(foe);
            return true;
        }

        private static void ResolveEndOfTurnEffects(PlyerClient p1, PlyerClient p2, Field currentField)
        {
            Weather(p1, p2, currentField);
            foreach (var c in SpeedOrder(p1, p2))
            {
                EndOfTurnHealing(c);     // Rain Dish, Shed Skin
                EndOfTurnItems(c);
                UtilityEndOfTurn(c);
                StatusDamage(c);
                EndOfTurnBoosts(c);      // Speed Boost, Truant
            }
            foreach (var c in SpeedOrder(p1, p2)) CheckBerries(c);
            RefreshForecast();
        }

        // ---- Placeholders used by ExecuteTurn ----

        private static void EntryHazards(PlyerClient client)
        {
            var mon = client.currentMon;
            if (mon == null || mon.IsFainted || client.SpikeLayers <= 0) return;
            if (HasType(mon, "Flying") || Has(mon, "Levitate")) return;

            int divisor = client.SpikeLayers switch { 1 => 8, 2 => 6, _ => 4 };
            Hurt(client, mon.MaxHP / divisor, $"{mon.Name} was hurt by the spikes!", source: "Spikes");
            UpdateFaintState(client);
        }

        public static void PreSwitch(PlyerClient p1, PlyerClient p2, Field currentField)
        {
            //Happens before the switch, like for pursuit
        }

        // ------------------------------------------------------------------
        //  Weather
        //  Field.Weather is "Rain", "Sun", "Sandstorm" or "Hail" while isWeather is true. Nothing here ends it:
        //  it stays until another weather move or weather ability replaces it.
        // ------------------------------------------------------------------

        private static string? WeatherFromMove(string? moveName) => moveName switch
        {
            "Rain Dance" => "Rain",
            "Sunny Day" => "Sun",
            "Sandstorm" => "Sandstorm",
            "Hail" => "Hail",
            _ => null
        };

        private static string? WeatherFromAbility(string? ability) => ability switch
        {
            "Drizzle" => "Rain",
            "Drought" => "Sun",
            "Sand Stream" => "Sandstorm",
            _ => null
        };

        private static string WeatherStartText(string weather) => weather switch
        {
            "Rain" => "It started to rain!",
            "Sun" => "The sunlight turned harsh!",
            "Sandstorm" => "A sandstorm kicked up!",
            "Hail" => "It started to hail!",
            _ => ""
        };

        /// <summary>Changes the weather and queues the Weather event (dialogue + picture). False if it was already that weather.</summary>
        private static bool SetWeather(Field? field, string weather, PlyerClient source, string text)
        {
            if (field == null) return false;
            if (field.isWeather && field.Weather == weather) return false;
            field.isWeather = true;
            field.Weather = weather;
            Emit(BattleEventType.Weather, source, text: text, weather: weather);
            foreach (var side in sides) AnnounceWeatherAbility(side);
            RefreshForecast();
            return true;
        }

        // End of turn: Sandstorm hurts everything but Rock / Ground / Steel, Hail everything but Ice (1/16 max HP, Gen III).
        public static void Weather(PlyerClient p1, PlyerClient p2, Field currentField)
        {
            if (currentField == null || !currentField.isWeather) return;
            string w = EffectiveWeather();   // "" while Cloud Nine / Air Lock is on the field
            if (w != "Sandstorm" && w != "Hail") return;

            foreach (var c in SpeedOrder(p1, p2))
            {
                if (!CanAct(c)) continue;
                var mon = c.currentMon;
                bool immune = w == "Sandstorm"
                    ? IsType(mon, "Rock") || IsType(mon, "Ground") || IsType(mon, "Steel") || Has(mon, "Sand Veil")
                    : IsType(mon, "Ice");
                if (immune) continue;

                int before = mon.CurrentHP;
                mon.CurrentHP = Math.Max(0, before - Math.Max(1, mon.MaxHP / 16));
                int dealt = before - mon.CurrentHP;
                if (dealt > 0)
                    Emit(BattleEventType.Damage, c, dealt,
                         text: w == "Sandstorm" ? $"{mon.Name} is buffeted by the sandstorm!" : $"{mon.Name} is pelted by hail!");
            }
        }

        private static bool IsType(Pkmon mon, string type) => mon.Type1 == type || mon.Type2 == type;

        /// <summary>Swaps the client's active Pokemon for party slot client.TargetIndex. Returns false if illegal.</summary>
        public static bool switchIn(PlyerClient client)
        {
            var party = client.currentTeam?.party;
            int slot = client.TargetIndex;
            if (party == null || slot < 0 || slot >= party.Length) return false;

            var incoming = party[slot];
            if (incoming == null || incoming.IsFainted || incoming == client.currentMon) return false;

            var passer = client.BatonPassing ? client.currentMon : null;
            var passed = passer?.V;
            var stages = passer == null ? null : StatTable.Select(s => s.Get(passer)).ToArray();
            int confusion = passer?.ConfuseTurns ?? 0, substitute = passer?.SubstituteHP ?? 0;

            // a fainted Pokemon already left the field (its Faint event played), so only recall a live one
            if (client.currentMon != null && !client.currentMon.IsFainted)
            {
                NaturalCure(client);
                Emit(BattleEventType.SwitchOut, client, text: $"{client.currentMon.Name} was withdrawn!");
            }

            LeaveField(client);
            ResetStages(client.currentMon);
            ClearVolatile(client.currentMon);   // stat stages are lost when a Pokemon leaves the field
            client.currentMon = incoming;
            client.currentMonFainted = false;
            EnterField(incoming);
            if (passed != null)
            {
                for (int i = 0; i < StatTable.Length; i++) StatTable[i].Set(incoming, stages![i]);
                incoming.ConfuseTurns = confusion;
                incoming.SubstituteHP = substitute;
                incoming.V = passed.Passed();
                client.BatonPassing = false;
            }
            Emit(BattleEventType.SwitchIn, client, text: $"{incoming.Name} was sent out!");
            //client.switchInPosition = new Point(100, 100); // TODO: Set actual position
            return true;
        }
        /// <summary>
        /// Replacement right after a faint: sends the chosen party member in immediately, outside of any turn,
        /// so nobody gets to move in between. Same follow-ups as a normal switch (hazards, abilities).
        /// </summary>
        public static bool ForcedSwitch(PlyerClient client, PlyerClient foe, Field currentField)
        {
            if (!switchIn(client)) return false;
            EntryHazards(client);
            if (client.currentMon.IsFainted) return true;
            AbilityCheck(client, foe, currentField);
            return true;
        }

        /// <summary>A client whose active Pokemon fainted but who still has Pokemon left, so a replacement is owed.</summary>
        public static bool NeedsReplacement(PlyerClient c) =>
            c != null && (c.currentMonFainted || c.BatonPassing) && !c.teamFainted;

        public static void switchOut(Field currentField)
        {

        }

        private static void ResetStages(Pkmon mon)
        {
            if (mon == null) return;
            mon.AtkStage = mon.DefStage = mon.SpAStage = mon.SpDStage = mon.EvasionStage = mon.AccuracyStage = mon.SpeedStage = 0;
        }

        // Gen III: category is decided by the move's TYPE, not per-move.
        private static readonly HashSet<string> PhysicalTypes = new()
    {
        "Normal", "Fighting", "Flying", "Poison", "Ground", "Rock", "Bug", "Ghost", "Steel"
    };

        public static bool IsPhysical(string moveType) => moveType == "???" || PhysicalTypes.Contains(moveType);   // "???" = Struggle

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

            // abilities that change a stat or the move's power
            bool statused = !string.IsNullOrEmpty(attacker.Status) || attacker.IsBurned;
            if (physical)
            {
                if (Has(attacker, "Huge Power") || Has(attacker, "Pure Power")) attackStat *= 2;
                if (HasItem(attacker, "Choice Band")) attackStat = attackStat * 3 / 2;
                if (Has(attacker, "Hustle")) attackStat = attackStat * 3 / 2;
                if (Has(attacker, "Guts") && statused) attackStat = attackStat * 3 / 2;
                if (Has(defender, "Marvel Scale") && (!string.IsNullOrEmpty(defender.Status) || defender.IsBurned))
                    defenseStat = defenseStat * 3 / 2;
            }
            else if (ctx.PlusMinusActive) attackStat = attackStat * 3 / 2;
            if (Has(defender, "Thick Fat") && move.Type is "Fire" or "Ice") attackStat /= 2;

            int basePower = Key(move) is "eruption" or "waterspout"
                ? Math.Max(1, move.Power * attacker.CurrentHP / Math.Max(1, attacker.MaxHP))
                : move.Power;
            int power = PinchBoost(attacker, move) ? basePower * 3 / 2 : basePower;

            // Explosion / Selfdestruct halve Defense in Gen III
            if (ctx.IsSelfDestructLike) defenseStat = Math.Max(1, defenseStat / 2);
            defenseStat = Math.Max(1, defenseStat);

            // --- Base damage (each division truncates) ---
            int level = attacker.Level;
            int levelFactor = (2 * level) / 5 + 2;                       // 22 at L50
            int damage = levelFactor * power * attackStat / defenseStat;
            damage /= 50;

            // --- Modifiers applied BEFORE the +2 ---
            if (attacker.IsBurned && physical && !Has(attacker, "Guts"))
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
