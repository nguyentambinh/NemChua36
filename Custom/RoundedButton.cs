using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace _15NgayCuoiCung.Custom
{
    public class RoundedButton : Button
    {
        private int borderRadius = 20;

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                if (borderRadius != value)
                {
                    borderRadius = value;
                    Invalidate();  // Repaint the button when the radius changes
                }
            }
        }

        public RoundedButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.MediumSlateBlue;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // If the button has zero width or height, do not paint
            if (this.Width == 0 || this.Height == 0) return;

            // Create the rounded path for the button
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            using (GraphicsPath path = GetRoundedPath(rect, borderRadius))
            {
                // Set the region to the rounded path (only if not in DesignMode)
                if (!DesignMode)
                    this.Region = new Region(path);

                // Fill the button with the background color
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Draw the text of the button, centered
                TextRenderer.DrawText(
                    e.Graphics, this.Text, this.Font,
                    rect, this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            // Create the rounded rectangle path
            GraphicsPath path = new GraphicsPath();
            int r = radius * 2;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90); // Top-left corner
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90); // Top-right corner
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90); // Bottom-right corner
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90); // Bottom-left corner
            path.CloseFigure();
            return path;
        }
    }
}