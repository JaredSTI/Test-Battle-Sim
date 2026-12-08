using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test.Music;

namespace Test.Animation
{
    // The ways a move can be animated.
    public enum MoveAnimKind
    {
        OnTarget,       // the picture appears on the defender (pops in, stays a moment)
        OnSelf,         // the same, but on the ATTACKER itself (boosting / self-targeting moves like Swords Dance, Recover).
                        // Plain by default: no sprite shake and no impact burst unless you ask (sprite: Shake / impact: "x.png").
        OnTargetImpact, // like OnTarget, but on impact a second picture bursts out and fades, and the first fades too
        Straight,       // the picture flies in a straight line from the attacker to the defender
        Arc,            // the picture is thrown from the attacker to the defender in an arc
        Aimed,          // the picture pops in just in front of the attacker, pointed at the defender, holds, then pops out and fades
        SkyDrop,        // the picture shoots straight UP from the attacker and leaves the window; then a second picture
                        // spawns above the defender and shoots straight DOWN onto it (Sky Attack, Fly, Bounce, Hurricane ...)
        Quake,          // BOTH sprites shake violently side to side (Earthquake, Magnitude, Fissure ...).
                        // The picture is optional: if given, it pops in on the defender during the shaking and fades at the end.
        Barrage         // several copies of the picture fly from the attacker one after another: one hits the defender
                        // dead-centre, the rest land at random spots around it (Pin Missile, Bullet Seed, Rock Blast ...)
    }

    // What the ATTACKER'S OWN SPRITE does during a move (on top of the picture animation, which is optional).
    public enum SpriteMoveKind
    {
        None,   // the sprite stays put
        Lunge,  // dashes toward the opponent, THEN the picture animation plays, then the sprite returns (contact moves)
        Hop,    // hops up and down twice while the picture plays (boosting moves)
        Shake   // shivers in place while the picture plays (Howl, Growl ...)
    }

    // How one move is animated. Image = file name inside Sprites\moves (png / gif; gifs animate).
    // Size = box size in pixels. DurationMs = 0 uses the default for the kind. ArcHeight only matters for Arc.
    // Impact / ImpactSize only matter for OnTargetImpact: the burst picture, and its size (0 = 1.5 x Size).
    // Sprite = what the attacker's own sprite does; SpriteDistance = pixels (Lunge: how far it dashes, 0 = 45% of the way
    //   to the opponent; Hop: how high, 0 = 20; Shake: intensity, 0 = 4). An empty Image makes a sprite-only move.
    // Distance only matters for Aimed: how far from the attacker's centre the picture sits (0 = just past the sprite's edge).
    //   For Aimed, draw the picture pointing RIGHT; it is rotated to face the defender. DurationMs is how long it holds.
    // SkyDrop: draw the pictures pointing DOWN. Image = the picture that goes UP (shown flipped upside down, mirrored
    //   top-to-bottom). Impact = the picture that comes DOWN, shown exactly as drawn (leave empty to reuse Image).
    //   ImpactSize = size of the falling picture (0 = same as Size). Distance = how far above the defender's centre the
    //   falling picture spawns (0 = at the top of the window). DurationMs = the whole thing: ~40% going up, ~15% gone,
    //   ~45% coming down.
    // Quake: Distance = how violent the shaking is, in pixels each way (0 = 14). DurationMs = how long it shakes.
    //   Image may be "" for shaking only. Sprite is ignored (the attacker is already shaking).
    // Sound / ImpactSound = optional audio file names inside Audio\Effects. Sound plays as the move starts;
    //   ImpactSound plays the moment the move hits:
    //     OnTarget / OnSelf / Aimed: when the picture appears     OnTargetImpact: when the burst spawns
    //     Straight / Arc: when the picture arrives                SkyDrop: when the falling picture lands
    //     Quake: as the shaking starts                            sprite-only Lunge: at the end of the dash
    //   A missing sound file is simply skipped.
    // SoundDelayMs / ImpactSoundDelayMs = optional wait (ms) before each sound plays, counted from the moment it would
    //   normally play (move start / impact). The animation never waits for it.
    // Barrage: Count = how many copies fly (default 5). Distance = how far from the defender's centre the misses can land
    //   (0 = a bit more than half the defender's size). DurationMs = each copy's flight time (default 350); copies launch
    //   90 ms apart. ImpactSound plays when the direct hit lands.
    public sealed record MoveAnimDef(MoveAnimKind Kind, string Image, int Size = 64, int DurationMs = 0, int ArcHeight = 70,
                                     string? Impact = null, int ImpactSize = 0, int Distance = 0,
                                     SpriteMoveKind Sprite = SpriteMoveKind.None, int SpriteDistance = 0,
                                     string? Sound = null, string? ImpactSound = null,
                                     int SoundDelayMs = 0, int ImpactSoundDelayMs = 0, int Count = 5);

    public static partial class Animations
    {
        // =====================================================================================
        //  PLUG IN MOVES HERE
        //
        //  One line per move (or several moves sharing one picture):
        //      RegisterMove(MoveAnimKind.Straight, "ember.png", "Ember", size: 64);
        //      RegisterMove(MoveAnimKind.Arc,      "rock.png",  "Rock Throw", size: 48, arcHeight: 90);
        //      RegisterMoves(MoveAnimKind.OnTarget, "slash.png", "Scratch", "Cut", "Slash");
        //      RegisterMoves(MoveAnimKind.OnSelf, "boost.png", "Swords Dance", "Calm Mind", "Recover");   // appears on the user
        //      RegisterMove(MoveAnimKind.OnTargetImpact, "fist.png", "Mega Punch", size: 64, impact: "hit.png");
        //      RegisterMove(MoveAnimKind.Aimed, "horn.png", "Horn Attack", size: 80, durationMs: 500, distance: 90);
        //      RegisterMove(MoveAnimKind.OnTarget, "slash.png", "Slash", sprite: SpriteMoveKind.Lunge);   // dash in, slash, return
        //      RegisterMove(MoveAnimKind.OnSelf, "boost.png", "Swords Dance", sprite: SpriteMoveKind.Hop); // boost picture + hop
        //      RegisterSpriteMove(SpriteMoveKind.Lunge, "Tackle");                                         // sprite moves only
        //      RegisterMove(MoveAnimKind.SkyDrop, "beam.png", "Bounce", size: 80);   // flipped going up, as drawn coming down
        //      RegisterMove(MoveAnimKind.SkyDrop, "flame.gif", "Sky Attack", size: 80, impact: "bolt.png", impactSize: 120);
        //      RegisterMove(MoveAnimKind.Quake, "", "Earthquake", durationMs: 1000);                  // both sprites shake
        //      RegisterMove(MoveAnimKind.Quake, "crack.png", "Fissure", size: 160, distance: 20);    // + picture, stronger
        //      RegisterMove(MoveAnimKind.Straight, "ember.png", "Ember", sound: "whoosh.wav", impactSound: "burn.wav");
        //      RegisterSpriteMove(SpriteMoveKind.Lunge, "Tackle", impactSound: "hit.wav");
        //      RegisterMove(MoveAnimKind.Quake, "", "Earthquake", sound: "rumble.wav", soundDelay: 200);   // sound 0.2s late
        //      RegisterMove(MoveAnimKind.Barrage, "seed.png", "Bullet Seed", size: 32, count: 6);          // 1 hit, 5 misses
        //      RegisterMove(MoveAnimKind.Barrage, "rock.png", "Rock Blast", size: 48, count: 4, distance: 90, durationMs: 300);
        //
        //  Pictures live in  Sprites\moves\<file>. A move that isn't listed, or whose picture file
        //  is missing, simply plays no animation (a missing impact picture just skips the burst).
        //  Move names must match the Moves table exactly (case doesn't matter).
        // =====================================================================================
        private static void RegisterAllMoveAnimations()
        {
            RegisterMove(MoveAnimKind.OnTarget, "shoe.png", "High Jump Kick", size: 100);
            RegisterMove(MoveAnimKind.OnTarget, "fist.png", "Mega Punch", size: 64, durationMs: 100, sprite: SpriteMoveKind.Lunge, spriteDistance: 400);
            RegisterMove(MoveAnimKind.OnTarget, "lightning.png", "Thunder", size: 280);
            RegisterMove(MoveAnimKind.OnTargetImpact, "fist.png", "Thunder Punch", size: 64, impact: "lightning.png", impactSize: 250, sprite: SpriteMoveKind.Lunge, spriteDistance: 400);
            //RegisterMove(MoveAnimKind.OnTargetImpact, "overheat.gif", "Overheat", size: 64, impact: "overheat.gif", impactSize: 250);
            //RegisterMove(MoveAnimKind.SkyDrop, "overheat.gif", "Overheat", size: 64, impact: "overheat.gif", impactSize: 250);
            RegisterMove(MoveAnimKind.SkyDrop, "overheat.gif", "Eruption", size: 64, impact: "overheat.gif", impactSize: 250);
            RegisterMove(MoveAnimKind.Barrage, "overheat.gif", "Overheat", size: 200, count: 5, distance: 90, durationMs: 700);
            RegisterMove(MoveAnimKind.Aimed, "waterpump.gif", "Hydro Pump", size: 400, durationMs: 2400);
            RegisterMove(MoveAnimKind.OnSelf, "sparkle.gif", "Swords Dance", size: 200, durationMs: 1200, sound: "swords.wav");
            RegisterMove(MoveAnimKind.Quake, "", "Earthquake", durationMs: 1000, sound: "groundshake.wav");
            

            // RegisterMove(MoveAnimKind.SkyDrop, "skyup.png", "Sky Attack", size: 90, durationMs: 1100, impact: "skydown.png", impactSize: 140);
            // RegisterMove(MoveAnimKind.Aimed, "horn.png", "Horn Attack", size: 80, durationMs: 500);
            // RegisterMove(MoveAnimKind.OnTargetImpact, "shoe.png", "High Jump Kick", size: 64, impact: "hit.png", impactSize: 96);
            // RegisterMove(MoveAnimKind.Straight, "ember.png", "Ember", size: 64);
            // RegisterMove(MoveAnimKind.Arc, "rock.png", "Rock Throw", size: 64);
            // RegisterMove(MoveAnimKind.OnTarget, "slash.png", "Scratch", size: 64);
            //RegisterMoves(MoveAnimKind.OnSelf, "boost.png", "Swords Dance", "Calm Mind", "Recover");
            //RegisterMove(MoveAnimKind.OnSelf, "shine.png", "Agility", size: 90, durationMs: 700);
        }

        // ---------------------------------------------------------------------------------------
        //  Everything below is the machinery; adding moves never needs changes here.
        // ---------------------------------------------------------------------------------------

        private static readonly Dictionary<string, MoveAnimDef> MoveAnimDefs = new(StringComparer.OrdinalIgnoreCase);
        private static bool moveAnimsRegistered;

        private static string MovesDir => Path.Combine(AppContext.BaseDirectory, "Sprites", "moves");

        private const int AimedPopInMs = 120;   // how long an Aimed picture takes to pop in
        private const int AimedOutMs = 200;     // how long it takes to pop out and fade after holding

        private const double QuakeStepMs = 30;  // how often the Quake shaking jumps to the other side
        private static readonly Random AnimRng = new();

        private const int BarrageStaggerMs = 90;   // gap between Barrage launches
        private const int BarrageFadeMs = 150;     // how long each Barrage copy takes to fade after landing

        public static void RegisterMove(MoveAnimKind kind, string image, string move, int size = 64, int durationMs = 0,
                                        int arcHeight = 70, string? impact = null, int impactSize = 0, int distance = 0,
                                        SpriteMoveKind sprite = SpriteMoveKind.None, int spriteDistance = 0,
                                        string? sound = null, string? impactSound = null,
                                        int soundDelay = 0, int impactSoundDelay = 0, int count = 5)
            => MoveAnimDefs[move] = new MoveAnimDef(kind, image, size, durationMs, arcHeight, impact, impactSize, distance,
                                                    sprite, spriteDistance, sound, impactSound, soundDelay, impactSoundDelay,
                                                    count);

        // A move where only the attacker's sprite moves (no picture): RegisterSpriteMove(SpriteMoveKind.Lunge, "Tackle");
        public static void RegisterSpriteMove(SpriteMoveKind sprite, string move, int spriteDistance = 0,
                                              string? sound = null, string? impactSound = null,
                                              int soundDelay = 0, int impactSoundDelay = 0)
            => MoveAnimDefs[move] = new MoveAnimDef(MoveAnimKind.OnTarget, "", Sprite: sprite, SpriteDistance: spriteDistance,
                                                    Sound: sound, ImpactSound: impactSound,
                                                    SoundDelayMs: soundDelay, ImpactSoundDelayMs: impactSoundDelay);

        // plays Audio\Effects\<file> after delayMs (0 = now) without holding up the caller
        private static void PlaySound(string? file, int delayMs)
        {
            if (string.IsNullOrEmpty(file)) return;
            if (delayMs <= 0) { PlaySound(file); return; }
            _ = PlaySoundLaterAsync(file, delayMs);   // fire and forget: the animation keeps going
        }

        private static async Task PlaySoundLaterAsync(string file, int delayMs)
        {
            await Task.Delay(delayMs);   // resumes on the UI thread, like the rest of the animation code
            PlaySound(file);
        }

        // plays Audio\Effects\<file>; does nothing if no file was given or it doesn't exist
        private static void PlaySound(string? file)
        {
            if (string.IsNullOrEmpty(file)) return;
            string p = Path.Combine(AppContext.BaseDirectory, "Audio", "Effects", file);
            if (!File.Exists(p)) return;
            try { BgPlayer.playAudio(p); }
            catch (Exception) { }   // a sound that fails to play must never break the animation
        }

        // several moves with the same picture AND the same sprite motion
        public static void RegisterMoves(MoveAnimKind kind, string image, SpriteMoveKind sprite, params string[] moves)
        {
            foreach (var m in moves) RegisterMove(kind, image, m, sprite: sprite);
        }

        // ---- the attacker's own sprite ----
        // A see-through copy of a sprite (same picture, same spot), shown on top; the real sprite is hidden meanwhile.
        private static SeeThroughPictureBox? MakeSpriteStandIn(Control sprite)
        {
            if (sprite is not PictureBox src || src.Image == null || src.Parent == null) return null;
            var d = new SeeThroughPictureBox { Bounds = src.Bounds, SizeMode = src.SizeMode, Image = src.Image, Enabled = false };
            src.Parent.Controls.Add(d);
            d.BringToFront();
            src.Visible = false;
            return d;
        }

        private const int LungeOutMs = 160, LungeBackMs = 220;

        // where a Lunge ends up, relative to the sprite's home spot: toward the opponent, 'distance' px (0 = 45% of the gap)
        private static Point LungeOffset(Point from, Point to, int distance)
        {
            double dx = to.X - from.X, dy = to.Y - from.Y, len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 1) return Point.Empty;
            double d = Math.Min(distance > 0 ? distance : len * 0.45, len);
            return new Point((int)(dx / len * d), (int)(dy / len * d));
        }

        // moves the sprite from home + offset*k0 to home + offset*k1 (k = 0 home, 1 fully lunged), eased
        private static Task SlideSpriteAsync(Control box, Point home, Point offset, double k0, double k1, int ms) =>
            TweenAsync(ms, t =>
            {
                double e = 1 - Math.Pow(1 - t, 3);                 // ease-out
                double k = k0 + (k1 - k0) * e;
                box.Location = new Point(home.X + (int)(offset.X * k), home.Y + (int)(offset.Y * k));
            });

        // Hop / Shake: motion that plays while the picture animation runs
        private static Task SelfMotionAsync(SpriteMoveKind kind, Control box, Point home, int distance, int ms)
        {
            if (kind == SpriteMoveKind.Shake) return ShakeAsync(box, distance > 0 ? distance : 4, ms);
            int height = distance > 0 ? distance : 20;
            return TweenAsync(ms, t =>
                box.Location = new Point(home.X, home.Y - (int)(height * Math.Abs(Math.Sin(t * Math.PI * 2)))));   // two hops
        }

        public static void RegisterMoves(MoveAnimKind kind, string image, params string[] moves)
        {
            foreach (var m in moves) RegisterMove(kind, image, m);
        }

        // same, with a size for all of them:  RegisterMoves(MoveAnimKind.OnTarget, "slash.png", 80, "Scratch", "Cut");
        public static void RegisterMoves(MoveAnimKind kind, string image, int size, params string[] moves)
        {
            foreach (var m in moves) RegisterMove(kind, image, m, size: size);
        }

        private static int DefaultDuration(MoveAnimKind kind) => kind switch
        {
            MoveAnimKind.OnTarget => 450,
            MoveAnimKind.OnSelf => 450,
            MoveAnimKind.OnTargetImpact => 700,
            MoveAnimKind.Straight => 350,
            MoveAnimKind.Aimed => 600,
            MoveAnimKind.SkyDrop => 1000,
            MoveAnimKind.Quake => 900,
            MoveAnimKind.Barrage => 350,   // per copy
            _ => 500
        };

        /// <summary>
        /// Plays the animation registered for moveName from attackerBox (the attacker's sprite) to defenderBox.
        /// Returns false, having done nothing, if the move has no animation or its picture file is missing.
        /// </summary>
        public static async Task<bool> PlayMoveAsync(string? moveName, Control attackerBox, Control defenderBox)
        {
            if (string.IsNullOrEmpty(moveName)) return false;
            if (!moveAnimsRegistered) { moveAnimsRegistered = true; RegisterAllMoveAnimations(); }
            if (!MoveAnimDefs.TryGetValue(moveName, out var def)) return false;

            string path = Path.Combine(MovesDir, def.Image);
            var host = defenderBox.Parent;
            bool noPicture = string.IsNullOrEmpty(def.Image);
            if (!noPicture && !File.Exists(path))
            {
                if (def.Sprite == SpriteMoveKind.None && def.Kind != MoveAnimKind.Quake) return false;   // nothing to show at all
                noPicture = true;                                      // picture missing: still do the sprite motion
            }
            if (host == null || attackerBox.Parent == null) return false;

            // centres of both sprites, in the coordinates of the panel the animation boxes will live in
            Point Center(Control c) =>
                host.PointToClient(c.Parent!.PointToScreen(new Point(c.Left + c.Width / 2, c.Top + c.Height / 2)));
            Point from = Center(attackerBox), to = Center(defenderBox);

            int size = Math.Max(10, def.Size);
            int ms = def.DurationMs > 0 ? def.DurationMs : DefaultDuration(def.Kind);

            // every box created for this animation, so they can all be cleaned up at the end
            var boxes = new List<SeeThroughPictureBox>();

            SeeThroughPictureBox NewBox(string file, int boxSize)
            {
                var b = new SeeThroughPictureBox
                {
                    Size = new Size(boxSize, boxSize),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Enabled = false,
                    Visible = false,
                    Image = Image.FromFile(file)       // gifs animate by themselves
                };
                host.Controls.Add(b);
                b.BringToFront();
                boxes.Add(b);
                return b;
            }

            static void PlaceCentred(Control box, double cx, double cy, int w, int h)
                => box.Bounds = new Rectangle((int)cx - w / 2, (int)cy - h / 2, w, h);

            // goes 1 -> 0 between start and the end of the animation (t in 0..1)
            static float FadeAfter(double t, double start)
                => (float)Math.Clamp(1 - (t - start) / (1 - start), 0, 1);

            Point home = attackerBox.Location;
            Point lunge = def.Sprite == SpriteMoveKind.Lunge ? LungeOffset(from, to, def.SpriteDistance) : Point.Empty;

            // A plain sprite PictureBox can't draw over (or under) the other sprite: where they overlap it would cut a
            // hole in it. So while the sprite moves, a see-through stand-in (drawn on top, painting the sprites under it)
            // takes its place, and the real sprite is hidden until the motion is over.
            bool spriteWasVisible = attackerBox.Visible;
            SeeThroughPictureBox? actor = def.Sprite != SpriteMoveKind.None ? MakeSpriteStandIn(attackerBox) : null;
            Control mover = actor ?? attackerBox;

            void EndSpriteMotion()
            {
                attackerBox.Location = home;
                if (actor == null) return;
                attackerBox.Visible = spriteWasVisible;
                attackerBox.Parent?.Controls.Remove(actor);
                actor.Image = null;     // the picture belongs to the real sprite: the stand-in must not take it along
                actor.Dispose();
            }

            void DisposeBoxes()
            {
                foreach (var b in boxes)
                {
                    host.Controls.Remove(b);
                    var img = b.Image;
                    b.Dispose();        // stops the gif animation first...
                    img?.Dispose();     // ...so the animator never touches a disposed image
                }
                boxes.Clear();
            }

            // the impact sound plays once, at the moment the move hits
            bool impactPlayed = false;
            void Impact()
            {
                if (impactPlayed) return;
                impactPlayed = true;
                PlaySound(def.ImpactSound, def.ImpactSoundDelayMs);
            }

            PlaySound(def.Sound, def.SoundDelayMs);   // the move starts

            // Quake: both sprites shake violently side to side (optional picture on the defender)
            if (def.Kind == MoveAnimKind.Quake)
            {
                Point atkHome = mover.Location, defHome = defenderBox.Location;
                int amp = def.Distance > 0 ? def.Distance : 14;
                SeeThroughPictureBox? qpb = null;
                try
                {
                    if (!noPicture)
                    {
                        qpb = NewBox(path, size);
                        PlaceCentred(qpb, to.X, to.Y, 1, 1);
                        qpb.Visible = true;
                    }

                    int lastStep = -1, dir = 1;
                    Impact();
                    await TweenAsync(ms, t =>
                    {
                        int step = (int)(t * ms / QuakeStepMs);
                        if (step != lastStep)
                        {
                            lastStep = step;
                            dir = -dir;
                            double env = t < 0.8 ? 1.0 : (1 - t) / 0.2;   // full strength, dying down over the last 20%
                            // the two sprites jerk in opposite directions, each by a slightly random amount
                            int dxA = (int)(dir * amp * env * (0.6 + 0.4 * AnimRng.NextDouble()));
                            int dxD = (int)(-dir * amp * env * (0.6 + 0.4 * AnimRng.NextDouble()));
                            mover.Location = new Point(atkHome.X + dxA, atkHome.Y);
                            defenderBox.Location = new Point(defHome.X + dxD, defHome.Y);
                        }

                        if (qpb != null)
                        {
                            double s = EaseOutBack(Math.Min(1.0, t / 0.2));
                            int w = Math.Max(1, (int)(size * s));
                            PlaceCentred(qpb, to.X, to.Y, w, w);
                            qpb.Opacity = FadeAfter(t, 0.7);
                            qpb.Invalidate();
                        }
                    });
                }
                finally
                {
                    defenderBox.Location = defHome;
                    EndSpriteMotion();
                    DisposeBoxes();
                }
                return true;
            }

            // sprite-only move (no picture): just the attacker's motion
            if (noPicture)
            {
                try
                {
                    if (def.Sprite == SpriteMoveKind.Lunge)
                    {
                        await SlideSpriteAsync(mover, home, lunge, 0, 1, LungeOutMs);
                        Impact();
                        await Task.Delay(60);
                        await SlideSpriteAsync(mover, home, lunge, 1, 0, LungeBackMs);
                    }
                    else
                    {
                        Impact();
                        await SelfMotionAsync(def.Sprite, mover, home, def.SpriteDistance, Math.Max(ms, 400));
                    }
                }
                finally { EndSpriteMotion(); }
                return true;
            }

            var pb = NewBox(path, size);
            Task spriteTask = Task.CompletedTask;

            try
            {
                if (def.Sprite == SpriteMoveKind.Lunge)
                {
                    await SlideSpriteAsync(mover, home, lunge, 0, 1, LungeOutMs);   // dash in first...
                    from = new Point(from.X + lunge.X, from.Y + lunge.Y);                 // ...pictures that start at the attacker start from here
                }
                else if (def.Sprite != SpriteMoveKind.None)
                    spriteTask = SelfMotionAsync(def.Sprite, mover, home, def.SpriteDistance, ms);   // runs alongside the picture

                switch (def.Kind)
                {
                    case MoveAnimKind.OnTarget:
                    case MoveAnimKind.OnSelf when def.Impact == null:   // (OnSelf with an impact picture is handled by the impact case below)
                        {
                            // OnTarget lands on the defender, OnSelf on the attacker
                            Point spot = def.Kind == MoveAnimKind.OnSelf ? from : to;
                            PlaceCentred(pb, spot.X, spot.Y, 1, 1);
                            pb.Visible = true;
                            Impact();
                            await TweenAsync(ms, t =>
                            {
                                // pops in during the first quarter (overshoots a little), then stays until it is removed
                                double s = EaseOutBack(Math.Min(1.0, t / 0.25));
                                int w = Math.Max(1, (int)(size * s));
                                PlaceCentred(pb, spot.X, spot.Y, w, w);
                                pb.Invalidate();   // keeps an animated sprite underneath moving while the box sits still
                            });
                        }
                        break;

                    case MoveAnimKind.OnSelf when def.Impact != null:   // OnSelf only gets an impact burst if one was asked for
                    case MoveAnimKind.OnTargetImpact:
                        {
                            const double impactAt = 0.3;   // fraction of the animation when the hit lands
                            Point spot = def.Kind == MoveAnimKind.OnSelf ? from : to;   // the burst lands on the user for OnSelf

                            string? impactPath = def.Impact == null ? null : Path.Combine(MovesDir, def.Impact);
                            if (impactPath != null && !File.Exists(impactPath)) impactPath = null;
                            int impactSize = Math.Max(10, def.ImpactSize > 0 ? def.ImpactSize : (int)(size * 1.5));
                            SeeThroughPictureBox? burst = null;

                            PlaceCentred(pb, spot.X, spot.Y, 1, 1);
                            pb.Visible = true;
                            await TweenAsync(ms, t =>
                            {
                                // main picture: pops in until impact, holds, then fades out over the second half
                                double s = EaseOutBack(Math.Min(1.0, t / impactAt));
                                int w = Math.Max(1, (int)(size * s));
                                PlaceCentred(pb, spot.X, spot.Y, w, w);
                                pb.Opacity = FadeAfter(t, 0.5);
                                pb.Invalidate();

                                if (t >= impactAt) Impact();

                                // burst: spawns on impact (on top), pops out, then fades away
                                if (t >= impactAt && impactPath != null)
                                {
                                    if (burst == null)
                                    {
                                        burst = NewBox(impactPath, impactSize);
                                        burst.Visible = true;
                                    }
                                    double u = (t - impactAt) / (1 - impactAt);      // 0..1 over the burst's life
                                    double bs = EaseOutBack(Math.Min(1.0, u / 0.4));
                                    int bw = Math.Max(1, (int)(impactSize * bs));
                                    PlaceCentred(burst, spot.X, spot.Y, bw, bw);
                                    burst.Opacity = FadeAfter(u, 0.35);
                                    burst.Invalidate();
                                }
                            });
                            break;
                        }

                    case MoveAnimKind.Aimed:
                        {
                            // direction from attacker to defender
                            double dx = to.X - from.X, dy = to.Y - from.Y;
                            double len = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                            double ux = dx / len, uy = dy / len;

                            // sit just in front of the attacker, along that direction
                            double dist = def.Distance > 0 ? def.Distance : attackerBox.Width / 2.0 + size / 2.0;
                            double cx = from.X + ux * dist, cy = from.Y + uy * dist;

                            // the box is a bit bigger than the picture so the corners aren't cut off when rotated
                            int box = (int)Math.Ceiling(size * Math.Sqrt(2));
                            pb.Rotation = (float)(Math.Atan2(dy, dx) * 180 / Math.PI);
                            pb.ContentScale = (float)(1 / Math.Sqrt(2));

                            PlaceCentred(pb, cx, cy, 1, 1);
                            pb.Visible = true;
                            Impact();

                            // pop in, then hold for the set duration
                            double popIn = Math.Min(1.0, (double)AimedPopInMs / ms);
                            await TweenAsync(ms, t =>
                            {
                                double s = EaseOutBack(Math.Min(1.0, t / popIn));
                                int w = Math.Max(1, (int)(box * s));
                                PlaceCentred(pb, cx, cy, w, w);
                                pb.Invalidate();
                            });

                            // pop out: grows a little while fading away
                            await TweenAsync(AimedOutMs, t =>
                            {
                                int w = Math.Max(1, (int)(box * (1 + 0.3 * t)));
                                PlaceCentred(pb, cx, cy, w, w);
                                pb.Opacity = (float)(1 - t);
                                pb.Invalidate();
                            });
                            break;
                        }

                    case MoveAnimKind.SkyDrop:
                        {
                            int riseMs = Math.Max(1, (int)(ms * 0.40));
                            int gapMs = (int)(ms * 0.15);
                            int fallMs = Math.Max(1, ms - riseMs - gapMs);
                            const int SkyDropOutMs = 160;   // fade after landing

                            // 1) shoots straight up from the attacker until it is fully past the top of the window
                            double riseStartY = from.Y, riseEndY = -size;   // centre a whole box above the top edge
                            pb.FlipVertical = true;                          // upside-down mirror on the way up
                            PlaceCentred(pb, from.X, riseStartY, size, size);
                            pb.Visible = true;
                            await TweenAsync(riseMs, t =>
                            {
                                double e = t * t;                            // ease-in: accelerates upward
                                PlaceCentred(pb, from.X, riseStartY + (riseEndY - riseStartY) * e, size, size);
                                pb.Invalidate();
                            });
                            pb.Visible = false;
                            if (gapMs > 0) await Task.Delay(gapMs);         // a beat with nothing on screen

                            // 2) the falling picture: the impact picture if there is one, else the same picture again
                            string dropPath = path;
                            if (def.Impact != null)
                            {
                                string p = Path.Combine(MovesDir, def.Impact);
                                if (File.Exists(p)) dropPath = p;
                            }
                            int dropSize = Math.Max(10, def.ImpactSize > 0 ? def.ImpactSize : size);
                            var drop = NewBox(dropPath, dropSize);           // shown exactly as drawn

                            // spawns above the defender (at the top of the window by default), never below its top edge
                            double dropTopY = def.Distance > 0 ? to.Y - def.Distance : dropSize / 2.0;
                            dropTopY = Math.Min(dropTopY, to.Y - defenderBox.Height / 2.0);
                            double popIn = Math.Min(0.25, 100.0 / fallMs);  // quick pop-in, then the dive

                            PlaceCentred(drop, to.X, dropTopY, 1, 1);
                            drop.Visible = true;
                            await TweenAsync(fallMs, t =>
                            {
                                if (t < popIn)
                                {
                                    double s = EaseOutBack(t / popIn);
                                    int w = Math.Max(1, (int)(dropSize * s));
                                    PlaceCentred(drop, to.X, dropTopY, w, w);
                                }
                                else
                                {
                                    double u = (t - popIn) / (1 - popIn);
                                    double e = u * u * u;                    // ease-in: slams down
                                    PlaceCentred(drop, to.X, dropTopY + (to.Y - dropTopY) * e, dropSize, dropSize);
                                }
                                drop.Invalidate();
                            });
                            Impact();   // landed

                            // 3) on the defender: grows a little while fading away
                            await TweenAsync(SkyDropOutMs, t =>
                            {
                                int w = Math.Max(1, (int)(dropSize * (1 + 0.25 * t)));
                                PlaceCentred(drop, to.X, to.Y, w, w);
                                drop.Opacity = (float)(1 - t);
                                drop.Invalidate();
                            });
                            break;
                        }

                    case MoveAnimKind.Barrage:
                        {
                            int count = Math.Max(1, def.Count);
                            double spread = def.Distance > 0 ? def.Distance
                                                             : Math.Max(defenderBox.Width, defenderBox.Height) * 0.6;
                            int direct = AnimRng.Next(count);   // which copy hits dead-centre

                            // one box per copy (pb is the first), each with its own landing spot
                            var shots = new SeeThroughPictureBox[count];
                            var targets = new PointF[count];
                            for (int i = 0; i < count; i++)
                            {
                                shots[i] = i == 0 ? pb : NewBox(path, size);
                                if (i == direct)
                                    targets[i] = to;
                                else
                                {
                                    // a random spot around the defender, not too close to the centre so it reads as a miss
                                    double a = AnimRng.NextDouble() * Math.PI * 2;
                                    double r = spread * (0.45 + 0.55 * AnimRng.NextDouble());
                                    targets[i] = new PointF((float)(to.X + Math.Cos(a) * r), (float)(to.Y + Math.Sin(a) * r));
                                }
                            }

                            int total = (count - 1) * BarrageStaggerMs + ms + BarrageFadeMs;
                            await TweenAsync(total, t =>
                            {
                                double now = t * total;
                                for (int i = 0; i < count; i++)
                                {
                                    var b = shots[i];
                                    double lt = now - i * BarrageStaggerMs;   // this copy's own clock
                                    if (lt < 0) continue;                    // not launched yet

                                    if (lt < ms)
                                    {
                                        // flying from the attacker to its spot
                                        double k = lt / ms;
                                        PlaceCentred(b, from.X + (targets[i].X - from.X) * k,
                                                        from.Y + (targets[i].Y - from.Y) * k, size, size);
                                        b.Visible = true;
                                    }
                                    else if (lt < ms + BarrageFadeMs)
                                    {
                                        // landed: grows a little while fading away
                                        if (i == direct) Impact();
                                        double u = (lt - ms) / BarrageFadeMs;
                                        int w = Math.Max(1, (int)(size * (1 + 0.4 * u)));
                                        PlaceCentred(b, targets[i].X, targets[i].Y, w, w);
                                        b.Opacity = (float)(1 - u);
                                        b.Visible = true;
                                    }
                                    else
                                    {
                                        if (i == direct) Impact();
                                        b.Visible = false;
                                    }
                                    b.Invalidate();
                                }
                            });
                            Impact();   // in case the frames skipped past the direct hit
                            break;
                        }

                    case MoveAnimKind.Straight:
                        PlaceCentred(pb, from.X, from.Y, size, size);
                        pb.Visible = true;
                        await TweenAsync(ms, t =>
                            PlaceCentred(pb, from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t, size, size));
                        Impact();   // arrived
                        break;

                    case MoveAnimKind.Arc:
                        PlaceCentred(pb, from.X, from.Y, size, size);
                        pb.Visible = true;
                        await TweenAsync(ms, t =>
                            PlaceCentred(pb, from.X + (to.X - from.X) * t,
                                         from.Y + (to.Y - from.Y) * t - 4 * def.ArcHeight * t * (1 - t),
                                         size, size));
                        Impact();   // arrived
                        break;
                }

                if (def.Sprite == SpriteMoveKind.Lunge)
                    await SlideSpriteAsync(mover, home, lunge, 1, 0, LungeBackMs);   // ...then the sprite returns
                await spriteTask;
            }
            finally
            {
                EndSpriteMotion();
                DisposeBoxes();
            }
            return true;
        }
    }

    /// <summary>
    /// A PictureBox that is really see-through, and can fade and rotate. WinForms' Color.Transparent only paints the
    /// parent's background behind a control, so sibling controls under it (like a Pokémon sprite) get covered
    /// by a rectangle. This one also paints every sibling that sits beneath it before drawing its image,
    /// and draws its image at Opacity (0 = invisible, 1 = solid), turned by Rotation degrees (clockwise),
    /// fitted into ContentScale of the box (1 = fills it, like Zoom).
    /// </summary>
    internal sealed class SeeThroughPictureBox : PictureBox
    {
        private float opacity = 1f;
        private float rotation;
        private float contentScale = 1f;

        public SeeThroughPictureBox()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Opacity
        {
            get => opacity;
            set
            {
                value = Math.Clamp(value, 0f, 1f);
                if (value == opacity) return;
                opacity = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Rotation
        {
            get => rotation;
            set
            {
                if (value == rotation) return;
                rotation = value;
                Invalidate();
            }
        }

        private bool flipVertical;

        // mirrors the picture top-to-bottom (not the same as turning it 180°, which also swaps left and right)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool FlipVertical
        {
            get => flipVertical;
            set
            {
                if (value == flipVertical) return;
                flipVertical = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float ContentScale
        {
            get => contentScale;
            set
            {
                value = Math.Clamp(value, 0.01f, 1f);
                if (value == contentScale) return;
                contentScale = value;
                Invalidate();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);              // the parent's background

            var parent = Parent;
            if (parent == null) return;

            // In Controls, index 0 is the top of the z-order, so everything after us is underneath.
            // Draw those from the bottom up so they stack the way they appear on screen.
            int myIndex = parent.Controls.GetChildIndex(this);
            for (int i = parent.Controls.Count - 1; i > myIndex; i--)
            {
                var c = parent.Controls[i];
                if (!c.Visible || c.Width <= 0 || c.Height <= 0 || !c.Bounds.IntersectsWith(Bounds)) continue;

                using var bmp = new Bitmap(c.Width, c.Height);
                c.DrawToBitmap(bmp, new Rectangle(Point.Empty, c.Size));
                e.Graphics.DrawImage(bmp, c.Left - Left, c.Top - Top);
            }
        }

        // ---- gif animation -------------------------------------------------------------------
        // PictureBox only animates gifs while Enabled, and these boxes are disabled so they never
        // take clicks. So this box runs the gif animation itself.

        private Image? animating;

        private void StartAnimating()
        {
            var img = Image;
            if (img == animating) return;
            StopAnimating();
            if (img != null && ImageAnimator.CanAnimate(img))
            {
                ImageAnimator.Animate(img, OnFrameChanged);
                animating = img;
            }
        }

        private void StopAnimating()
        {
            if (animating == null) return;
            ImageAnimator.StopAnimate(animating, OnFrameChanged);
            animating = null;
        }

        // called on the animator's thread whenever the gif should move to its next frame
        private void OnFrameChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke((Action)Invalidate); }
            catch (InvalidOperationException) { }   // handle went away between the check and the call
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) StopAnimating();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            StartAnimating();
            var img = Image;
            if (img == null || (opacity >= 1f && rotation == 0f && contentScale >= 1f && !flipVertical)) { base.OnPaint(pe); return; }
            if (opacity <= 0f) return;

            ImageAnimator.UpdateFrames(img);        // keep gifs on the right frame

            // same fit as PictureBoxSizeMode.Zoom (aspect kept), inside ContentScale of the box
            float aw = ClientSize.Width * contentScale, ah = ClientSize.Height * contentScale;
            float scale = Math.Min(aw / img.Width, ah / img.Height);
            int w = (int)(img.Width * scale), h = (int)(img.Height * scale);

            var g = pe.Graphics;
            var state = g.Save();
            try
            {
                // rotate around the centre of the box
                g.TranslateTransform(ClientSize.Width / 2f, ClientSize.Height / 2f);
                g.RotateTransform(rotation);
                if (flipVertical) g.ScaleTransform(1f, -1f);   // mirror top-to-bottom around the centre
                var dest = new Rectangle(-w / 2, -h / 2, w, h);

                if (opacity >= 1f)
                {
                    g.DrawImage(img, dest);
                }
                else
                {
                    using var attrs = new ImageAttributes();
                    attrs.SetColorMatrix(new ColorMatrix { Matrix33 = opacity });   // scales the alpha channel
                    g.DrawImage(img, dest, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, attrs);
                }
            }
            finally
            {
                g.Restore(state);
            }
        }
    }
}
