using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Test.Animation
{
    /// <summary>
    /// A PictureBox that is really see-through, and can fade and rotate. WinForms' Color.Transparent only paints the
    /// parent's background behind a control, so sibling controls under it (like a Pokémon sprite) get covered
    /// by a rectangle. This one also paints every sibling that sits beneath it before drawing its image,
    /// and draws its image at Opacity (0 = invisible, 1 = solid), turned by Rotation degrees (clockwise),
    /// fitted into ContentScale of the box (1 = fills it, like Zoom).
    /// </summary>
    public sealed class SeeThroughPictureBox : PictureBox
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

                var origin = new Point(c.Left - Left, c.Top - Top);

                // A plain sprite: draw its picture directly. DrawToBitmap on a transparent PictureBox also paints the
                // parent's background over its whole rectangle, which is what showed up as a box around the move image.
                if (c is PictureBox sprite && c is not SeeThroughPictureBox)
                {
                    DrawSprite(e.Graphics, sprite, origin);
                    continue;
                }

                using var bmp = new Bitmap(c.Width, c.Height);
                bmp.SetResolution(96, 96);
                c.DrawToBitmap(bmp, new Rectangle(Point.Empty, c.Size));
                // explicit destination rectangle: DrawImage(bmp, x, y) rescales by DPI and misaligns the copy
                e.Graphics.DrawImage(bmp, new Rectangle(origin, c.Size));
            }
        }

        // paints a plain PictureBox's picture (honouring SizeMode) with only its real pixels, no background rectangle
        private static void DrawSprite(Graphics g, PictureBox src, Point origin)
        {
            if (src.BackColor.A == 255)
            {
                using var fill = new SolidBrush(src.BackColor);
                g.FillRectangle(fill, new Rectangle(origin, src.Size));
            }

            var img = src.Image;
            if (img == null) return;

            Size cs = src.ClientSize;
            Rectangle r;
            switch (src.SizeMode)
            {
                case PictureBoxSizeMode.StretchImage:
                    r = new Rectangle(0, 0, cs.Width, cs.Height);
                    break;
                case PictureBoxSizeMode.CenterImage:
                    r = new Rectangle((cs.Width - img.Width) / 2, (cs.Height - img.Height) / 2, img.Width, img.Height);
                    break;
                case PictureBoxSizeMode.Zoom:
                    float k = Math.Min((float)cs.Width / img.Width, (float)cs.Height / img.Height);
                    int w = (int)(img.Width * k), h = (int)(img.Height * k);
                    r = new Rectangle((cs.Width - w) / 2, (cs.Height - h) / 2, w, h);
                    break;
                default:    // Normal / AutoSize
                    r = new Rectangle(0, 0, img.Width, img.Height);
                    break;
            }
            r.Offset(origin);

            using var attrs = new ImageAttributes();
            attrs.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);   // no faint edge line when scaled
            var oldOffset = g.PixelOffsetMode;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.DrawImage(img, r, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, attrs);
            g.PixelOffsetMode = oldOffset;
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
