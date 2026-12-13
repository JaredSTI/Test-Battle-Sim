using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;
using Test.Pkms;

namespace Test
{
    // JSON settings for everything we send. IncludeFields is needed for SetData (it uses public fields).
    // NOT indented: the network protocol is one message per line, so a message must never contain a line break.
    public static class Wire
    {
        public static readonly JsonSerializerOptions Opts = new() { IncludeFields = true };
    }

    // Plain data sent over the network. Don't send Pkmon / PlyerClient directly: their constructors and
    // fields don't round-trip through System.Text.Json. This class does.
    public class MonView
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Level { get; set; }
        public string Type1 { get; set; } = "";
        public string Type2 { get; set; } = "";
        public int CurrentHP { get; set; }
        public int MaxHP { get; set; }
        public bool IsBurned { get; set; }
        public bool HasSubstitute { get; set; }
        public List<string> Moves { get; set; } = new();   // move names in slot order: the action buttons use these
        public List<string> MoveTypes { get; set; } = new();   // move types in the same slot order: the buttons are colored by these
        public List<int> PP { get; set; } = new();         // PP left, same slot order
        public List<int> MaxPP { get; set; } = new();
        public int LockedSlot { get; set; } = -1;
        // add status / stat stages here later; the send/receive code doesn't change

        public static MonView From(Pkmon m) => new()
        {
            Id = m.V.SpriteId != 0 ? m.V.SpriteId : m.id,
            Name = m.Name,
            Level = m.Level,
            Type1 = m.Type1 ?? "",
            Type2 = m.Type2 ?? "",
            CurrentHP = m.CurrentHP,
            MaxHP = m.MaxHP,
            IsBurned = m.IsBurned,
            HasSubstitute = m.SubstituteHP > 0,
            Moves = m.Moves?.Select(x => x.Name).ToList() ?? new List<string>(),
            MoveTypes = m.Moves?.Select(x => x.Type ?? "").ToList() ?? new List<string>(),
            PP = m.Moves?.Select(x => x.CurrentPP).ToList() ?? new List<int>(),
            MaxPP = m.Moves?.Select(x => x.PP).ToList() ?? new List<int>(),
            LockedSlot = (m.LockedMove ?? m.V.Encore) is { } only ? m.Moves?.IndexOf(only) ?? -1 : -1,
        };

        // ---- PP on the move buttons ----
        sealed record PPInfo(string Label, bool Usable);

        public static void SetPP(Button b, MonView mon, int slot)
        {
            bool has = slot < mon.PP.Count && slot < mon.MaxPP.Count;
            int locked = mon.LockedSlot;
            bool struggle = locked >= 0 ? mon.PP[locked] <= 0 : mon.PP.All(p => p <= 0);   // then every button stays clickable
            b.Tag = has ? new PPInfo($"{mon.PP[slot]}/{mon.MaxPP[slot]}",
                struggle || (mon.PP[slot] > 0 && (locked < 0 || slot == locked))) : null;
            b.Invalidate();
        }

        public static bool HasPP(Button b) => b.Tag is not PPInfo info || info.Usable;

        public static void PaintPP(object? sender, PaintEventArgs e)
        {
            if (sender is not Button b || b.Tag is not PPInfo info) return;
            using var font = new Font(b.Font.FontFamily, 9F);
            var area = new Rectangle(75, 0, b.Width, b.Height - 4);
            TextRenderer.DrawText(e.Graphics, info.Label, font, area, b.Enabled ? b.ForeColor : SystemColors.GrayText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
        }

        // ---- move button colors (by move type) ----
        static readonly Dictionary<string, Color> TypeColorMap = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Normal"] = Color.FromArgb(168, 168, 120),
            ["Fire"] = Color.FromArgb(240, 128, 48),
            ["Water"] = Color.FromArgb(104, 144, 240),
            ["Electric"] = Color.FromArgb(248, 208, 48),
            ["Grass"] = Color.FromArgb(120, 200, 80),
            ["Ice"] = Color.FromArgb(152, 216, 216),
            ["Fighting"] = Color.FromArgb(192, 48, 40),
            ["Poison"] = Color.FromArgb(160, 64, 160),
            ["Ground"] = Color.FromArgb(224, 192, 104),
            ["Flying"] = Color.FromArgb(168, 144, 240),
            ["Psychic"] = Color.FromArgb(248, 88, 136),
            ["Bug"] = Color.FromArgb(168, 184, 32),
            ["Rock"] = Color.FromArgb(184, 160, 56),
            ["Ghost"] = Color.FromArgb(112, 88, 152),
            ["Dragon"] = Color.FromArgb(112, 56, 248),
            ["Dark"] = Color.FromArgb(112, 88, 72),
            ["Steel"] = Color.FromArgb(184, 184, 208),
        };

        const double ColorStrength = 0.70;   // 1 = solid type color, lower = more see-through (WinForms buttons can't do real alpha, so we blend with white)

        // ---- type pictures (Sprites\types\<Type>.png) ----
        static readonly Dictionary<string, Image?> TypeImageCache = new(StringComparer.OrdinalIgnoreCase);

        static Image? GetTypeImage(string type)
        {
            if (!TypeImageCache.TryGetValue(type, out var img))
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Sprites", "types", $"{type}.png");
                img = File.Exists(path) ? Image.FromFile(path) : null;   // loaded once per type, shared, never disposed
                TypeImageCache[type] = img;
            }
            return img;
        }

        static void SetTypeBox(PictureBox box, string type)
        {
            var img = string.IsNullOrWhiteSpace(type) ? null : GetTypeImage(type);
            box.Image = img;
            box.Visible = img != null;     // no type / no picture file: hide the box
        }

        // Shows a Pokémon's types in its two type boxes. Dual type: first type in 'first', second type in 'second'.
        // Single type: the (only) type goes in 'second' (picOwnType2 / picEnemyType2) and 'first' is hidden.
        public static void ShowTypes(PictureBox first, PictureBox second, string? type1, string? type2)
        {
            type1 ??= "";
            bool dual = !string.IsNullOrWhiteSpace(type2)
                        && !type2!.Equals("None", StringComparison.OrdinalIgnoreCase)
                        && !type2.Equals(type1, StringComparison.OrdinalIgnoreCase);
            SetTypeBox(first, dual ? type1 : "");
            SetTypeBox(second, dual ? type2! : type1);
        }

        // Colors a move button by its move type. Empty / unknown type (e.g. a "-" slot) restores the normal look.
        public static void ApplyMoveColor(Button b, string type)
        {
            if (!string.IsNullOrEmpty(type) && TypeColorMap.TryGetValue(type, out var c))
            {
                var soft = Color.FromArgb(
                    (int)(c.R * ColorStrength + 255 * (1 - ColorStrength)),
                    (int)(c.G * ColorStrength + 255 * (1 - ColorStrength)),
                    (int)(c.B * ColorStrength + 255 * (1 - ColorStrength)));
                b.UseVisualStyleBackColor = false;
                b.BackColor = soft;
                double lum = (0.299 * soft.R + 0.587 * soft.G + 0.114 * soft.B) / 255;
                b.ForeColor = lum < 0.5 ? Color.White : Color.Black;
            }
            else
            {
                b.UseVisualStyleBackColor = true;
                b.BackColor = SystemColors.Control;
                b.ForeColor = SystemColors.ControlText;
            }
        }
    }

    // Things the engine reports so the windows can animate them, in the order they happened.
    public enum BattleEventType { SwitchIn, SwitchOut, MoveUsed, Damage, Faint, Burn, Poison, Paralyze, Sleep, Effectiveness, Weather, StatChange, Freeze, Confused, ConfusionHit, Ability, Item, Hazard }

    public class BattleEvent
    {
        public BattleEventType Type { get; set; }
        public int PlayerId { get; set; }          // set by the engine: whose Pokémon
        public bool HostSide { get; set; }         // set by the host before sending, so each window can tell "mine" from "theirs"
        public int Amount { get; set; }            // damage dealt (Damage); for StatChange: how many stats changed, + for boosts, - for drops
        public bool Missed { get; set; }           // MoveUsed only: the animation veers past the target
        public bool Heavy { get; set; }            // big hit: use the heavy impact animation (Damage)
        public string Text { get; set; } = "";     // dialogue line to show
        public string Weather { get; set; } = "";  // the new weather for a Weather event: "Rain", "Sun", "Sandstorm" or "Hail"
        public string Move { get; set; } = "";     // name of the move being used (MoveUsed): picks its move animation
        public string Source { get; set; } = "";   // Damage only: what caused it when it was not a move ("Poison"), picks its own hit animation
        public MonView Mon { get; set; } = new();  // that Pokémon right after the event (sprite id, name, HP, moves)
    }

    // What the host broadcasts after every turn. Host = the host's Pokémon, Client = the client's Pokémon.
    public class BattleState
    {
        public MonView Host { get; set; } = new();
        public MonView Client { get; set; } = new();
        public string Log { get; set; } = "";     // optional text for rtxtDialogue
        public bool Over { get; set; }            // battle finished: lock the buttons
        public string Weather { get; set; } = ""; // weather on the field right now ("" = clear); keeps the weather picture in sync
        public int HostSpikes { get; set; }         // spike layers on the host's side
        public int ClientSpikes { get; set; }       // spike layers on the client's side
        public string Battlefield { get; set; } = "";  // background file name from Sprites\battlefield, picked by the host so both windows match
        public bool HostMustSwitch { get; set; }    // the host's Pokémon fainted: only they act now, and only by choosing a replacement
        public bool ClientMustSwitch { get; set; }  // same for the client
        public List<PartySlot> HostParty { get; set; } = new();
        public List<PartySlot> ClientParty { get; set; } = new();
        public List<BattleEvent> Events { get; set; } = new();   // what to animate, in order, before showing the final state
    }

    public class PartySlot
    {
        public string Name { get; set; } = "";
        public bool Fainted { get; set; }
        public bool Active { get; set; }

        public static List<PartySlot> From(PlyerClient c) =>
            (c.currentTeam?.party ?? Array.Empty<Pkmon>())
                .Select(m => new PartySlot
                {
                    Name = m?.Name ?? "",
                    Fainted = m == null || m.IsFainted,
                    Active = m != null && m == c.currentMon
                }).ToList();
    }

    // A player's choice for the turn. The client sends this to the host (ACTION|json).
    // Only a slot number travels: the host looks the move / party member up itself.
    public class ActionMsg
    {
        public ActionType Type { get; set; }   // Move / Switch / Forfeit
        public int Slot { get; set; }          // move slot 0-3, or party slot 0-5
    }
}
