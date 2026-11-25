using System;
using System.Collections.Generic;
using System.Text;

namespace Test
{
    internal class Temp
    {
        /*
        // Core Gen III Damage Formula at Level 50 (Integer math truncates automatically)
        int levelFactor = (2 * 50) / 5 + 2; // Evaluates to 22
        int baseDamage = (levelFactor * move.Power * attackStat) / defenseStat;
        baseDamage /= 50;

        // In Gen III, Burn, Screens, Targets (Doubles), Weather, and Flash Fire apply BEFORE "+ 2"
        baseDamage = ApplyPrePlusTwoModifiers(baseDamage); 

        baseDamage += 2;



        using System.Net;
        using System.Net.Sockets;

        public class BattleServer
        {
            public async Task StartAsync(int port = 7777)
            {
                var listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                Console.WriteLine($"Waiting for LAN players on port {port}...");

                // Accept Player 1 (can be local host) and Player 2 (LAN opponent)
                using TcpClient p1Client = await listener.AcceptTcpClientAsync();
                using TcpClient p2Client = await listener.AcceptTcpClientAsync();

                var p1Reader = new StreamReader(p1Client.GetStream());
                var p1Writer = new StreamWriter(p1Client.GetStream()) { AutoFlush = true };
                var p2Reader = new StreamReader(p2Client.GetStream());
                var p2Writer = new StreamWriter(p2Client.GetStream()) { AutoFlush = true };

                // Load Pokémon from SQL Database here
                PokemonInstance p1Mon = Database.LoadPokemon("Charizard");
                PokemonInstance p2Mon = Database.LoadPokemon("Blastoise");

                while (p1Mon.CurrentHP > 0 && p2Mon.CurrentHP > 0)
                {
                    // 1. Send current HP state & request moves simultaneously
                    await p1Writer.WriteLineAsync($"STATE|{p1Mon.Name}|{p1Mon.CurrentHP}/{p1Mon.MaxHP}|{p2Mon.Name}|{p2Mon.CurrentHP}/{p2Mon.MaxHP}");
                    await p2Writer.WriteLineAsync($"STATE|{p2Mon.Name}|{p2Mon.CurrentHP}/{p2Mon.MaxHP}|{p1Mon.Name}|{p1Mon.CurrentHP}/{p1Mon.MaxHP}");

                    await p1Writer.WriteLineAsync("REQUEST_MOVE");
                    await p2Writer.WriteLineAsync("REQUEST_MOVE");

                    // 2. Wait for both players to lock in their choice
                    Task<string?> p1ChoiceTask = p1Reader.ReadLineAsync();
                    Task<string?> p2ChoiceTask = p2Reader.ReadLineAsync();
                    await Task.WhenAll(p1ChoiceTask, p2ChoiceTask);

                    Move p1Move = p1Mon.Moves[int.Parse(p1ChoiceTask.Result!.Split('|')[1])];
                    Move p2Move = p2Mon.Moves[int.Parse(p2ChoiceTask.Result!.Split('|')[1])];

                    // 3. Determine turn order by Speed
                    bool p1First = p1Mon.Spe >= p2Mon.Spe;
                    var first = p1First ? (Mon: p1Mon, Move: p1Move, Target: p2Mon) : (Mon: p2Mon, Move: p2Move, Target: p1Mon);
                    var second = p1First ? (Mon: p2Mon, Move: p2Move, Target: p1Mon) : (Mon: p1Mon, Move: p1Move, Target: p2Mon);

                    // 4. Execute attacks
                    ExecuteTurn(first.Mon, first.Target, first.Move, p1Writer, p2Writer);
                    if (second.Target.CurrentHP > 0)
                    {
                        ExecuteTurn(second.Mon, second.Target, second.Move, p1Writer, p2Writer);
                    }
                }

                string winner = p1Mon.CurrentHP > 0 ? "Player 1" : "Player 2";
                await p1Writer.WriteLineAsync($"END|{winner} wins!");
                await p2Writer.WriteLineAsync($"END|{winner} wins!");
            }

            private void ExecuteTurn(PokemonInstance atk, PokemonInstance def, Move move, StreamWriter w1, StreamWriter w2)
            {
                int dmg = BattleEngine.CalculateDamage(atk, def, move);
                def.CurrentHP = Math.Max(0, def.CurrentHP - dmg);
                string log = $"LOG|{atk.Name} used {move.Name}! {def.Name} lost {dmg} HP.";
                w1.WriteLine(log);
                w2.WriteLine(log);
            }
        }

































        */











    }
}
