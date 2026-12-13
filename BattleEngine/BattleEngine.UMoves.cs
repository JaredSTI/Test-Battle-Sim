using Test.Pkms;

namespace Test
{
    public partial class BattleEngine
    {
        public static List<Move> MovePool { get; set; } = new();

        static readonly HashSet<string> FoeUtility = new()
        {
            "disable", "leechseed", "mimic", "attract", "encore", "taunt", "torment", "spite", "painsplit",
            "meanlook", "spiderweb", "block", "nightmare", "foresight", "odorsleuth", "lockon", "mindreader", "skillswap"
        };

        static readonly HashSet<string> Uncallable = new()
        {
            "metronome", "struggle", "sketch", "mimic", "counter", "mirrorcoat", "protect", "detect", "endure", "destinybond",
            "sleeptalk", "snatch", "followme", "helpinghand", "trick", "thief", "covet", "focuspunch", "assist", "mirrormove",
            "bide", "uproar"
        };

        static readonly HashSet<string> ChargingMoves = new()
        {
            "solarbeam", "skullbash", "skyattack", "razorwind", "fly", "dig", "dive", "bounce"
        };

        static readonly HashSet<string> Snatchable = new()
        {
            "recover", "softboiled", "milkdrink", "slackoff", "moonlight", "synthesis", "morningsun", "rest", "substitute",
            "reflect", "lightscreen", "safeguard", "mist", "focusenergy", "healbell", "aromatherapy", "refresh", "swallow",
            "stockpile", "ingrain", "charge", "wish", "conversion", "camouflage", "psychup", "recycle"
        };

        static readonly string[] AllTypes =
        {
            "Normal", "Fire", "Water", "Electric", "Grass", "Ice", "Fighting", "Poison", "Ground",
            "Flying", "Psychic", "Bug", "Rock", "Ghost", "Dragon", "Dark", "Steel"
        };

        // ---- move restrictions ----
        static string? Restriction(Pkmon m, Pkmon? foe, Move move)
        {
            if (Key(move) == "struggle") return null;
            if (m.V.Encore != null && move != m.V.Encore) return $"{m.Name} must do an encore!";
            if (move == m.V.Disabled) return $"{m.Name}'s {move.Name} is disabled!";
            if (m.V.TauntTurns > 0 && move.Category == "Status") return $"{m.Name} can't use {move.Name} after the taunt!";
            if (m.V.Tormented && move == m.V.LastMove) return $"{m.Name} can't use the same move twice due to the torment!";
            if (foe != null && foe.V.Imprison && foe.Moves.Any(x => Key(x) == Key(move))) return $"{m.Name} can't use the sealed {move.Name}!";
            return null;
        }

        public static bool CanSelect(PlyerClient who, PlyerClient foe, Move move)
        {
            string? reason = Restriction(who.currentMon, foe.currentMon, move);
            if (reason != null) Say(who, reason);
            return reason == null;
        }

        public static bool HasUsableMove(PlyerClient who, PlyerClient foe)
        {
            var m = who.currentMon;
            return m.Moves.Any(x => x.CurrentPP > 0 && (m.LockedMove == null || x == m.LockedMove)
                                    && Restriction(m, foe.currentMon, x) == null);
        }

        // ---- calling other moves ----
        static void CallMove(PlyerClient a, PlyerClient d, Field field, Move source)
        {
            var move = source.Copy();
            move.CurrentPP = move.PP;
            var previous = a.currentMove;
            a.currentMove = move;
            try { UseMove(a, d, field, move, false); }
            finally { a.currentMove = previous; }
        }

        static void CallRandom(PlyerClient a, PlyerClient d, Field field, IEnumerable<Move> pool)
        {
            var list = pool.ToList();
            if (list.Count == 0) Say(a, "But it failed!");
            else CallMove(a, d, field, list[Rng(a).Next(list.Count)]);
        }

        static bool Intercepted(PlyerClient a, PlyerClient d, Field field, Move move)
        {
            var other = d.currentMon;
            string k = Key(move);
            bool status = move.Category == "Status";

            if (other.V.MagicCoat && status && (move.hasStatusEffect || move.OppStages.Any(x => x != 0) || k is "leechseed" or "attract"))
            {
                other.V.MagicCoat = false;
                Say(d, $"{other.Name}'s Magic Coat bounced the {move.Name} back!");
                CallMove(d, a, field, move);
                return true;
            }

            bool selfBoost = status && move.SelfStages.Any(x => x > 0) && move.OppStages.All(x => x == 0);
            if (other.V.Snatch && (Snatchable.Contains(k) || selfBoost))
            {
                other.V.Snatch = false;
                Say(d, $"{other.Name} snatched {a.currentMon.Name}'s move!");
                CallMove(d, a, field, move);
                return true;
            }
            return false;
        }

        // ---- the moves themselves; true = handled ----
        static bool UtilityMove(PlyerClient a, PlyerClient d, Field field, Move move)
        {
            var m = a.currentMon;
            var t = d.currentMon;
            string k = Key(move);

            bool Done(string text) { Say(a, text); return true; }
            bool Fail() => Done("But it failed!");

            if (t.SubstituteHP > 0 && k is "leechseed" or "mimic" or "lockon" or "mindreader" or "painsplit" or "nightmare") return Fail();

            switch (k)
            {
                case "reflect":
                    if (a.ReflectTurns > 0) return Fail();
                    a.ReflectTurns = 5; a.ReflectUp = true;
                    return Done($"Reflect raised {m.Name}'s team's Defense!");
                case "lightscreen":
                    if (a.LightScreenTurns > 0) return Fail();
                    a.LightScreenTurns = 5; a.LightScreenUp = true;
                    return Done($"Light Screen raised {m.Name}'s team's Sp. Def!");
                case "safeguard":
                    if (a.SafeguardTurns > 0) return Fail();
                    a.SafeguardTurns = 5;
                    return Done($"{m.Name}'s team became cloaked in a mystical veil!");
                case "mist":
                    if (a.MistTurns > 0) return Fail();
                    a.MistTurns = 5;
                    return Done($"{m.Name}'s team became shrouded in mist!");
                case "wish":
                    if (a.WishTurns > 0) return Fail();
                    a.WishTurns = 2;
                    return Done($"{m.Name} made a wish!");
                case "charge":
                    a.ChargeActive = true; m.V.ChargeTurns = 2;
                    return Done($"{m.Name} began charging power!");
                case "focusenergy":
                    if (m.V.FocusEnergy) return Fail();
                    m.V.FocusEnergy = true;
                    return Done($"{m.Name} is getting pumped!");

                case "attract":
                    if (t.Attracted) return Fail();
                    if (Has(t, "Oblivious")) { ShowAbility(d); return Done($"{t.Name}'s Oblivious prevents infatuation!"); }
                    t.Attracted = true;
                    return Done($"{t.Name} fell in love!");
                case "leechseed":
                    if (t.V.Seeded || HasType(t, "Grass")) return Fail();
                    t.V.Seeded = true;
                    return Done($"{t.Name} was seeded!");
                case "nightmare":
                    if (t.Status != "Sleep" || t.V.Nightmare) return Fail();
                    t.V.Nightmare = true;
                    return Done($"{t.Name} began having a nightmare!");

                case "taunt":
                    if (t.V.TauntTurns > 0) return Fail();
                    t.V.TauntTurns = 2;
                    return Done($"{t.Name} fell for the taunt!");
                case "torment":
                    if (t.V.Tormented) return Fail();
                    t.V.Tormented = true;
                    return Done($"{t.Name} was subjected to torment!");
                case "encore":
                {
                    var last = t.V.LastMove;
                    if (t.V.Encore != null || last == null || last.CurrentPP <= 0 || !t.Moves.Contains(last)
                        || Key(last) is "encore" or "mimic" or "mirrormove" or "struggle") return Fail();
                    t.V.Encore = last; t.V.EncoreTurns = Rng(a).Next(3, 7);
                    return Done($"{t.Name} got an encore!");
                }
                case "disable":
                {
                    var last = t.V.LastMove;
                    if (t.V.Disabled != null || last == null || last.CurrentPP <= 0 || !t.Moves.Contains(last)) return Fail();
                    t.V.Disabled = last; t.V.DisableTurns = Rng(a).Next(2, 6);
                    return Done($"{t.Name}'s {last.Name} was disabled!");
                }
                case "imprison":
                    if (m.V.Imprison || !m.Moves.Any(x => t.Moves.Any(y => Key(x) == Key(y)))) return Fail();
                    m.V.Imprison = true;
                    return Done($"{m.Name} sealed the opponent's moves!");
                case "spite":
                {
                    var last = t.V.LastMove;
                    if (last == null || last.CurrentPP <= 0) return Fail();
                    int cut = Math.Min(last.CurrentPP, Rng(a).Next(2, 6));
                    last.CurrentPP -= cut;
                    return Done($"{t.Name}'s {last.Name} lost {cut} PP!");
                }

                case "meanlook" or "spiderweb" or "block":
                    if (t.V.Trapped) return Fail();
                    t.V.Trapped = true;
                    return Done($"{t.Name} can't escape now!");
                case "ingrain":
                    if (m.V.Ingrain) return Fail();
                    m.V.Ingrain = true;
                    return Done($"{m.Name} planted its roots!");

                case "destinybond":
                    m.V.DestinyBond = true;
                    return Done($"{m.Name} is trying to take its foe down with it!");
                case "grudge":
                    m.V.Grudge = true;
                    return Done($"{m.Name} wants its target to bear a grudge!");
                case "perishsong":
                    foreach (var side in sides)
                    {
                        var x = side.currentMon;
                        if (!CanAct(side) || x.V.PerishCount > 0) continue;
                        if (Has(x, "Soundproof")) { ShowAbility(side); continue; }
                        x.V.PerishCount = 4;
                    }
                    return Done("All Pokémon that heard the song will faint in three turns!");

                case "haze":
                    foreach (var side in sides) ResetStages(side.currentMon);
                    return Done("All stat changes were eliminated!");
                case "psychup":
                    for (int i = 0; i < StatTable.Length; i++) StatTable[i].Set(m, StatTable[i].Get(t));
                    return Done($"{m.Name} copied {t.Name}'s stat changes!");

                case "healbell" or "aromatherapy":
                    foreach (var x in a.currentTeam?.party ?? Array.Empty<Pkmon>())
                    {
                        if (x == null || (k == "healbell" && Has(x, "Soundproof"))) continue;
                        Cure(x);
                    }
                    return Done(k == "healbell" ? "A bell chimed!" : "A soothing aroma wafted through the area!");
                case "refresh":
                    if (m.Status is not ("Burn" or "Poison" or "Paralyze")) return Fail();
                    Cure(m);
                    return Done($"{m.Name}'s status returned to normal!");
                case "swallow":
                {
                    int n = m.StockpileCount;
                    if (n == 0 || m.CurrentHP >= m.MaxHP) return Fail();
                    m.StockpileCount = 0;
                    Apply(a, n >= 3 ? m.MaxHP : n == 2 ? m.MaxHP / 2 : m.MaxHP / 4, $"{m.Name} regained health!");
                    return true;
                }
                case "painsplit":
                {
                    int average = (m.CurrentHP + t.CurrentHP) / 2;
                    Apply(a, average - m.CurrentHP, "The battlers shared their pain!");
                    Apply(d, average - t.CurrentHP, "");
                    return true;
                }

                case "foresight" or "odorsleuth":
                    t.V.Identified = true;
                    return Done($"{m.Name} identified {t.Name}!");
                case "lockon" or "mindreader":
                    m.V.LockOnTurns = 2;
                    return Done($"{m.Name} took aim at {t.Name}!");
                case "mudsport":
                    if (m.V.MudSport) return Fail();
                    m.V.MudSport = true;
                    return Done("Electricity's power was weakened!");
                case "watersport":
                    if (m.V.WaterSport) return Fail();
                    m.V.WaterSport = true;
                    return Done("Fire's power was weakened!");

                case "magiccoat":
                    m.V.MagicCoat = true;
                    return Done($"{m.Name} shrouded itself with Magic Coat!");
                case "snatch":
                    m.V.Snatch = true;
                    return Done($"{m.Name} waits for a target to make a move!");

                case "metronome":
                    CallRandom(a, d, field, MovePool.Where(x => !Uncallable.Contains(Key(x))));
                    return true;
                case "assist":
                    CallRandom(a, d, field, (a.currentTeam?.party ?? Array.Empty<Pkmon>())
                        .Where(x => x != null && x != m).SelectMany(x => x.Moves).Where(x => !Uncallable.Contains(Key(x))));
                    return true;
                case "sleeptalk":
                    if (m.Status != "Sleep") return Fail();
                    CallRandom(a, d, field, m.Moves.Where(x => Key(x) != "sleeptalk" && !Uncallable.Contains(Key(x)) && !ChargingMoves.Contains(Key(x))));
                    return true;
                case "mirrormove":
                {
                    var last = t.V.LastMove;
                    if (last == null || Uncallable.Contains(Key(last))) return Fail();
                    CallMove(a, d, field, last);
                    return true;
                }
                case "naturepower":
                    CallRandom(a, d, field, MovePool.Where(x => Key(x) == "swift"));
                    return true;

                case "mimic" or "sketch":
                {
                    var last = t.V.LastMove;
                    int slot = m.Moves.FindIndex(x => Key(x) == k);
                    if (slot < 0 || last == null || Key(last) is "struggle" or "sketch" or "mimic" or "metronome" or "transform"
                        || m.Moves.Any(x => Key(x) == Key(last))) return Fail();
                    var original = m.Moves[slot];
                    var copy = last.Copy();
                    if (k == "mimic")
                    {
                        copy.PP = copy.CurrentPP = 5;
                        var earlier = m.V.Restore;
                        m.V.Restore = () => { m.Moves[slot] = original; earlier?.Invoke(); };
                    }
                    else copy.CurrentPP = copy.PP;
                    m.Moves[slot] = copy;
                    m.LockedMove = null;
                    return Done($"{m.Name} learned {copy.Name}!");
                }
                case "transform":
                    if (m.V.SpriteId != 0 || t.SubstituteHP > 0) return Fail();
                    Transform(m, t);
                    return Done($"{m.Name} transformed into {t.Name}!");

                case "conversion":
                {
                    var types = m.Moves.Select(x => x.Type).Where(x => AllTypes.Contains(x) && !HasType(m, x)).Distinct().ToList();
                    if (types.Count == 0) return Fail();
                    return Done(ChangeType(m, types[Rng(a).Next(types.Count)]));
                }
                case "conversion2":
                {
                    string hit = m.V.LastHitType;
                    var types = hit == "" ? new List<string>() : AllTypes.Where(x => TypeMultiplierTenths(hit, x) < 10 && !HasType(m, x)).ToList();
                    if (types.Count == 0) return Fail();
                    return Done(ChangeType(m, types[Rng(a).Next(types.Count)]));
                }
                case "camouflage":
                    if (HasType(m, "Normal")) return Fail();
                    return Done(ChangeType(m, "Normal"));

                case "roleplay":
                    if (string.IsNullOrEmpty(t.Ability) || Has(t, "Wonder Guard")) return Fail();
                    m.Ability = t.Ability;
                    return Done($"{m.Name} copied {t.Name}'s {t.Ability}!");
                case "skillswap":
                    if (Has(m, "Wonder Guard") || Has(t, "Wonder Guard")) return Fail();
                    (m.Ability, t.Ability) = (t.Ability, m.Ability);
                    return Done($"{m.Name} swapped abilities with its target!");

                case "batonpass":
                    if (!(a.currentTeam?.party.Any(x => x != null && x != m && !x.IsFainted) ?? false)) return Fail();
                    a.BatonPassing = true;
                    return true;

                case "splash": return Done("But nothing happened!");
                case "teleport" or "followme" or "helpinghand": return Fail();
            }
            return false;
        }

        static void Cure(Pkmon m)
        {
            m.Status = "";
            m.IsBurned = m.BadlyPoisoned = false;
            m.SleepTurns = m.ToxicCounter = 0;
        }

        static string ChangeType(Pkmon m, string type)
        {
            m.Type1 = type;
            m.Type2 = "";
            return $"{m.Name} became the {type} type!";
        }

        static void Transform(Pkmon m, Pkmon t)
        {
            var old = (m.Atk, m.Def, m.SpA, m.SpD, m.Speed, m.Moves);
            var earlier = m.V.Restore;
            m.V.Restore = () =>
            {
                (m.Atk, m.Def, m.SpA, m.SpD, m.Speed, m.Moves) = old;
                earlier?.Invoke();
            };

            (m.Atk, m.Def, m.SpA, m.SpD, m.Speed) = (t.Atk, t.Def, t.SpA, t.SpD, t.Speed);
            (m.Type1, m.Type2, m.Ability) = (t.Type1, t.Type2, t.Ability);
            for (int i = 0; i < StatTable.Length; i++) StatTable[i].Set(m, StatTable[i].Get(t));
            m.Moves = t.Moves.Select(x =>
            {
                var copy = x.Copy();
                copy.PP = copy.CurrentPP = Math.Min(5, x.PP);
                return copy;
            }).ToList();
            m.LockedMove = null;
            m.V.SpriteId = t.V.SpriteId != 0 ? t.V.SpriteId : t.id;
        }

        static int Endured(PlyerClient d, int damage)
        {
            var t = d.currentMon;
            if (!t.V.Enduring || damage < t.CurrentHP) return damage;
            Say(d, $"{t.Name} endured the hit!");
            return t.CurrentHP - 1;
        }

        static void AfterFaintEffects(PlyerClient a, Pkmon user, Pkmon target, Move move)
        {
            if (!target.IsFainted || user.IsFainted) return;
            if (target.V.Grudge)
            {
                move.CurrentPP = 0;
                Say(a, $"{user.Name}'s {move.Name} lost all its PP due to the grudge!");
            }
            if (target.V.DestinyBond && a.currentMon == user)
                Hurt(a, user.CurrentHP, $"{target.Name} took its attacker down with it!");
        }

        static void UtilityEndOfTurn(PlyerClient c)
        {
            if (c.ReflectTurns > 0 && --c.ReflectTurns == 0) { c.ReflectUp = false; Say(c, "Reflect wore off!"); }
            if (c.LightScreenTurns > 0 && --c.LightScreenTurns == 0) { c.LightScreenUp = false; Say(c, "Light Screen wore off!"); }
            if (c.SafeguardTurns > 0 && --c.SafeguardTurns == 0) Say(c, "Safeguard wore off!");
            if (c.MistTurns > 0 && --c.MistTurns == 0) Say(c, "The mist wore off!");
            bool wishDue = c.WishTurns > 0 && --c.WishTurns == 0;

            if (!CanAct(c)) return;
            var m = c.currentMon;
            var v = m.V;

            if (wishDue && m.CurrentHP < m.MaxHP) Apply(c, m.MaxHP / 2, $"{m.Name}'s wish came true!");
            if (v.Ingrain && m.CurrentHP < m.MaxHP) Apply(c, Math.Max(1, m.MaxHP / 16), $"{m.Name} absorbed nutrients with its roots!");

            var foe = sides.FirstOrDefault(x => x != c);
            if (v.Seeded && foe != null && CanAct(foe))
            {
                int drain = Math.Min(m.CurrentHP, Math.Max(1, m.MaxHP / 8));
                Hurt(c, drain, $"{m.Name}'s health is sapped by Leech Seed!");
                if (Has(m, "Liquid Ooze")) { ShowAbility(c); Hurt(foe, drain, $"{foe.currentMon.Name} sucked up the liquid ooze!"); }
                else Apply(foe, drain, "");
                if (m.IsFainted) return;
            }

            if (m.Status != "Sleep") v.Nightmare = false;
            if (v.Nightmare) Hurt(c, m.MaxHP / 4, $"{m.Name} is locked in a nightmare!");
            if (m.IsFainted) return;

            if (v.ChargeTurns > 0 && --v.ChargeTurns == 0) c.ChargeActive = false;
            if (v.LockOnTurns > 0) v.LockOnTurns--;
            if (v.TauntTurns > 0) v.TauntTurns--;
            if (v.Disabled != null && --v.DisableTurns <= 0) { Say(c, $"{m.Name} is no longer disabled!"); v.Disabled = null; }
            if (v.Encore != null && (--v.EncoreTurns <= 0 || v.Encore.CurrentPP <= 0)) { Say(c, $"{m.Name}'s encore ended!"); v.Encore = null; }
            if (v.PerishCount > 0)
            {
                v.PerishCount--;
                Say(c, $"{m.Name}'s perish count fell to {v.PerishCount}!");
                if (v.PerishCount == 0) Hurt(c, m.CurrentHP, "");
            }
        }
    }
}
