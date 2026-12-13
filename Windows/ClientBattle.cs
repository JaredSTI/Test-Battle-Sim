using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using Test.Animation;
using Test.Connection;
using Test.Music;
using Test.Pkms;
using static System.Collections.Specialized.BitVector32;

namespace Test.Windows
{
    public partial class ClientBattle : Form
    {
        private bool playedBG = false;
        private readonly NetworkSession session;
        PlyerClient player = new PlyerClient();
        List<PartySlot> myParty = new();
        public ClientBattle(NetworkSession session, bool isHost, int id)
        {

            InitializeComponent();
            this.session = session;
            Text = $"{session.LocalName} vs {session.RemoteName}";
            Animations.SetBattlefield(bgBattlefield, weatherBox, null);   // layers
            ownSpikes = Animations.CreateSpikes(picOwnSprite.Parent!, own: true);
            enemySpikes = Animations.CreateSpikes(picOwnSprite.Parent!, own: false);

            // no grey square
            picOwnSprite.BackColor = picEnemySprite.BackColor = Color.Transparent;
            picOwnSprite.Visible = picEnemySprite.Visible = false;

            // balls invisivble except when anim playingh
            ownBallSprite.BackColor = enemyBallSprite.BackColor = Color.Transparent;
            ownBallSprite.Visible = enemyBallSprite.Visible = false;

            // the ability boxes are only templates for the popup (position, colour, font)
            ownActiveAbility.Visible = enemyActiveAbility.Visible = false;

            teamLoad();
            WireActionButtons(SendAction);
            SetActionsEnabled(false);          // locked until the host sends STATE
            session.OnMessageReceived += Session_OnMessageReceived;
            FormClosed += (_, _) => { session.OnMessageReceived -= Session_OnMessageReceived; session.Close(); BgPlayer.stopBG(); };

            Log($"Connected to {session.RemoteName}. Waiting for the host to start the battle...");
            SendTeam();                        // the host won't start without client sent team

        }

        private void Session_OnMessageReceived(string message)
        {
            // Messages on background
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke(() => Session_OnMessageReceived(message)); return; }
            message = message.TrimStart('\uFEFF');

            // Full battle state from host
            if (message.StartsWith("STATE|", StringComparison.Ordinal))
            {
                BattleState? st;
                try { st = JsonSerializer.Deserialize<BattleState>(message[6..], Wire.Opts); }
                catch (JsonException ex) { Log("Couldn't read the host's state: " + ex.Message); return; }
                if (st == null) return;

                Fire(ShowState(st, asHost: false));   // plays the engine queed events DO NOT TOUCH STATE
                //rtxtDialogue.ScrollToCaret();
                return;
            }

            // team ask
            if (message.StartsWith("SYNC|", StringComparison.Ordinal))
            {
                SendTeam();
                return;
            }

            if (message.ToString().Equals("1"))
            {
                player.LobbyId = 1;
            }
            else if (message.ToString().Equals("2"))
            {
                player.LobbyId = 2;
            }
            else if (message.ToString().Equals("3"))
            {
                player.LobbyId = 3;
            }
            else if (message.ToString().Equals("4"))
            {
                player.LobbyId = 4;
            }
            else
            {
                // Handle other
            }

        }
        // Sending: type tag + JSON (System.Text.Json writes compact JSON on one line by default)
        private async void SendMessage(string typeTag, object payload)
        {
            var message = $"{typeTag}:{JsonSerializer.Serialize(payload)}";
            await session.BroadcastAsync(message);
        }

        // Sends saved team to host //ADD LEGAL CHECKS HERE LATER
        private async void SendTeam()
        {
            var sets = TeamLoader.ReadSavedSets();
            if (sets == null) { Log("No saved team found, so the host can't start. Build one in the Team Builder."); return; }
            await session.BroadcastAsync("TEAM|" + JsonSerializer.Serialize(sets, Wire.Opts));
        }

        // Sends client choice to host. The host will send back a STATE with the result of the turn.
        private async void SendAction(ActionType type, int slot)
        {
            SetActionsEnabled(false);          // locked in until the host's next STATE arrives
            await session.BroadcastAsync("ACTION|" + JsonSerializer.Serialize(new ActionMsg { Type = type, Slot = slot }, Wire.Opts));
        }

        void teamLoad()
        {
            if (TeamLoader.TryLoad(out var team))
            {
                player.currentTeam = team;
                player.currentMon = team!.party[0];

            }
            else
            {
                // no saved team, or it failed validation (TryLoad returns false instead of throwing)
            }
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
            SetHp(own ? hpPlayer : hpEnemy, own ? lblPlayerHp : lblEnemyHP, m);   //CONVERT TO PERCENT REMEMBER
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

        // host sends our data, like moves, so can't cheat from client why the fuck do we need this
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

        // Snaps to the final state of a turn
        void ApplyView(MonView own, MonView enemy)
        {
            ShowSide(true, own);
            ShowSide(false, enemy);
            SetMoveButtons(own);
            SetActionsEnabled(true);
        }

        // Plays ENGINE events
        async Task PlayEvents(List<BattleEvent> events, bool asHost)
        {
            foreach (var ev in events)
            {
                bool own = ev.HostSide == asHost;     // the event says whose Pokémon it is; this finds which side of OUR screen
                var box = own ? picOwnSprite : picEnemySprite;

                switch (ev.Type)
                {
                    case BattleEventType.Ability:           // ability box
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
                        // move animation from attacker to defender look at animations class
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

        void SyncParty(List<PartySlot> party)
        {
            myParty = party;
            int active = party.FindIndex(p => p.Active);
            var team = player.currentTeam?.party;
            if (team != null && active >= 0 && active < team.Length) player.currentMon = team[active];
        }

        // Plays the turn's events then snaps to the final state Both windows call this as host bool is only for the host stupid niga
        async Task ShowState(BattleState st, bool asHost)
        {
            await animLock.WaitAsync();
            try
            {
                if (!playedBG)
                {
                    BgPlayer.PlayBG();
                    playedBG = true;
                }

                await PlayEvents(st.Events, asHost);
                SyncParty(asHost ? st.HostParty : st.ClientParty);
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
                    if (mustSwitch)            // FORCE SWITCH CAUSE FAINT
                    {
                        SetActionsEnabled(false);
                        btnSwap.Enabled = true;
                        Log("Choose your next Pokémon!");
                    }
                    else if (foeMustSwitch)    // OPP FAINTED WAIT STATE
                    {
                        SetActionsEnabled(false);
                        Log("Waiting for the opponent to choose their next Pokémon...");
                    }
                }
            }
            finally { animLock.Release(); }
        }

        // BUTTONS
        Button? forfeitBtn;
        Button[] MoveButtons => new[] { btnFirstAttack, btnSecondAttack, btnThirdAttack, btnFourthAttack };

        // Same wiring in both windows callback differs (host: Submit directly, client: send over the network).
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
                for (int i = 0; i < myParty.Count; i++)
                {
                    if (myParty[i].Fainted || myParty[i].Active) continue;
                    int slot = i;
                    menu.Items.Add(myParty[i].Name, null, (_, _) => act(ActionType.Switch, slot));
                }
                menu.Show(btnSwap, new Point(0, btnSwap.Height));
            };

            // forfeit button.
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
            BgPlayer.stopBG();
            session.Close();
        }

        void Log(string text) { if (text.Length > 0) rtxtDialogue.AppendText(text + "\n"); rtxtDialogue.ScrollToCaret(); }

        // Runs a Task without awaiting it, but shows any exception in the dialogue box instead of swallowing it silently.
        void Fire(Task task) =>
            task.ContinueWith(t => { if (!IsDisposed) BeginInvoke(() => Log("Error: " + t.Exception!.GetBaseException().Message)); },
                              TaskContinuationOptions.OnlyOnFaulted);

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void gradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        // Receiving

    }

}
