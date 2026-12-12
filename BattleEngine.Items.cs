using Test.Pkms;

namespace Test
{
    // Gen III held items
    public partial class BattleEngine
    {
        static bool HasItem(Pkmon m, string item) =>
            string.Equals(m.Item, item, StringComparison.OrdinalIgnoreCase);

        static void ItemEvent(PlyerClient c, string anim, string text) =>
            Emit(BattleEventType.Item, c, text: text, source: anim);

        static void EndOfTurnItems(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            if (HasItem(m, "Leftovers") && m.CurrentHP < m.MaxHP)
            {
                m.CurrentHP = Math.Min(m.MaxHP, m.CurrentHP + Math.Max(1, m.MaxHP / 16));
                ItemEvent(c, "Leftovers", $"{m.Name} restored a little HP using its Leftovers!");
            }
            CheckBerries(c);
        }

        static void CheckBerries(PlyerClient c)
        {
            CureBerry(c);
            PinchBerry(c);
        }

        static void CureBerry(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            bool lum = HasItem(m, "Lum Berry") && (m.Status != "" || m.IsBurned || m.ConfuseTurns > 0);
            bool chesto = HasItem(m, "Chesto Berry") && m.Status == "Sleep";
            if (!lum && !chesto) return;

            string berry = m.Item;
            Consume(m);
            m.Status = "";
            m.IsBurned = m.BadlyPoisoned = false;
            m.SleepTurns = m.ToxicCounter = 0;
            if (lum) m.ConfuseTurns = 0;
            ItemEvent(c, "Eat", $"{m.Name}'s {berry} cured it!");
        }

        static void PinchBerry(PlyerClient c)
        {
            if (!CanAct(c)) return;
            var m = c.currentMon;
            if (m.CurrentHP > m.MaxHP / 4) return;

            // StatTable index
            int stat = HasItem(m, "Liechi Berry") ? 0 : HasItem(m, "Petaya Berry") ? 2 : HasItem(m, "Salac Berry") ? 4 : -1;
            if (stat < 0 || StatTable[stat].Get(m) >= 6) return;

            ItemEvent(c, "Eat", $"{m.Name} ate its {m.Item}!");
            Consume(m);
            var deltas = new int[StatTable.Length];
            deltas[stat] = 1;
            ApplyStages(c, deltas);
        }

        static void Consume(Pkmon m)
        {
            m.UsedItem = m.Item;
            SetItem(m, "");
        }

        static void SetItem(Pkmon m, string item)
        {
            m.Item = item;
            m.LockedMove = null;
        }

        static bool StickyHold(PlyerClient d)
        {
            var t = d.currentMon;
            if (!Has(t, "Sticky Hold")) return false;
            ShowAbility(d);
            Say(d, $"{t.Name}'s Sticky Hold made it ineffective!");
            return true;
        }

        // Knock Off and Thief, after a hit that got past any substitute
        static void ItemMoves(PlyerClient a, PlyerClient d, Move move)
        {
            var user = a.currentMon;
            var t = d.currentMon;
            if (t.Item == "") return;

            if (Key(move) == "knockoff" && !t.IsFainted && !StickyHold(d))
            {
                ItemEvent(d, "KnockOff", $"{user.Name} knocked off {t.Name}'s {t.Item}!");
                SetItem(t, "");
                t.ItemKnockedOff = true;
            }
            else if (Key(move) == "thief" && user.Item == "" && !user.ItemKnockedOff && !StickyHold(d))
            {
                Say(a, $"{user.Name} stole {t.Name}'s {t.Item}!");
                SetItem(user, t.Item);
                SetItem(t, "");
            }
        }

        static void Trick(PlyerClient a, PlyerClient d)
        {
            var user = a.currentMon;
            var t = d.currentMon;
            if ((user.Item == "" && t.Item == "") || user.ItemKnockedOff || t.ItemKnockedOff)
            {
                Say(a, "But it failed!");
                return;
            }
            if (StickyHold(d)) return;

            string mine = user.Item, theirs = t.Item;
            SetItem(user, theirs);
            SetItem(t, mine);
            Say(a, $"{user.Name} switched items with its target!");
            if (theirs != "") Say(a, $"{user.Name} obtained {theirs}!");
            if (mine != "") Say(d, $"{t.Name} obtained {mine}!");
        }

        static void Recycle(PlyerClient a)
        {
            var m = a.currentMon;
            if (m.Item != "" || m.UsedItem == "") { Say(a, "But it failed!"); return; }
            SetItem(m, m.UsedItem);
            m.UsedItem = "";
            Say(a, $"{m.Name} found one {m.Item}!");
        }
    }
}
