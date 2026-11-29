using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.ComponentModel;

namespace Test
{
    internal class GradientPanel : Panel
    {
        private int _cornerRadius = 0;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ColorTop { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ColorBottom { get; set; }

        [Category("Appearance")]
        [DefaultValue(0)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = Math.Max(0, value);
                UpdateRegion();
                Invalidate();
            }
        }

        //For the gradient color of the panel
        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.ClientRectangle.Width > 0 && this.ClientRectangle.Height > 0)
            {
                using (LinearGradientBrush lgb = new LinearGradientBrush(
                    this.ClientRectangle, this.ColorTop, this.ColorBottom, 90F))
                {
                    e.Graphics.FillRectangle(lgb, this.ClientRectangle);
                }
            }
            base.OnPaint(e);
        }

        //For the radius of the panel
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (_cornerRadius <= 0 || Width <= 0 || Height <= 0)
            {
                Region = null;
                return;
            }

            int d = Math.Min(_cornerRadius * 2, Math.Min(Width, Height));

            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(Width - d, 0, d, d, 270, 90);
                path.AddArc(Width - d, Height - d, d, d, 0, 90);
                path.AddArc(0, Height - d, d, d, 90, 90);
                path.CloseFigure();
                Region = new Region(path);
            }
        }
    }
}
