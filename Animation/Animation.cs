using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Animation
{
    public static class Animation
    {
        public static void animationImpact(string type, Point position)
        {
            if(type.Equals("SMALL"))
            {
                
            }
            else if(type.Equals("HEAVY"))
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
        private static async Task ShakeAsync(Control ctrl, int intensity = 6, int durationMs = 400)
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
        private static void loadSprite(PictureBox box, PlyerClient player, string side, Point location)
        {
            if (side.Equals("LEFT"))
            {
                box.Image = Image.FromFile($@"Sprites\ani\{player.currentMon.id}.gif");
            }
            else if (side.Equals("RIGHT"))
            {
                box.Image = Image.FromFile($@"Sprites\ani-back\{player.currentMon.id}.gif");
            }
            box.Location = location;
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.BackColor = Color.Transparent;
        }

    }
}
