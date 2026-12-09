using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Test.Music;

namespace Test.Animation
{
    public static partial class Animations
    {
        public static void animationImpact(string type, Point position)
        {
            if (type.Equals("SMALL"))
            {

            }
            else if (type.Equals("HEAVY"))
            {

            }
        }
        public static void animationFaint(Point position)
        {

        }
        public static void animationPoison(Point position)
        {

        }
        public static void animationParalyze(Point position)
        {

        }
        public static void animationSleep(Point position)
        {

        }
        public static void animationBurn(Point position)
        {

        }
        public static void animationSwitchIn(Point position)
        {

        }
        public static async Task ShakeAsync(Control ctrl, int intensity = 6, int durationMs = 400)
        {
            Point origin = ctrl.Location;
            var rng = new Random();
            var end = DateTime.UtcNow.AddMilliseconds(durationMs);

            while (DateTime.UtcNow < end)
            {
                ctrl.Location = new Point(
                    origin.X + rng.Next(-intensity, intensity * 5),
                    origin.Y); // Removed the random offset on Y
                await Task.Delay(16);   // ~60 fps
            }

            ctrl.Location = origin;     // always snap back
        }


        // ---- Animations the windows play when the engine reports an event (see BattleEngine.Emit) ----
        private const int SlideDistance = 170;   // a bit more than the arena panel is tall, so a sprite fully leaves / enters the view

        private static async Task MoveYAsync(Control box, int fromY, int toY, int ms)
        {
            int steps = Math.Max(1, ms / 16);
            for (int i = 1; i <= steps; i++)
            {
                double t = (double)i / steps;
                t = 1 - Math.Pow(1 - t, 3);                       // ease-out
                box.Top = fromY + (int)((toY - fromY) * t);
                await Task.Delay(16);
            }
            box.Top = toY;
        }

        // Time-based tween: calls step(t) with t going 0 -> 1 over ms milliseconds (speed doesn't depend on timer ticks).
        private static async Task TweenAsync(int ms, Action<double> step)
        {
            var sw = Stopwatch.StartNew();
            while (true)
            {
                double t = Math.Min(1.0, sw.ElapsedMilliseconds / (double)ms);
                step(t);
                if (t >= 1.0) break;
                await Task.Delay(16);
            }
        }

        // Overshoots past 1 and settles back: this is what makes the "pop".
        private static double EaseOutBack(double t)
        {
            const double c1 = 1.70158, c3 = c1 + 1;
            double u = t - 1;
            return 1 + c3 * u * u * u + c1 * u * u;
        }

        // Loaded once and shared by both ball boxes (never disposed on purpose). Returns null if the file is missing.
        private static Image? ballImage;
        private static Image? GetBallImage()
        {
            if (ballImage == null)
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Sprites", "Items", "ball.png");
                if (File.Exists(path)) ballImage = Image.FromFile(path);
            }
            return ballImage;
        }

        // ---- ball spin ----
        // A PictureBox can't rotate, so each frame the ball picture is redrawn rotated into a fresh bitmap.
        const double BallSpins = 2;   // full turns during the 500 ms flight

        private static void SpinBall(PictureBox ball, Image? src, double degrees)
        {
            if (src == null) return;
            int w = Math.Max(1, ball.Width), h = Math.Max(1, ball.Height);
            var bmp = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.TranslateTransform(w / 2f, h / 2f);
                g.RotateTransform((float)degrees);           // positive = clockwise
                g.TranslateTransform(-w / 2f, -h / 2f);
                double scale = Math.Min((double)w / src.Width, (double)h / src.Height);   // keep the aspect ratio, like Zoom
                int dw = Math.Max(1, (int)(src.Width * scale)), dh = Math.Max(1, (int)(src.Height * scale));
                g.DrawImage(src, (w - dw) / 2, (h - dh) / 2, dw, dh);
            }
            var prev = ball.Image;
            ball.Image = bmp;
            if (prev != null && prev != src) prev.Dispose();   // never dispose the shared ball picture
        }

        // Puts the plain (unrotated) ball picture back and frees the last rotated frame.
        private static void EndBallSpin(PictureBox ball, Image? src)
        {
            var prev = ball.Image;
            ball.Image = src;
            if (prev != null && prev != src) prev.Dispose();
        }

        // The ball is thrown in an arc from wherever it sits in the designer to the middle of the sprite box,
        // then the Pokémon pops out of it (grows from nothing, overshoots a little, settles).
        //   arcHeight = how many pixels the ball rises above the straight line. Keep it small enough that the arc
        //   stays inside the ball's parent panel, because a control can't draw outside its parent.
        public static async Task SwitchInAsync(Control box, PictureBox ball, int arcHeight = 70)
        {
            // the image goes on the BALL's PictureBox (the old code put it in box.Tag, which the ball never displays,
            // and which also broke LoadSprite's "already showing this sprite" check)
            var ballImg = GetBallImage();
            if (ballImg != null) ball.Image = ballImg;
            ball.SizeMode = PictureBoxSizeMode.Zoom;
            ball.BackColor = Color.Transparent;

            Rectangle home = box.Bounds;
            box.Visible = false;     // hidden while the ball flies (this runs before the first await, so nothing flashes)

            // ---- ball flight ----
            if (box.Parent != null && ball.Parent != null)
            {
                BgPlayer.playAudioBall();   // throwin.wav
                Point start = ball.Location;
                // the middle of the sprite box, converted into the ball's own coordinate space (they may have different parents)
                Point mid = box.Parent.PointToScreen(new Point(home.X + home.Width / 2, home.Y + home.Height / 2));
                Point inBallParent = ball.Parent.PointToClient(mid);
                Point end = new(inBallParent.X - ball.Width / 2, inBallParent.Y - ball.Height / 2);

                // spins like it is rolling along its path: clockwise when it flies right, counter-clockwise when it flies left
                // (so it works for the opponent's ball too, which flies the other way)
                int spinDir = end.X >= start.X ? 1 : -1;

                ball.Visible = true;
                ball.BringToFront();
                try
                {
                    await TweenAsync(500, t =>
                    {
                        // x moves in a straight line; y does too, minus a parabola that peaks halfway: that's the arc
                        ball.Location = new Point(
                            (int)(start.X + (end.X - start.X) * t),
                            (int)(start.Y + (end.Y - start.Y) * t - 4 * arcHeight * t * (1 - t)));
                        SpinBall(ball, ballImg, spinDir * 360.0 * BallSpins * t);
                    });
                }
                finally
                {
                    ball.Visible = false;
                    ball.Location = start;       // ready for the next throw
                    EndBallSpin(ball, ballImg);
                }
            }

            // ---- pop ----
            box.Visible = true;
            Point c = new(home.X + home.Width / 2, home.Y + home.Height / 2);
            try
            {
                await TweenAsync(320, t =>
                {
                    double s = EaseOutBack(t);   // 0 -> ~1.1 -> 1
                    int w = Math.Max(1, (int)(home.Width * s));
                    int h = Math.Max(1, (int)(home.Height * s));
                    box.Bounds = new Rectangle(c.X - w / 2, c.Y - h / 2, w, h);   // scale around the centre
                });
            }
            finally { box.Bounds = home; }
        }

        // The exact reverse of SwitchInAsync: the Pokémon swells a little, shrinks back into the ball,
        // then the ball flies back along the same arc to where it was thrown from.
        public static async Task SwitchOutAsync(Control box, PictureBox ball, int arcHeight = 70)
        {
            if (!box.Visible) return;

            var ballImg = GetBallImage();
            if (ballImg != null) ball.Image = ballImg;
            ball.SizeMode = PictureBoxSizeMode.Zoom;
            ball.BackColor = Color.Transparent;

            Rectangle home = box.Bounds;
            Point c = new(home.X + home.Width / 2, home.Y + home.Height / 2);

            // ---- recall: the pop played backwards (EaseOutBack run from t = 1 down to 0) ----
            try
            {
                await TweenAsync(320, t =>
                {
                    double s = EaseOutBack(1 - t);   // 1 -> ~1.1 -> 0
                    int w = Math.Max(1, (int)(home.Width * s));
                    int h = Math.Max(1, (int)(home.Height * s));
                    box.Bounds = new Rectangle(c.X - w / 2, c.Y - h / 2, w, h);
                });
            }
            finally
            {
                box.Visible = false;
                box.Bounds = home;                   // back at its home spot, ready for the next switch-in
            }

            // ---- ball flight, backwards: from the middle of the sprite box back to where the ball sits ----
            if (box.Parent != null && ball.Parent != null)
            {
                Point start = ball.Location;
                Point mid = box.Parent.PointToScreen(new Point(home.X + home.Width / 2, home.Y + home.Height / 2));
                Point inBallParent = ball.Parent.PointToClient(mid);
                Point end = new(inBallParent.X - ball.Width / 2, inBallParent.Y - ball.Height / 2);

                int spinDir = end.X >= start.X ? 1 : -1;   // same direction the throw used

                ball.Visible = true;
                ball.BringToFront();
                try
                {
                    await TweenAsync(500, t =>
                    {
                        double u = 1 - t;            // same path as the throw, walked in reverse
                        ball.Location = new Point(
                            (int)(start.X + (end.X - start.X) * u),
                            (int)(start.Y + (end.Y - start.Y) * u - 4 * arcHeight * u * (1 - u)));
                        SpinBall(ball, ballImg, spinDir * 360.0 * BallSpins * u);   // the throw's spin played backwards
                    });
                }
                finally
                {
                    ball.Visible = false;
                    ball.Location = start;
                    EndBallSpin(ball, ballImg);
                }
            }
        }

        // Sprite drops out of view and is hidden (this was the old switch-out animation).
        public static async Task FaintAsync(Control box)
        {
            if (!box.Visible) return;
            int home = box.Top;
            await MoveYAsync(box, home, home + SlideDistance, 250);
            box.Visible = false;
            box.Top = home;                                       // back at its home spot, ready for the next switch-in
        }

        // A faded copy of the sprite stands in front of it (toward the opponent) while a substitute is up.
        public static void SetSubstitute(PictureBox sprite, bool on, bool own)
        {
            var host = sprite.Parent;
            if (host == null) return;
            string name = sprite.Name + "_sub";
            var sub = System.Linq.Enumerable.FirstOrDefault(
                System.Linq.Enumerable.OfType<SeeThroughPictureBox>(host.Controls), b => b.Name == name);
            if (!on)
            {
                if (sub != null) { host.Controls.Remove(sub); sub.Image = null; sub.Dispose(); }
                return;
            }
            if (sub == null)
            {
                sub = new SeeThroughPictureBox { Name = name, Enabled = false, Opacity = 0.5f };
                host.Controls.Add(sub);
            }
            sub.SizeMode = sprite.SizeMode;
            sub.Image = sprite.Image;
            sub.Bounds = new Rectangle(sprite.Left + (own ? 60 : -60), sprite.Top + (own ? -30 : 30), sprite.Width, sprite.Height);
            sub.BringToFront();
        }

        public static Task ImpactAsync(Control box, bool heavy)
        {
            BgPlayer.playAudio(Path.Combine(AppContext.BaseDirectory, "Audio", "Impact",
                                            heavy ? "heavyhit.wav" : "normalhit.wav"));
            return ShakeAsync(box, heavy ? 12 : 5, heavy ? 500 : 250);
        }

        // ---- Stat change icon ----
        // statup.png / statdown.png (Sprites\icons) fade in next to the Pokémon, drift up (boost) or down (drop) and fade out.
        // 'template' is ownStatChange / enemyStatChange; with count > 1 (several stats changed) extra icons appear side by side.
        public const int StatChangeDurationMs = 1000;   // fade in + drift + fade out, total
        const int StatChangeTravel = 28;                // pixels the icon drifts

        public static async Task StatChangeAsync(PictureBox template, bool up, int count = 1, int durationMs = StatChangeDurationMs)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Sprites", "icons", up ? "statup.png" : "statdown.png");
            if (count < 1 || template.Parent == null || !File.Exists(path)) return;

            using var icon = Image.FromFile(path);
            var oldImage = template.Image;
            var home = template.Location;
            bool wasVisible = template.Visible;

            var boxes = new List<PictureBox> { template };
            for (int i = 1; i < count; i++)
            {
                var extra = new PictureBox { Size = template.Size, Enabled = false };
                template.Parent.Controls.Add(extra);
                boxes.Add(extra);
            }

            for (int i = 0; i < boxes.Count; i++)
            {
                boxes[i].SizeMode = PictureBoxSizeMode.Zoom;
                boxes[i].BackColor = Color.Transparent;
                boxes[i].Location = new Point(home.X + i * (template.Width + 4), home.Y);
                boxes[i].Image = null;
                boxes[i].Visible = true;
                boxes[i].BringToFront();
            }
            if (up)
            {
                BgPlayer.playAudio(Path.Combine(AppContext.BaseDirectory, "Audio", "Effects", "statup.mp3"));
            }
            else
            {
                BgPlayer.playAudio(Path.Combine(AppContext.BaseDirectory, "Audio", "Effects", "statdown.mp3"));
            }
            try
            {
                await TweenAsync(durationMs, t =>
                {
                    // 0..0.2 fade in, 0.2..0.6 fully visible, 0.6..1 fade out
                    double alpha = t < 0.2 ? t / 0.2 : t > 0.6 ? (1 - t) / 0.4 : 1;
                    int dy = (int)(StatChangeTravel * t) * (up ? -1 : 1);
                    foreach (var b in boxes)
                    {
                        b.Top = home.Y + dy;
                        var frame = WithAlpha(icon, b.Width, b.Height, alpha);
                        var prev = b.Image;
                        b.Image = frame;
                        if (prev != null && prev != oldImage) prev.Dispose();
                    }
                });
            }
            finally
            {
                for (int i = 0; i < boxes.Count; i++)
                {
                    var prev = boxes[i].Image;
                    boxes[i].Image = null;
                    if (prev != null && prev != oldImage) prev.Dispose();
                }
                template.Image = oldImage;
                template.Location = home;
                template.Visible = wasVisible;
                for (int i = 1; i < boxes.Count; i++) { template.Parent?.Controls.Remove(boxes[i]); boxes[i].Dispose(); }
            }
        }

        // A copy of the icon, scaled to w x h and drawn with the given opacity (PictureBox has no opacity of its own).
        private static Bitmap WithAlpha(Image src, int w, int h, double alpha)
        {
            var bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using var g = Graphics.FromImage(bmp);
            var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = (float)Math.Clamp(alpha, 0, 1) };
            using var attrs = new System.Drawing.Imaging.ImageAttributes();
            attrs.SetColorMatrix(cm);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            // keep the icon's aspect ratio inside the box (SizeMode.Zoom would do this for a plain image)
            double scale = Math.Min((double)w / src.Width, (double)h / src.Height);
            int dw = (int)(src.Width * scale), dh = (int)(src.Height * scale);
            g.DrawImage(src, new Rectangle((w - dw) / 2, (h - dh) / 2, dw, dh), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, attrs);
            return bmp;
        }

        // Status animations are registered like moves, as "Status:<name>" (see MoveAnimations.cs).
        public static async Task StatusAsync(Control box, string status)
        {
            if (!await PlayMoveAsync("Status:" + status, box, box)) await ShakeAsync(box, 2, 300);
        }

        // Sets the weather picture: Sprites\weather\rain.gif / sandstorm.gif / drought.gif (drought = harsh sun).
        // weather: "Rain", "Sun", "Sandstorm" ("" or anything else, like Hail, hides the picture).
        // Safe to call on every state update: the gif only reloads (and restarts) when the weather actually changes.
        public static void SetWeather(PictureBox box, string? weather)
        {
            string? file = weather switch
            {
                "Rain" => "rain",
                "Sun" => "drought",
                "Sandstorm" => "sandstorm",
                _ => null
            };
            string path = file == null ? "" : Path.Combine(AppContext.BaseDirectory, "Sprites", "weather", $"{file}.gif");

            if (box.Tag is string shown && shown == path) return;
            box.Tag = path;

            var old = box.Image;
            box.Image = path.Length > 0 && File.Exists(path) ? Image.FromFile(path) : null;
            old?.Dispose();

            box.SizeMode = PictureBoxSizeMode.StretchImage;   // the gifs are 1360x720, the box is not
            box.BackColor = Color.Transparent;
            box.Visible = true;                                // always visible (it holds the sprites); with no weather its Image is just null
        }

        // ---- Battlefield background ----
        // The arena is nested like this so transparent sprites draw over the picture behind them (a transparent control
        // only repaints its PARENT, never its siblings, so siblings would cut holes in each other):
        //     form -> bgBattlefield (background image) -> weatherBox (weather gif) -> sprites / balls / name panels
        // Positions are kept (children are shifted by the background's own offset).

        static readonly string[] BattlefieldExtensions = { ".png", ".jpg", ".jpeg", ".gif", ".bmp" };
        static string BattlefieldDir => Path.Combine(AppContext.BaseDirectory, "Sprites", "battlefield");

        /// <summary>A random image file name from Sprites\battlefield, or null if the folder is missing or empty.</summary>
        public static string? PickRandomBattlefield()
        {
            if (!Directory.Exists(BattlefieldDir)) return null;
            var files = Directory.GetFiles(BattlefieldDir)
                .Where(f => BattlefieldExtensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                .ToArray();
            return files.Length == 0 ? null : Path.GetFileName(files[Random.Shared.Next(files.Length)]);
        }

        /// <summary>
        /// Nests the arena (once) and shows the given background file from Sprites\battlefield.
        /// Safe to call repeatedly: the image only reloads when the file name changes. null / "" / a missing file = no background.
        /// </summary>
        public static void SetBattlefield(PictureBox bg, PictureBox weather, string? fileName)
        {
            NestBattlefield(bg, weather);

            string path = string.IsNullOrEmpty(fileName) ? "" : Path.Combine(BattlefieldDir, Path.GetFileName(fileName));
            if (bg.Tag is string shown && shown == path) return;
            bg.Tag = path;

            var old = bg.Image;
            bg.Image = path.Length > 0 && File.Exists(path) ? Image.FromFile(path) : null;
            old?.Dispose();

            bg.SizeMode = PictureBoxSizeMode.StretchImage;
            bg.Visible = true;
        }

        private static void NestBattlefield(PictureBox bg, PictureBox weather)
        {
            var form = bg.Parent;
            if (form == null || weather.Parent == bg) return;   // not on a form yet, or already nested

            // everything that is part of the arena; the bottom control panel and the Start button stay on the form
            var arena = form.Controls.Cast<Control>()
                .Where(c => c != bg && c != weather && (c is PictureBox || c is GradientPanel))
                .ToList();                                       // index 0 = frontmost

            form.SuspendLayout();
            weather.Dock = DockStyle.None;
            weather.Bounds = new Rectangle(0, 0, bg.Width, bg.Height);
            weather.BackColor = Color.Transparent;
            bg.Controls.Add(weather);
            weather.Dock = DockStyle.Fill;
            weather.Visible = true;

            foreach (var c in arena)
            {
                c.Location = new Point(c.Left - bg.Left, c.Top - bg.Top);
                weather.Controls.Add(c);
            }
            form.ResumeLayout(true);
        }


        //   isOwn = true  -> back sprite  (Sprites\ani-back), for the player's own Pokémon (bottom-left)
        //   isOwn = false -> front sprite (Sprites\ani),      for the opponent's Pokémon (bottom-right)
        // The same call is used on both the host and the client window.
        public static void LoadSprite(PictureBox box, int pokemonId, bool isOwn)
        {
            string folder = isOwn ? "ani-back" : "ani";
            string path = Path.Combine(AppContext.BaseDirectory, "Sprites", folder, $"{pokemonId}.gif");

            // already showing this exact sprite: don't reload it (that would restart the gif on every state update)
            if (box.Tag is string shown && shown == path) return;
            box.Tag = path;

            var old = box.Image;
            box.Image = File.Exists(path) ? Image.FromFile(path) : null;
            old?.Dispose();

            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.BackColor = Color.Transparent;
        }
    }
}
