using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Animation
{
    public static class Animations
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
                    origin.X + rng.Next(-intensity, intensity + 1),
                    origin.Y + rng.Next(-intensity, intensity + 1));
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

        // Sprite rises into the arena.
        public static async Task SwitchInAsync(Control box)
        {

            int home = box.Top;
            box.Top = home + SlideDistance;
            box.Visible = true;
            await MoveYAsync(box, home + SlideDistance, home, 350);
        }

        // Sprite drops out of view and is hidden.
        public static async Task SwitchOutAsync(Control box)
        {
            if (!box.Visible) return;
            int home = box.Top;
            await MoveYAsync(box, home, home + SlideDistance, 250);
            box.Visible = false;
            box.Top = home;                                       // back at its home spot, ready for the next switch-in
        }

        // TODO: replace with a real faint animation; for now it drops out like a switch-out.
        public static Task FaintAsync(Control box) => SwitchOutAsync(box);

        public static Task ImpactAsync(Control box, bool heavy) =>
            ShakeAsync(box, heavy ? 12 : 5, heavy ? 500 : 250);

        // TODO: per-status art (burn / poison / paralyze / sleep); for now a small shake.
        public static Task StatusAsync(Control box, string status) => ShakeAsync(box, 2, 300);

        // Shows a Pokémon in a PictureBox.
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
