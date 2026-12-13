using System;
using System.Collections.Generic;
using System.Linq;
using Test.Pkms;

namespace Test
{
    // Gen III abilities. The hooks that call into this file are in BattleEngine.cs.
    // Every ability that does something calls ShowAbility, which makes both windows slide in "<name>'s <ability>".
    //
    // No effect in a Gen III single battle (or in this game), so nothing to run:
    //   Illuminate, Pickup, Run Away, Stench  - only matter outside battle / against wild Pokémon
    //   Lightning Rod                         - only redirects moves in double battles
    public partial class BattleEngine
    {
        static PlyerClient[] sides = Array.Empty<PlyerClient>();   // the two players of the running battle
        static Field? battleField;

        static bool Has(Pkmon? m, string ability) =>
            string.Equals(m?.Ability?.Trim(), ability, StringComparison.OrdinalIgnoreCase);

        static void ShowAbility(PlyerClient c) =>
            Emit(BattleEventType.Ability, c, text: $"{c.currentMon.Name}'s {c.currentMon.Ability}");

        static int SereneGrace(PlyerClient c) => Has(c.currentMon, "Serene Grace") ? 2 : 1;

        // ---- weather as the battle feels it ----
        static string EffectiveWeather()
        {
            if (battleField == null || !battleField.isWeather) return "";
            if (sides.Any(c => CanAct(c) && (Has(c.currentMon, "Cloud Nine") || Has(c.currentMon, "Air Lock")))) return "";
            return battleField.Weather ?? "";
        }

        static bool WeatherSpeedBoost(Pkmon m) =>
            (Has(m, "Swift Swim") && EffectiveWeather() == "Rain") || (Has(m, "Chlorophyll") && EffectiveWeather() == "Sun");

        static void AnnounceWeatherAbility(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            string w = EffectiveWeather();
            bool active = WeatherSpeedBoost(m) || (Has(m, "Sand Veil") && w == "Sandstorm");
            if (active && m.AnnouncedWeather != w) ShowAbility(c);
            m.AnnouncedWeather = active ? w : "";
        }

        // Castform's type follows the weather
        static void RefreshForecast()
        {
            foreach (var c in sides)
            {
                if (!CanAct(c) || !Has(c.currentMon, "Forecast")) continue;
                var m = c.currentMon;
                string type = EffectiveWeather() switch { "Sun" => "Fire", "Rain" => "Water", "Hail" => "Ice", _ => "Normal" };
                if (m.Type1 == type) continue;
                m.Type1 = type;
                m.Type2 = "";
                ShowAbility(c);
                Say(c, $"{m.Name} transformed into the {type} type!");
            }
        }

        // ---- entering and leaving the field ----
        static void EnterField(Pkmon m)
        {
            m.BaseAbility ??= m.Ability;
            m.BaseType1 ??= m.Type1;
            m.BaseType2 ??= m.Type2;
            m.JustSwitched = true;
            m.Loafing = m.Flinched = m.MovedThisTurn = m.Attracted = false;
            m.AnnouncedWeather = "";
        }

        static void LeaveField(PlyerClient c)
        {
            var m = c.currentMon;
            if (m != null)
            {
                m.Ability = m.BaseAbility ?? m.Ability;
                m.Type1 = m.BaseType1 ?? m.Type1;
                m.Type2 = m.BaseType2 ?? m.Type2;
                m.Attracted = false;
                m.V.Restore?.Invoke();
                m.V.Restore = null;
            }
            c.FlashFireActive = c.ChargeActive = false;
            // infatuation ends when the one it was aimed at leaves
            foreach (var other in sides)
                if (other != c && other.currentMon != null)
                {
                    other.currentMon.Attracted = false;
                    if (!c.BatonPassing) other.currentMon.V.Trapped = false;
                }
        }

        static void NaturalCure(PlyerClient c)
        {
            var m = c.currentMon;
            if (!Has(m, "Natural Cure") || (string.IsNullOrEmpty(m.Status) && !m.IsBurned)) return;
            ShowAbility(c);
            m.Status = ""; m.IsBurned = m.BadlyPoisoned = false;
        }

        /// <summary>Abilities that act when their Pokémon enters the field.</summary>
        public static void AbilityCheck(PlyerClient switchedIn, PlyerClient foe, Field currentField)
        {
            if (!CanAct(switchedIn)) return;
            battleField = currentField;
            var mon = switchedIn.currentMon;

            // Gen III: a traced entry ability (Intimidate, Drizzle ...) does not fire, so Trace returns before them
            if (Has(mon, "Trace") && CanAct(foe) && !string.IsNullOrEmpty(foe.currentMon.Ability))
            {
                ShowAbility(switchedIn);
                mon.Ability = foe.currentMon.Ability;
                Say(switchedIn, $"{mon.Name} traced {foe.currentMon.Name}'s {mon.Ability}!");
                AnnounceWeatherAbility(switchedIn);
                RefreshForecast();
                return;
            }

            string? weather = WeatherFromAbility(mon.Ability);
            if (weather != null && !(currentField.isWeather && currentField.Weather == weather))
            {
                ShowAbility(switchedIn);
                string text = weather switch
                {
                    "Rain" => $"{mon.Name}'s Drizzle made it rain!",
                    "Sun" => $"{mon.Name}'s Drought intensified the sun's rays!",
                    _ => $"{mon.Name}'s Sand Stream whipped up a sandstorm!"
                };
                SetWeather(currentField, weather, switchedIn, text);
            }
            else if (Has(mon, "Intimidate") && CanAct(foe))
            {
                ShowAbility(switchedIn);
                if (foe.currentMon.SubstituteHP > 0) Say(switchedIn, "But it failed!");
                else ApplyStages(foe, new[] { -1, 0, 0, 0, 0, 0, 0 }, fromFoe: true);
            }
            else if (Has(mon, "Pressure"))
            {
                ShowAbility(switchedIn);
                Say(switchedIn, $"{mon.Name} is exerting its Pressure!");
            }
            else if ((Has(mon, "Cloud Nine") || Has(mon, "Air Lock")) && currentField.isWeather)
            {
                ShowAbility(switchedIn);
                Say(switchedIn, "The effects of the weather disappeared.");
            }
            else if (Has(mon, "Huge Power") || Has(mon, "Pure Power") || Has(mon, "Hustle") || Has(mon, "Compound Eyes"))
                ShowAbility(switchedIn);   // always on: announce it once as it comes in

            AnnounceWeatherAbility(switchedIn);
            RefreshForecast();
        }

        // ---- trapping: Shadow Tag, Arena Trap, Magnet Pull ----
        /// <summary>True (and queues the popup) when the foe's ability stops this player from switching.</summary>
        public static bool CheckTrapped(PlyerClient who, PlyerClient foe)
        {
            if (!CanAct(who) || !CanAct(foe)) return false;
            var me = who.currentMon;
            var other = foe.currentMon;
            if (me.V.Trapped || me.V.Ingrain) { Say(who, $"{me.Name} can't escape!"); return true; }
            bool trapped = Has(other, "Shadow Tag")
                || (Has(other, "Arena Trap") && !HasType(me, "Flying") && !Has(me, "Levitate"))
                || (Has(other, "Magnet Pull") && HasType(me, "Steel"));
            if (!trapped) return false;
            ShowAbility(foe);
            Say(who, $"{me.Name} can't escape!");
            return true;
        }

        // ---- status and stat protection ----
        static bool AbilityPreventsStatus(Pkmon m, string status) => status switch
        {
            "Poison" => Has(m, "Immunity"),
            "Paralyze" => Has(m, "Limber"),
            "Sleep" => Has(m, "Insomnia") || Has(m, "Vital Spirit"),
            "Burn" => Has(m, "Water Veil"),
            "Freeze" => Has(m, "Magma Armor"),
            _ => false
        };

        static string StatusNoun(string status) => status switch
        {
            "Poison" => "poisoning",
            "Paralyze" => "paralysis",
            "Sleep" => "sleep",
            "Burn" => "burns",
            _ => "freezing"
        };

        // deltas are in StatTable order: Atk, Def, SpA, SpD, Speed, Evasion, Accuracy
        static int[] BlockStatDrops(PlyerClient target, int[] deltas)
        {
            var m = target.currentMon;
            bool all = Has(m, "Clear Body") || Has(m, "White Smoke");
            var result = (int[])deltas.Clone();
            if (target.MistTurns > 0 && result.Any(x => x < 0))
            {
                Say(target, $"{m.Name} is protected by the mist!");
                return result.Select(x => Math.Max(0, x)).ToArray();
            }
            bool blocked = false;
            for (int i = 0; i < result.Length; i++)
            {
                if (result[i] >= 0) continue;
                if (all || (i == 0 && Has(m, "Hyper Cutter")) || (i == 6 && Has(m, "Keen Eye"))) { result[i] = 0; blocked = true; }
            }
            if (blocked)
            {
                ShowAbility(target);
                Say(target, $"{m.Name}'s {m.Ability} prevents stat loss!");
            }
            return result;
        }

        // ---- moves that an ability stops outright (checked before accuracy) ----
        static readonly HashSet<string> SoundMoves = new()
        {
            "growl", "roar", "sing", "supersonic", "screech", "snore", "uproar", "metalsound", "grasswhistle", "hypervoice"
        };

        static bool BlockedByAbility(PlyerClient a, PlyerClient d, Move move)
        {
            var t = d.currentMon;
            string type = move.Type;
            bool damaging = move.Power > 0;

            if (Has(t, "Soundproof") && SoundMoves.Contains(Key(move)))
            {
                ShowAbility(d);
                Say(d, $"{t.Name}'s Soundproof blocks {move.Name}!");
                return true;
            }
            if (damaging && type == "Ground" && Has(t, "Levitate"))
            {
                ShowAbility(d);
                Say(d, $"{t.Name} makes Ground moves miss with Levitate!");
                return true;
            }
            if (type == "Electric" && Has(t, "Volt Absorb") && Key(move) != "thunderwave") { Absorb(d); return true; }   // Gen III: Thunder Wave gets through
            if (type == "Water" && Has(t, "Water Absorb")) { Absorb(d); return true; }
            if (type == "Fire" && Has(t, "Flash Fire") && t.Status != "Freeze"
                && !(Key(move) == "willowisp" && (HasType(t, "Fire") || t.Status != "" || t.SubstituteHP > 0)))
            {
                ShowAbility(d);
                Say(d, d.FlashFireActive ? $"It doesn't affect {t.Name}..." : $"{t.Name}'s Fire moves were powered up!");
                d.FlashFireActive = true;
                return true;
            }
            if (damaging && type != "???" && Has(t, "Wonder Guard") && GetTypeEffectiveness(type, t.Type1, t.Type2) <= 10)
            {
                ShowAbility(d);
                Say(d, $"Wonder Guard protected {t.Name}!");
                return true;
            }
            return false;
        }

        static void Absorb(PlyerClient d)
        {
            var t = d.currentMon;
            ShowAbility(d);
            if (t.CurrentHP >= t.MaxHP) Say(d, $"It doesn't affect {t.Name}...");
            else Apply(d, Math.Max(1, t.MaxHP / 4), $"{t.Name} restored HP using its {t.Ability}!");
        }

        static PlyerClient? DampHolder(PlyerClient a, PlyerClient d) =>
            Has(d.currentMon, "Damp") ? d : Has(a.currentMon, "Damp") ? a : null;

        // ---- damage modifiers ----
        static bool PinchBoost(Pkmon m, Move move) =>
            m.CurrentHP <= m.MaxHP / 3 &&
            ((Has(m, "Overgrow") && move.Type == "Grass") || (Has(m, "Blaze") && move.Type == "Fire") ||
             (Has(m, "Torrent") && move.Type == "Water") || (Has(m, "Swarm") && move.Type == "Bug"));

        // Gen III: the partner may be on either side of the field, so this works in singles
        static bool PlusMinusPartner(Pkmon m)
        {
            string? partner = Has(m, "Plus") ? "Minus" : Has(m, "Minus") ? "Plus" : null;
            return partner != null && sides.Any(c => CanAct(c) && Has(c.currentMon, partner));
        }

        static void AnnounceDamageAbilities(PlyerClient a, PlyerClient d, Move move, DamageContext ctx)
        {
            var user = a.currentMon;
            var target = d.currentMon;
            bool physical = IsPhysical(move.Type);

            if (PinchBoost(user, move)
                || (physical && Has(user, "Guts") && (user.Status != "" || user.IsBurned))
                || (!physical && ctx.PlusMinusActive)
                || (ctx.FlashFireActive && move.Type == "Fire"))
                ShowAbility(a);

            if ((Has(target, "Thick Fat") && move.Type is "Fire" or "Ice")
                || (physical && Has(target, "Marvel Scale") && (target.Status != "" || target.IsBurned)))
                ShowAbility(d);
        }

        // ---- after a hit ----
        // moves that make contact in Gen III
        static readonly HashSet<string> ContactMoves = new()
        {
            "pound", "karatechop", "doubleslap", "cometpunch", "megapunch", "firepunch", "icepunch",
            "thunderpunch", "scratch", "visegrip", "guillotine", "cut", "wingattack", "bind", "slam",
            "vinewhip", "stomp", "doublekick", "megakick", "jumpkick", "rollingkick", "headbutt",
            "hornattack", "furyattack", "horndrill", "tackle", "bodyslam", "wrap", "takedown", "thrash",
            "doubleedge", "bite", "peck", "drillpeck", "submission", "lowkick", "counter", "seismictoss",
            "strength", "petaldance", "quickattack", "rage", "bide", "lick", "waterfall", "clamp",
            "skullbash", "constrict", "highjumpkick", "leechlife", "dizzypunch", "crabhammer", "furyswipes",
            "hyperfang", "superfang", "slash", "triplekick", "thief", "flamewheel", "flail", "reversal",
            "machpunch", "outrage", "rollout", "falseswipe", "spark", "furycutter", "steelwing", "return",
            "frustration", "dynamicpunch", "megahorn", "pursuit", "rapidspin", "irontail", "metalclaw",
            "vitalthrow", "crosschop", "crunch", "extremespeed", "ancientpower", "rocksmash", "facade",
            "smellingsalts", "superpower", "revenge", "brickbreak", "knockoff", "endeavor", "armthrust",
            "blazekick", "iceball", "needlearm", "poisonfang", "crushclaw", "meteormash", "astonish",
            "overheat", "shadowpunch", "skyuppercut", "aerialace", "dragonclaw", "poisontail", "volttackle",
            "leafblade",
        };

        static void OnHitAbilities(PlyerClient a, PlyerClient d, Move move)
        {
            var target = d.currentMon;

            // Color Change: becomes the type of the move that hit it
            if (Has(target, "Color Change") && !target.IsFainted && move.Type != "???" && !HasType(target, move.Type))
            {
                target.Type1 = move.Type;
                target.Type2 = "";
                ShowAbility(d);
                Say(d, $"{target.Name} became the {move.Type} type!");
            }

            // everything below needs contact; these still work if the hit knocked the holder out
            if (!CanAct(a) || !ContactMoves.Contains(Key(move))) return;
            var user = a.currentMon;

            if (Has(target, "Rough Skin"))
            {
                ShowAbility(d);
                Hurt(a, user.MaxHP / 16, $"{user.Name} was hurt by Rough Skin!");
            }
            else if (Has(target, "Static")) ContactStatus(a, d, "Paralyze", 100 / 3.0);
            else if (Has(target, "Flame Body")) ContactStatus(a, d, "Burn", 100 / 3.0);
            else if (Has(target, "Poison Point")) ContactStatus(a, d, "Poison", 100 / 3.0);
            else if (Has(target, "Effect Spore"))   // 10% in total, split between three statuses
            {
                string status = Rng(a).Next(3) switch { 0 => "Sleep", 1 => "Paralyze", _ => "Poison" };
                ContactStatus(a, d, status, 10);
            }
            else if (Has(target, "Cute Charm") && !user.Attracted && Rng(a).Next(3) == 0)
            {
                // no genders in this game, so it can infatuate anyone
                ShowAbility(d);
                if (Has(user, "Oblivious")) { ShowAbility(a); Say(a, $"{user.Name}'s Oblivious prevents infatuation!"); }
                else { user.Attracted = true; Say(a, $"{user.Name} fell in love!"); }
            }
        }

        static void ContactStatus(PlyerClient attacker, PlyerClient holder, string status, double percent)
        {
            if (!CanTakeStatus(attacker.currentMon, status) || Rng(attacker).NextDouble() * 100 >= percent) return;
            ShowAbility(holder);
            Inflict(attacker, status, false, holder, announceFail: false);
        }

        // ---- flinching (what Inner Focus protects against) ----
        static readonly Dictionary<string, int> FlinchChance = new()
        {
            ["bite"] = 30,
            ["headbutt"] = 30,
            ["rockslide"] = 30,
            ["stomp"] = 30,
            ["astonish"] = 30,
            ["needlearm"] = 30,
            ["rollingkick"] = 30,
            ["snore"] = 30,
            ["skyattack"] = 30,
            ["twister"] = 20,
            ["extrasensory"] = 10,
            ["boneclub"] = 10,
            ["hyperfang"] = 10,
        };

        static void TryFlinch(PlyerClient a, PlyerClient d, Move move)
        {
            var t = d.currentMon;
            if (t.IsFainted || t.MovedThisTurn || !FlinchChance.TryGetValue(Key(move), out int chance)) return;
            if (Has(t, "Shield Dust") || Rng(a).Next(100) >= chance * SereneGrace(a)) return;
            if (Has(t, "Inner Focus")) { ShowAbility(d); return; }
            t.Flinched = true;
        }

        // ---- moves that Suction Cups and Sturdy exist to stop ----
        static void DragOut(PlyerClient a, PlyerClient d, Field field, Move move)
        {
            var t = d.currentMon;
            if (Key(move) == "roar" && BlockedByAbility(a, d, move)) return;
            if (t.V.Ingrain) { Say(d, $"{t.Name} is anchored by its roots!"); return; }
            if (Has(t, "Suction Cups")) { ShowAbility(d); Say(d, $"{t.Name} anchors itself with Suction Cups!"); return; }

            var party = d.currentTeam?.party;
            var reserves = party == null
                ? new List<int>()
                : Enumerable.Range(0, party.Length)
                    .Where(i => party[i] != null && !party[i].IsFainted && party[i] != t).ToList();
            if (reserves.Count == 0) { Say(a, "But it failed!"); return; }

            d.TargetIndex = reserves[Rng(a).Next(reserves.Count)];
            if (!switchIn(d)) return;
            Say(d, $"{d.currentMon.Name} was dragged out!");
            EntryHazards(d);
            if (d.currentMon.IsFainted) return;
            AbilityCheck(d, a, field);
        }

        static bool IsOneHitKO(Move move) => Key(move) is "guillotine" or "horndrill" or "fissure" or "sheercold";

        static void OneHitKO(PlyerClient a, PlyerClient d, Move move)
        {
            var user = a.currentMon;
            var t = d.currentMon;
            if (t.Protected) { Say(d, $"{t.Name} protected itself!"); return; }

            int eff = GetTypeEffectiveness(move.Type, t.Type1, t.Type2);
            if (eff == 0) { Say(d, $"It doesn't affect {t.Name}..."); return; }
            if (move.Type == "Ground" && Has(t, "Levitate")) { ShowAbility(d); Say(d, $"It doesn't affect {t.Name}..."); return; }
            if (Has(t, "Wonder Guard") && eff <= 10) { ShowAbility(d); Say(d, $"Wonder Guard protected {t.Name}!"); return; }
            if (Has(t, "Sturdy")) { ShowAbility(d); Say(d, $"{t.Name} Sturdy!"); return; }
            if (user.Level < t.Level) { Say(a, "But it failed!"); return; }
            if (user.V.LockOnTurns == 0 && Rng(a).Next(100) >= 30 + user.Level - t.Level)
            {
                MarkMissed();
                Say(a, $"{user.Name}'s attack missed!");
                return;
            }

            if (t.SubstituteHP > 0) { t.SubstituteHP = 0; Say(d, $"{t.Name}'s substitute faded!"); return; }
            int dealt = Endured(d, t.CurrentHP);
            t.CurrentHP -= dealt;
            Emit(BattleEventType.Damage, d, dealt, text: "OHKO!", heavy: true);
        }

        // the last "used X!" event plays its miss animation
        static void MarkMissed()
        {
            var used = pendingEvents.FindLast(e => e.Type == BattleEventType.MoveUsed && e.Move.Length > 0);
            if (used != null) used.Missed = true;
        }

        // ---- end of turn ----
        static void EndOfTurnHealing(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            if (Has(m, "Rain Dish") && EffectiveWeather() == "Rain" && m.CurrentHP < m.MaxHP)
            {
                ShowAbility(c);
                Apply(c, Math.Max(1, m.MaxHP / 16), $"{m.Name} was healed by Rain Dish!");
            }
            if (Has(m, "Shed Skin") && (m.Status != "" || m.IsBurned) && Rng(c).Next(3) == 0)
            {
                ShowAbility(c);
                m.Status = ""; m.IsBurned = m.BadlyPoisoned = false;
                Say(c, $"{m.Name} shed its skin and was cured!");
            }
        }

        static void EndOfTurnBoosts(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            m.Flinched = false;
            if (m.JustSwitched) return;   // neither of these ticks on the turn it switched in
            if (Has(m, "Speed Boost") && m.SpeedStage < 6)
            {
                ShowAbility(c);
                ApplyStages(c, new[] { 0, 0, 0, 0, 1, 0, 0 });
            }
            m.Loafing = Has(m, "Truant") && !m.Loafing;
        }
    }
}
