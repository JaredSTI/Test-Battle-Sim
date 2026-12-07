using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test.Animation
{
    // The ways a move can be animated.
    public enum MoveAnimKind
    {
        OnTarget,       // the picture appears on the defender (pops in, stays a moment)
        OnTargetImpact, // like OnTarget, but on impact a second picture bursts out and fades, and the first fades too
        Straight,       // the picture flies in a straight line from the attacker to the defender
        Arc,            // the picture is thrown from the attacker to the defender in an arc
        Aimed           // the picture pops in just in front of the attacker, pointed at the defender, holds, then pops out and fades
    }

    // How one move is animated. Image = file name inside Sprites\moves (png / gif; gifs animate).
    // Size = box size in pixels. DurationMs = 0 uses the default for the kind. ArcHeight only matters for Arc.
    // Impact / ImpactSize only matter for OnTargetImpact: the burst picture, and its size (0 = 1.5 x Size).
    // Distance only matters for Aimed: how far from the attacker's centre the picture sits (0 = just past the sprite's edge).
    //   For Aimed, draw the picture pointing RIGHT; it is rotated to face the defender. DurationMs is how long it holds.
    public sealed record MoveAnimDef(MoveAnimKind Kind, string Image, int Size = 64, int DurationMs = 0, int ArcHeight = 70,
                                     string? Impact = null, int ImpactSize = 0, int Distance = 0);

    public static partial class Animations
    {
        // =====================================================================================
        //  PLUG IN MOVES HERE
        //
        //  One line per move (or several moves sharing one picture):
        //      RegisterMove(MoveAnimKind.Straight, "ember.png", "Ember", size: 64);
        //      RegisterMove(MoveAnimKind.Arc,      "rock.png",  "Rock Throw", size: 48, arcHeight: 90);
        //      RegisterMoves(MoveAnimKind.OnTarget, "slash.png", "Scratch", "Cut", "Slash");
        //      RegisterMove(MoveAnimKind.OnTargetImpact, "fist.png", "Mega Punch", size: 64, impact: "hit.png");
        //      RegisterMove(MoveAnimKind.Aimed, "horn.png", "Horn Attack", size: 80, durationMs: 500, distance: 90);
        //
        //  Pictures live in  Sprites\moves\<file>. A move that isn't listed, or whose picture file
        //  is missing, simply plays no animation (a missing impact picture just skips the burst).
        //  Move names must match the Moves table exactly (case doesn't matter).
        // =====================================================================================
        private static void RegisterAllMoveAnimations()
        {
            RegisterMove(MoveAnimKind.OnTarget, "shoe.png", "High Jump Kick", size: 100);
            RegisterMove(MoveAnimKind.OnTarget, "fist.png", "Mega Punch", size: 64);
            RegisterMove(MoveAnimKind.OnTarget, "lightning.png", "Thunder", size: 280);
            RegisterMove(MoveAnimKind.OnTargetImpact, "fist.png", "Thunder Punch", size: 64, impact: "lightning.png", impactSize: 250);
            RegisterMove(MoveAnimKind.OnTargetImpact, "overheat.gif", "Overheat", size: 64, impact: "overheat.gif", impactSize: 250);
            RegisterMove(MoveAnimKind.Aimed, "waterpump.gif", "Hydro Pump", size: 400, durationMs: 2400);
            // RegisterMove(MoveAnimKind.Aimed, "horn.png", "Horn Attack", size: 80, durationMs: 500);
            // RegisterMove(MoveAnimKind.OnTargetImpact, "shoe.png", "High Jump Kick", size: 64, impact: "hit.png", impactSize: 96);
            // RegisterMove(MoveAnimKind.Straight, "ember.png", "Ember", size: 64);
            // RegisterMove(MoveAnimKind.Arc, "rock.png", "Rock Throw", size: 64);
            // RegisterMove(MoveAnimKind.OnTarget, "slash.png", "Scratch", size: 64);
        }

        // ---------------------------------------------------------------------------------------
        //  Everything below is the machinery; adding moves never needs changes here.
        // ---------------------------------------------------------------------------------------

        private static readonly Dictionary<string, MoveAnimDef> MoveAnimDefs = new(StringComparer.OrdinalIgnoreCase);
        private static bool moveAnimsRegistered;

        private static string MovesDir => Path.Combine(AppContext.BaseDirectory, "Sprites", "moves");

        private const int AimedPopInMs = 120;   // how long an Aimed picture takes to pop in
        private const int AimedOutMs = 200;     // how long it takes to pop out and fade after holding

        public static void RegisterMove(MoveAnimKind kind, string image, string move, int size = 64, int durationMs = 0,
                                        int arcHeight = 70, string? impact = null, int impactSize = 0, int distance = 0)
            => MoveAnimDefs[move] = new MoveAnimDef(kind, image, size, durationMs, arcHeight, impact, impactSize, distance);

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
            MoveAnimKind.OnTargetImpact => 700,
            MoveAnimKind.Straight => 350,
            MoveAnimKind.Aimed => 600,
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
            if (!File.Exists(path) || host == null || attackerBox.Parent == null) return false;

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

            var pb = NewBox(path, size);

            try
            {
                switch (def.Kind)
                {
                    case MoveAnimKind.OnTarget:
                        PlaceCentred(pb, to.X, to.Y, 1, 1);
                        pb.Visible = true;
                        await TweenAsync(ms, t =>
                        {
                            // pops in during the first quarter (overshoots a little), then stays until it is removed
                            double s = EaseOutBack(Math.Min(1.0, t / 0.25));
                            int w = Math.Max(1, (int)(size * s));
                            PlaceCentred(pb, to.X, to.Y, w, w);
                            pb.Invalidate();   // keeps an animated sprite underneath moving while the box sits still
                        });
                        break;

                    case MoveAnimKind.OnTargetImpact:
                        {
                            const double impactAt = 0.3;   // fraction of the animation when the hit lands

                            string? impactPath = def.Impact == null ? null : Path.Combine(MovesDir, def.Impact);
                            if (impactPath != null && !File.Exists(impactPath)) impactPath = null;
                            int impactSize = Math.Max(10, def.ImpactSize > 0 ? def.ImpactSize : (int)(size * 1.5));
                            SeeThroughPictureBox? burst = null;

                            PlaceCentred(pb, to.X, to.Y, 1, 1);
                            pb.Visible = true;
                            await TweenAsync(ms, t =>
                            {
                                // main picture: pops in until impact, holds, then fades out over the second half
                                double s = EaseOutBack(Math.Min(1.0, t / impactAt));
                                int w = Math.Max(1, (int)(size * s));
                                PlaceCentred(pb, to.X, to.Y, w, w);
                                pb.Opacity = FadeAfter(t, 0.5);
                                pb.Invalidate();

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
                                    PlaceCentred(burst, to.X, to.Y, bw, bw);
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

                    case MoveAnimKind.Straight:
                        PlaceCentred(pb, from.X, from.Y, size, size);
                        pb.Visible = true;
                        await TweenAsync(ms, t =>
                            PlaceCentred(pb, from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t, size, size));
                        break;

                    case MoveAnimKind.Arc:
                        PlaceCentred(pb, from.X, from.Y, size, size);
                        pb.Visible = true;
                        await TweenAsync(ms, t =>
                            PlaceCentred(pb, from.X + (to.X - from.X) * t,
                                         from.Y + (to.Y - from.Y) * t - 4 * def.ArcHeight * t * (1 - t),
                                         size, size));
                        break;
                }
            }
            finally
            {
                foreach (var b in boxes)
                {
                    host.Controls.Remove(b);
                    var img = b.Image;
                    b.Dispose();        // stops the gif animation first...
                    img?.Dispose();     // ...so the animator never touches a disposed image
                }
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
            if (img == null || (opacity >= 1f && rotation == 0f && contentScale >= 1f)) { base.OnPaint(pe); return; }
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
