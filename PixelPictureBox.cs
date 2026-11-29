using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Test
{
    internal class PixelPictureBox : PictureBox
    {
        //For the better quality of the image
        protected override void OnPaint(PaintEventArgs pe)
        {
            pe.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            pe.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            base.OnPaint(pe);
        }
    }
}