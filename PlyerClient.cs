using System;
using System.Collections.Generic;
using System.Media;
using System.Text;
using Test.Pkms;

namespace Test
{
    public class PlyerClient
    {
        public int first { get; set; } // 0 or 1, first or second in the turn
        public Point switchInPosition { get; set; }
        public Point spritePosition { get; set; }
        public Team currentTeam { get; set; }
        public Pkmon currentMon { get; set; }
        Plyer player;
        public int PlayerId { get; set; } // 1 or 2
        public int LobbyId { get; set; }

        public ActionType Type { get; set; } // Move, Switch, Forfeit

        public Move currentMove { get; set; }
        public int TargetIndex { get; set; } // Move slot (0-3) or Party slot (0-5)
        public bool IsCritical;
        public bool ReflectUp;        // on the defender's side
        public bool LightScreenUp;    // on the defender's side
        public int SpikeLayers;       // spikes on this player's side (0-3)
        public int ReflectTurns, LightScreenTurns, SafeguardTurns, MistTurns, WishTurns;
        public bool BatonPassing;
        public bool IsDoubleBattle;
        public bool HitsMultipleTargets;   // spread move in doubles
        public string Weather = "";        // "Rain", "Sun", "" (Sandstorm/Hail don't boost damage)
        public bool FlashFireActive;       // attacker boosted by Flash Fire and move is Fire
        public bool ChargeActive;          // attacker used Charge and move is Electric
        public bool IsSelfDestructLike;    // Explosion / Selfdestruct halve target Defense
        public bool IsParalyzed;    // Half Speed Forced
        public Random Rng = Random.Shared; // pass a seeded RNG for tests
        public int? FixedRoll;             // 85..100 for deterministic tests
        public bool currentMonFainted = false; // currentMon has fainted
        public bool teamFainted = false;
        public enum selectedActionType { Move, Switch, Forfeit } // "Move", "Switch", "Forfeit"
        public string selectedMove { get; set; } // 
        public PlyerClient()
        {

        }
    }
    public enum ActionType { Move, Switch, Forfeit }



}
