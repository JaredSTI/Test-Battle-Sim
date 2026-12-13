using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Test.Animation;
using Test.Connection;
using Test.Music;
using Test.Pkms;

namespace Test.Windows
{
    public partial class HostBattle : Form
    {
        public NetworkSession Session => session ?? throw new InvalidOperationException("Session is not initialized.");
        public List<PlyerClient> Players = new();
        public BattleEngine Engine = new BattleEngine();
        PlyerClient player = new PlyerClient();
        readonly Field field = new();
        string? battlefield;                        // random background (file in Sprites\battlefield)
        bool hostActed, clientActed, over;          // acted/finished flags for the current turn
        bool started;                               // BattleStart run
        bool startRequested;                        // the host pressed Start
        Button? startButton;

        // false: the battle waits for the host to press Start.  true: it begins as soon as both teams are in.
        static readonly bool AutoStartWhenReady = false;

        private NetworkSession? session;

        // the other player: only exists once their team has arrived and passed validation
        PlyerClient? Opponent => Players.FirstOrDefault(p => p != player);

        public HostBattle(NetworkSession session, bool isHost, int lobbyId)
        {
            InitializeComponent();
            Attach(session);
            Text = $"{session.LocalName} (host)";

            battlefield = Animations.PickRandomBattlefield();   // random background; the client gets the same one via the state
            Animations.SetBattlefield(bgBattlefield, weatherBox, battlefield);
            ownSpikes = Animations.CreateSpikes(picOwnSprite.Parent!, own: true);
            enemySpikes = Animations.CreateSpikes(picOwnSprite.Parent!, own: false);

            // no grey placeholder squares: the sprites appear when the engine sends each lead out
            picOwnSprite.BackColor = picEnemySprite.BackColor = Color.Transparent;
            picOwnSprite.Visible = picEnemySprite.Visible = false;

            // the balls are only visible while they fly (Animations.SwitchInAsync shows and hides them)
            enemyBallSprite.BackColor = ownBallSprite.BackColor = Color.Transparent;
            enemyBallSprite.Visible = ownBallSprite.Visible = false;

            // the ability boxes are only templates for the popup (position, colour, font)
            ownActiveAbility.Visible = enemyActiveAbility.Visible = false;

            WireActionButtons(OnHostAction);
            EnsureStartButton();
            startRequested = AutoStartWhenReady;
            SetActionsEnabled(false);               // locked until the battle has started

            // The client sent its team when it joined, long before this window existed, so that message was lost.
            // Ask for it again, but only once the window is shown (before that, replies can't be handled safely).
            Shown += (_, _) =>
            {
                Log("Waiting for the opponent's team...");
                Fire(Session.BroadcastAsync("SYNC|"));
            };
            player.LobbyId = lobbyId;
            teamLoad();
            Players.Add(player);
            ready();
        }

        public HostBattle(NetworkSession session)
        {
            InitializeComponent();
            Attach(session);
        }

        private void Attach(NetworkSession s)
        {
            this.session = s;
            s.OnMessageReceived += Session_OnMessageReceived;
            FormClosed += (_, _) => { s.OnMessageReceived -= Session_OnMessageReceived; s.Close(); BgPlayer.stopBG(); };
        }

        private void Session_OnMessageReceived(string message)
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => Session_OnMessageReceived(message)); return; }
            HandleMessage(message.TrimStart('\uFEFF'));                 // routes by the tag before the first '|'
        }

        private void HandleMessage(string msg)
        {
            int sep = msg.IndexOf('|');
            if (sep < 0) return;
            string type = msg[..sep];
            string payload = msg[(sep + 1)..];

            if (type == "TEAM")
            {
                OnClientTeam(payload);
            }
            else if (type == "ACTION")
            {
                ActionMsg? a;
                try { a = JsonSerializer.Deserialize<ActionMsg>(payload, Wire.Opts); }
                catch (JsonException ex) { Log("Couldn't read the opponent's action: " + ex.Message); return; }

                var opp = Opponent;
                if (a == null || opp == null) return;

                // rejected choice: re-send the state so the client's buttons unlock again
                if (!Submit(opp, a)) Fire(PushState());
            }
        }

        // The client's saved sets arrive here. We validate and build the Pokémon ourselves; nothing is trusted.
        private void OnClientTeam(string payload)
        {
            if (Opponent?.currentTeam != null) return;      // already have it: ignore repeats (don't reset mid-battle)

            List<SetData>? sets;
            try { sets = JsonSerializer.Deserialize<List<SetData>>(payload, Wire.Opts); }
            catch (JsonException) { Log("Opponent sent unreadable team data."); return; }

            if (!TeamLoader.TryBuild(sets, out var team) || team == null || team.party[0] == null)
            {
                Log("Opponent's team is invalid or illegal.");
                return;
            }

            var opp = new PlyerClient { LobbyId = player.LobbyId, currentTeam = team, currentMon = team.party[0] };
            Players.Add(opp);
            Engine.playerData(Players);                     // assigns PlayerIds
            Text = $"{Session.LocalName} vs {Session.RemoteName}";
            if (startRequested) StartBattle();              // Start was already pressed: go now
            else Log($"{Session.RemoteName} has joined! Press Start to begin.");
        }

        // Sends out both leads (the engine queues the SwitchIn events) and pushes the first state. Runs once.
        void StartBattle()
        {
            BgPlayer.PlayBG();
            if (started || Opponent?.currentTeam == null) return;
            started = true;
            startButton?.Visible = false;
            if (startButton != null) startButton.Enabled = false;

            Engine.playerData(Players);
            BattleEngine.BattleStart(player, Opponent, field);
            Fire(PushState());
        }

        // The host's Start button. The battle only begins after this is pressed. If the opponent's team hasn't
        // arrived yet, it is requested again and the battle begins the moment it does.
        private void startBtn_Click(object sender, EventArgs e)
        {
            startRequested = true;
            if (Opponent?.currentTeam == null)
            {
                Log("Waiting for the opponent's team...");
                Fire(Session.BroadcastAsync("SYNC|"));
                return;
            }
            StartBattle();
        }

        // Uses the designer's "startBtn" if there is one (wired exactly once), otherwise creates a Start button.
        private void EnsureStartButton()
        {
            startButton = Controls.Find("startBtn", true).OfType<Button>().FirstOrDefault();
            if (startButton == null)
            {
                startButton = new Button { Name = "startBtn", Text = "Start battle", Location = new Point(499, 248), Size = new Size(388, 40) };
                panel1.Controls.Add(startButton);
            }
            startButton.Click -= startBtn_Click;   // no-op if the designer didn't wire it; prevents a double subscription if it did
            startButton.Click += startBtn_Click;
        }

        private void ready()
        {
            Engine.playerData(Players);
            // no sprite here anymore: our lead appears through the engine's SwitchIn event at battle start
        }

        // ======== Turns ========

        // The host's own button presses come in here directly (no network).
        void OnHostAction(ActionType type, int slot)
        {
            if (over) return;
            if (Opponent == null) { Log("Waiting for the opponent..."); return; }

            SetActionsEnabled(false);
            if (!Submit(player, new ActionMsg { Type = type, Slot = slot }))
            {
                SetActionsEnabled(true);
                if (replaceHost) { SetActionsEnabled(false); btnSwap.Enabled = true; }   // still owe a replacement: Swap only
            }
        }

        // Checks one player's choice and stores it on their PlyerClient (what BattleEngine.ExecuteTurn reads).
        // Returns false if the choice is illegal. Runs the turn once both players have chosen.
        bool Submit(PlyerClient who, ActionMsg a)
        {
            if (over) return false;
            bool isHostPlayer = who == player;

            // A Pokémon fainted: the turn is over. Only the owner may act, and only to pick a replacement.
            if (replaceHost || replaceClient)
            {
                if (a.Type != ActionType.Forfeit) return SubmitReplacement(who, a);
                replaceHost = replaceClient = false;   // forfeit ends the battle, fall through to the normal path
            }

            if (isHostPlayer ? hostActed : clientActed) return true;   // already chose this turn: ignore the repeat

            if (a.Type == ActionType.Move)
            {
                var mon = who.currentMon;
                if (mon?.Moves == null || a.Slot < 0 || a.Slot >= mon.Moves.Count) return false;
                var chosen = mon.Moves[a.Slot];
                var locked = mon.LockedMove;
                var rival = isHostPlayer ? Opponent : player;
                if (rival == null) return false;
                if (mon.BideTurns == 0 && !BattleEngine.HasUsableMove(who, rival))
                    who.currentMove = Struggle();             // nothing left: any button uses Struggle
                else if (chosen.CurrentPP <= 0 || (locked != null && chosen != locked)) return false;
                else if (mon.BideTurns == 0 && !BattleEngine.CanSelect(who, rival, chosen)) { Fire(PushState()); return true; }
                else who.currentMove = chosen;
            }
            else if (a.Type == ActionType.Switch)
            {
                var party = who.currentTeam?.party;
                if (party == null || a.Slot < 0 || a.Slot >= party.Length) return false;
                if (party[a.Slot] == null || party[a.Slot].IsFainted || party[a.Slot] == who.currentMon) return false;

                // Shadow Tag / Arena Trap / Magnet Pull: show why, then let that player choose again
                var trapper = isHostPlayer ? Opponent : player;
                if (trapper != null && BattleEngine.CheckTrapped(who, trapper)) { Fire(PushState()); return true; }
            }
            else if (a.Type != ActionType.Forfeit)
            {
                return false;
            }

            who.Type = a.Type;
            who.TargetIndex = a.Slot;

            if (a.Type == ActionType.Forfeit) { Fire(ResolveTurn()); return true; }   // doesn't wait for the other player

            if (isHostPlayer) hostActed = true; else clientActed = true;
            if (hostActed && clientActed) Fire(ResolveTurn());
            return true;
        }

        // "???" type: no STAB, no weaknesses or immunities. Recoil is handled in BattleEngine.AfterDamage.
        static Move Struggle() => new("Struggle", 50, 100, "???", 1, "Physical", 0, false, 0,
            false, false, false, false, false, false, 0, 0, 0, 0, 0, 0, false);

        // ---- forced replacement after a faint ----
        bool replaceHost, replaceClient;   // who still has to choose a Pokémon before the next turn can start

        // Called after a turn: whoever's Pokémon fainted gets a replacement right away. With only one Pokémon
        // left there is nothing to choose, so it goes in at once; otherwise that player is asked (flags set).
        void RequireReplacements(PlyerClient opp)
        {
            AutoReplace(opp);
            while (BattleEngine.TurnPaused && !player.BatonPassing && !opp.BatonPassing)
            {
                BattleEngine.ResumeTurn(player, opp, field);
                if (BattleEngine.IsBattleOver(player, opp, out _)) break;
                AutoReplace(opp);
            }
            replaceHost = BattleEngine.NeedsReplacement(player);
            replaceClient = BattleEngine.NeedsReplacement(opp);
        }

        void AutoReplace(PlyerClient opp)
        {
            if (BattleEngine.TurnPaused && !player.BatonPassing && !opp.BatonPassing) return;
            foreach (var c in new[] { player, opp })
            {
                if (!BattleEngine.NeedsReplacement(c)) continue;
                var party = c.currentTeam?.party ?? Array.Empty<Pkmon>();
                var live = Enumerable.Range(0, party.Length).Where(i => party[i] != null && !party[i].IsFainted && party[i] != c.currentMon).ToList();
                if (live.Count == 1)
                {
                    c.TargetIndex = live[0];
                    BattleEngine.ForcedSwitch(c, c == player ? opp : player, field);
                }
            }
        }

        // A player's replacement choice. Runs immediately; no moves from either side happen in between.
        bool SubmitReplacement(PlyerClient who, ActionMsg a)
        {
            bool isHostPlayer = who == player;
            if (!(isHostPlayer ? replaceHost : replaceClient)) return false;   // not your call right now
            if (a.Type != ActionType.Switch) return false;

            var party = who.currentTeam?.party;
            if (party == null || a.Slot < 0 || a.Slot >= party.Length) return false;
            if (party[a.Slot] == null || party[a.Slot].IsFainted) return false;

            var foe = isHostPlayer ? Opponent : player;
            who.TargetIndex = a.Slot;
            if (foe == null || !BattleEngine.ForcedSwitch(who, foe, field)) return false;

            var opp = isHostPlayer ? foe : who;
            if (BattleEngine.TurnPaused) RequireReplacements(opp);
            else
            {
                replaceHost = BattleEngine.NeedsReplacement(player);
                replaceClient = BattleEngine.NeedsReplacement(opp);
            }
            Fire(PushState(EndIfOver(opp)));
            return true;
        }

        async Task ResolveTurn()
        {
            var opp = Opponent;
            if (opp == null) return;

            BattleEngine.ExecuteTurn(player, opp, field);
            hostActed = clientActed = false;

            if (!BattleEngine.IsBattleOver(player, opp, out _)) RequireReplacements(opp);   // a faint ends the turn: replacement first, then a fresh turn
            await PushState(EndIfOver(opp));   // updates both windows and unlocks their buttons
        }

        string EndIfOver(PlyerClient opp)
        {
            if (!BattleEngine.IsBattleOver(player, opp, out var winner)) return "";
            over = true;
            Fire(SaveRecord(winner, opp));
            BgPlayer.stopBG();
            return winner == null ? "Battle over: draw."
                : winner == player ? "Battle over: the host wins!"
                : "Battle over: the client wins!";
        }

        // Saves the finished battle. Score = Pokémon left standing, host - client.
        async Task SaveRecord(PlyerClient? winner, PlyerClient opp)
        {
            static int Left(PlyerClient p) => p.currentTeam?.party.Count(m => m != null && !m.IsFainted) ?? 0;

            string host = Session.LocalName, client = Session.RemoteName;
            string? winnerName = winner == null ? null : winner == player ? host : client;
            string score = $"{Left(player)} - {Left(opp)}";
            await Task.Run(() => Test.Sqlclientbattlerecord.BattleRecordDb.Add(host, client, winnerName, score, DateTime.Now));
        }

        // Builds the state of the battle (including whatever the engine queued), sends it to the client,
        // and plays it in our own window at the same time.
        async Task PushState(string log = "")
        {
            var other = Opponent;
            if (player.currentMon == null || other?.currentMon == null) return;

            var events = BattleEngine.DrainEvents();                  // what the engine says just happened
            foreach (var ev in events) ev.HostSide = ev.PlayerId == player.PlayerId;

            var state = new BattleState
            {
                Host = MonView.From(player.currentMon),
                Client = MonView.From(other.currentMon),
                Log = log,
                Over = over,
                Weather = field.isWeather ? field.Weather ?? "" : "",
                HostSpikes = player.SpikeLayers,
                ClientSpikes = other.SpikeLayers,
                Battlefield = battlefield ?? "",
                HostMustSwitch = replaceHost,
                ClientMustSwitch = replaceClient,
                HostParty = PartySlot.From(player),
                ClientParty = PartySlot.From(other),
                Events = events,
            };
            await Session.BroadcastAsync("STATE|" + JsonSerializer.Serialize(state, Wire.Opts));   // the client starts animating
            if (state.Over) Session.Close();
            await ShowState(state, asHost: true);                                                // and so do we
            //rtxtDialogue.ScrollToCaret();
            if (hostActed) SetActionsEnabled(false);                                             // we already chose, waiting on them
        }

        // ======== Battle view ========
        readonly SemaphoreSlim animLock = new(1, 1);   // one state / animation sequence at a time
        SeeThroughPictureBox ownSpikes = null!, enemySpikes = null!;

        // Shows one side. own = true: this window's player (back sprite, left); false: the opponent (front sprite, right).
        void ShowSide(bool own, MonView m)
        {
            var box = own ? picOwnSprite : picEnemySprite;
            Animations.LoadSprite(box, m.Id, own);
            box.Visible = m.CurrentHP > 0;
            (own ? lblPlayerName : lblEnemyName).Text = $"{m.Name}  Lv{m.Level}";
            if (own) MonView.ShowTypes(picOwnType, picOwnType2, m.Type1, m.Type2);
            else MonView.ShowTypes(picEnemyType, picEnemyType2, m.Type1, m.Type2);
            SetHp(own ? hpPlayer : hpEnemy, own ? lblPlayerHp : lblEnemyHP, m);   // for real-game style, show the enemy as a percent only
        }

        static void SetHp(ProgressBar bar, Label lbl, MonView m)
        {
            bar.Maximum = Math.Max(1, m.MaxHP);
            bar.Value = Math.Clamp(m.CurrentHP, 0, bar.Maximum);
            double hp = (double)m.CurrentHP / m.MaxHP * 100;
            lbl.Text = $"{hp:F0}%";
            if (hp < 20) bar.ForeColor = Color.Red;
            else if (hp < 50) bar.ForeColor = Color.Orange;
            else bar.ForeColor = Color.Green;
        }

        // the move buttons always show what the host thinks our moves are, so slot numbers can't drift apart
        void SetMoveButtons(MonView mon)
        {
            var mb = MoveButtons;
            for (int i = 0; i < mb.Length; i++)
            {
                bool has = i < mon.Moves.Count;
                mb[i].Text = has ? mon.Moves[i] : "-";
                MonView.SetPP(mb[i], mon, i);
                MonView.ApplyMoveColor(mb[i], has && i < mon.MoveTypes.Count ? mon.MoveTypes[i] : "");   // color by move type
            }
        }

        // Snaps the window to the final state of a turn (also fixes anything an animation left out of date).
        void ApplyView(MonView own, MonView enemy)
        {
            ShowSide(true, own);
            ShowSide(false, enemy);
            SetMoveButtons(own);
            SetActionsEnabled(true);
        }

        // Plays what the ENGINE reported (BattleEngine.Emit), in order. Nothing here decides when to animate.
        async Task PlayEvents(List<BattleEvent> events, bool asHost)
        {
            foreach (var ev in events)
            {
                bool own = ev.HostSide == asHost;     // the event says whose Pokémon it is; this finds which side of OUR screen
                var box = own ? picOwnSprite : picEnemySprite;

                switch (ev.Type)
                {
                    case BattleEventType.Ability:           // "<name>'s <ability>" slides in on its owner's side
                        await Animations.AbilityPopupAsync(own ? ownActiveAbility : enemyActiveAbility, ev.Text, own);
                        break;

                    case BattleEventType.SwitchOut:
                        Log(ev.Text);
                        await Animations.SwitchOutAsync(box, own ? ownBallSprite : enemyBallSprite);
                        break;

                    case BattleEventType.SwitchIn:          // lead entering and every later switch-in
                        ShowSide(own, ev.Mon);
                        if (own) SetMoveButtons(ev.Mon);
                        Log(ev.Text);
                        await Animations.SwitchInAsync(box, own ? ownBallSprite : enemyBallSprite);
                        break;

                    case BattleEventType.MoveUsed:
                        Log(ev.Text);
                        await Task.Delay(300);
                        // move animation from attacker to defender (nothing plays if the move has no animation registered yet)
                        var target = own ? picEnemySprite : picOwnSprite;
                        // on a miss: veer left of our own sprite, right of the opponent's
                        if (!(ev.Missed ? await Animations.PlayMissAsync(ev.Move, box, target, targetIsOwn: !own)
                                        : await Animations.PlayMoveAsync(ev.Move, box, target)))
                            await Task.Delay(200);
                        break;

                    case BattleEventType.Damage:
                        Log(ev.Text);                      // empty for move damage; weather damage has a line
                        SetHp(own ? hpPlayer : hpEnemy, own ? lblPlayerHp : lblEnemyHP, ev.Mon);
                        await Animations.DamageAsync(box, ev.Heavy, ev.Source);
                        break;

                    case BattleEventType.StatChange:        // stat boost / drop: dialogue + fading icon(s) beside the Pokémon
                        Log(ev.Text);
                        await Animations.StatChangeAsync(own ? ownStatChange : enemyStatChange, ev.Amount > 0, Math.Abs(ev.Amount));
                        break;

                    case BattleEventType.Weather:           // a weather move / ability changed the weather
                        Log(ev.Text);
                        Animations.SetWeather(weatherBox, ev.Weather);
                        await Task.Delay(700);
                        break;

                    case BattleEventType.Effectiveness:     // "It's super effective!" / "It's not very effective..."
                        Log(ev.Text);
                        SetHp(own ? hpPlayer : hpEnemy, own ? lblPlayerHp : lblEnemyHP, ev.Mon);   // healing
                        await Task.Delay(500);
                        break;

                    case BattleEventType.Item:
                        Log(ev.Text);
                        SetHp(own ? hpPlayer : hpEnemy, own ? lblPlayerHp : lblEnemyHP, ev.Mon);
                        await Animations.ItemAsync(box, ev.Source, own);
                        break;

                    case BattleEventType.Hazard:
                        Log(ev.Text);
                        Animations.SetSpikes(own ? ownSpikes : enemySpikes, ev.Amount);
                        await Task.Delay(500);
                        break;

                    case BattleEventType.Faint:
                        Log(ev.Text);
                        await Animations.FaintAsync(box);
                        break;

                    case BattleEventType.Burn:
                    case BattleEventType.Poison:
                    case BattleEventType.Paralyze:
                    case BattleEventType.Sleep:
                    case BattleEventType.Freeze:
                    case BattleEventType.Confused:
                    case BattleEventType.ConfusionHit:
                        Log(ev.Text);
                        await Animations.StatusAsync(box, ev.Type.ToString());
                        break;
                }
                Animations.SetSubstitute(box, ev.Mon.HasSubstitute && ev.Type is not (BattleEventType.SwitchOut or BattleEventType.Faint), own);
            }
        }

        // Plays the turn's events, then snaps to the final state. Both windows call this (asHost tells which one we are).
        async Task ShowState(BattleState st, bool asHost)
        {
            await animLock.WaitAsync();
            try
            {
                await PlayEvents(st.Events, asHost);
                Animations.SetWeather(weatherBox, st.Weather);   // final state wins, in case an event was missed
                Animations.SetSpikes(ownSpikes, asHost ? st.HostSpikes : st.ClientSpikes);
                Animations.SetSpikes(enemySpikes, asHost ? st.ClientSpikes : st.HostSpikes);
                if (st.Battlefield.Length > 0) Animations.SetBattlefield(bgBattlefield, weatherBox, st.Battlefield);
                ApplyView(asHost ? st.Host : st.Client, asHost ? st.Client : st.Host);
                if (st.Log.Length > 0) Log(st.Log);
                if (st.Over) EndBattleUi();
                else
                {
                    bool mustSwitch = asHost ? st.HostMustSwitch : st.ClientMustSwitch;
                    bool foeMustSwitch = asHost ? st.ClientMustSwitch : st.HostMustSwitch;
                    if (mustSwitch)            // our Pokémon fainted: Swap is the only thing we can do
                    {
                        SetActionsEnabled(false);
                        btnSwap.Enabled = true;
                        Log("Switch-in test");
                    }
                    else if (foeMustSwitch)    // theirs fainted: wait for their pick, nobody moves
                    {
                        SetActionsEnabled(false);
                        Log("Waiting...");
                    }
                }
            }
            finally { animLock.Release(); }
        }

        // ======== Action buttons ========
        Button? forfeitBtn;
        Button[] MoveButtons => new[] { btnFirstAttack, btnSecondAttack, btnThirdAttack, btnFourthAttack };

        // Same wiring in both windows; only the callback differs (host: Submit directly, client: send over the network).
        void WireActionButtons(Action<ActionType, int> act)
        {
            var mb = MoveButtons;
            for (int i = 0; i < mb.Length; i++)
            {
                int slot = i;                                   // capture a copy for the lambda
                mb[i].Paint += MonView.PaintPP;
                mb[i].Click += (_, _) => act(ActionType.Move, slot);
            }

            btnSwap.Click += (_, _) =>
            {
                var menu = new ContextMenuStrip();
                var party = player.currentTeam?.party ?? Array.Empty<Pkmon>();
                for (int i = 0; i < party.Length; i++)
                {
                    if (party[i] == null || party[i].IsFainted || party[i] == player.currentMon) continue;
                    int slot = i;
                    menu.Items.Add(party[i].Name, null, (_, _) => act(ActionType.Switch, slot));
                }
                menu.Show(btnSwap, new Point(0, btnSwap.Height));
            };

            // no forfeit button in the designer yet, so create one next to Swap
            forfeitBtn = new Button { Text = "Forfeit", Location = new Point(499, 195), Size = new Size(191, 44) };
            forfeitBtn.Click += (_, _) =>
            {
                if (MessageBox.Show("Forfeit the battle?", "Forfeit", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    act(ActionType.Forfeit, 0);
            };
            panel1.Controls.Add(forfeitBtn);
        }

        void SetActionsEnabled(bool on)
        {
            foreach (var b in MoveButtons) b.Enabled = on && b.Text != "-" && MonView.HasPP(b);
            btnSwap.Enabled = on;
        }

        void EndBattleUi()
        {
            SetActionsEnabled(false);
            if (forfeitBtn != null) forfeitBtn.Enabled = false;
        }

        void Log(string text) { if (text.Length > 0) rtxtDialogue.AppendText(text + "\n"); rtxtDialogue.ScrollToCaret(); }

        // Runs a Task without awaiting it, but shows any exception in the dialogue box instead of swallowing it silently.
        void Fire(Task task) =>
            task.ContinueWith(t => { if (!IsDisposed) BeginInvoke(() => Log("Error: " + t.Exception!.GetBaseException().Message)); },
                              TaskContinuationOptions.OnlyOnFaulted);

        private void compileActionsBtn_Click(object sender, EventArgs e)
        {

        }
        void teamLoad()
        {
            if (TeamLoader.TryLoad(out var team))
            {
                player.currentTeam = team;            // may warn about null, since out is Team?; use team! to silence it
                player.currentMon = team!.party[0];  // lead Pokémon, so the engine has something to fight with
            }
            else
            {
                // no saved team, or it failed validation (TryLoad returns false instead of throwing)
            }
        }

        private void panelPlayer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnFirstAttack_Click(object sender, EventArgs e)
        {

        }

        private void gradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
