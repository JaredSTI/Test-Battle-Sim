using System.Text.Json;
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
        public List<string> Moves { get; set; } = new();   // move names in slot order: the action buttons use these
        // add status / stat stages here later; the send/receive code doesn't change

        public static MonView From(Pkmon m) => new()
        {
            Id = m.id,
            Name = m.Name,
            Level = m.Level,
            Type1 = m.Type1 ?? "",
            Type2 = m.Type2 ?? "",
            CurrentHP = m.CurrentHP,
            MaxHP = m.MaxHP,
            IsBurned = m.IsBurned,
            Moves = m.Moves?.Select(x => x.Name).ToList() ?? new List<string>(),
        };
    }

    // Things the engine reports so the windows can animate them, in the order they happened.
    public enum BattleEventType { SwitchIn, SwitchOut, MoveUsed, Damage, Faint, Burn, Poison, Paralyze, Sleep }

    public class BattleEvent
    {
        public BattleEventType Type { get; set; }
        public int PlayerId { get; set; }          // set by the engine: whose Pokémon
        public bool HostSide { get; set; }         // set by the host before sending, so each window can tell "mine" from "theirs"
        public int Amount { get; set; }            // damage dealt (Damage)
        public bool Heavy { get; set; }            // big hit: use the heavy impact animation (Damage)
        public string Text { get; set; } = "";     // dialogue line to show
        public MonView Mon { get; set; } = new();  // that Pokémon right after the event (sprite id, name, HP, moves)
    }

    // What the host broadcasts after every turn. Host = the host's Pokémon, Client = the client's Pokémon.
    public class BattleState
    {
        public MonView Host { get; set; } = new();
        public MonView Client { get; set; } = new();
        public string Log { get; set; } = "";     // optional text for rtxtDialogue
        public bool Over { get; set; }            // battle finished: lock the buttons
        public List<BattleEvent> Events { get; set; } = new();   // what to animate, in order, before showing the final state
    }

    // A player's choice for the turn. The client sends this to the host (ACTION|json).
    // Only a slot number travels: the host looks the move / party member up itself.
    public class ActionMsg
    {
        public ActionType Type { get; set; }   // Move / Switch / Forfeit
        public int Slot { get; set; }          // move slot 0-3, or party slot 0-5
    }
}
