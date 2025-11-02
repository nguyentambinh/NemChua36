using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _15NgayCuoiCung.Custom
{
    public class RoundedPanel : Panel
    {
        public int BorderRadius { get; set; } = 20; 
        public int BorderThickness { get; set; } = 2; 
        public Color BorderColor { get; set; } = Color.Black;

        public RoundedPanel()
        {
            this.BackColor = Color.White;
            this.DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int arcSize = BorderRadius * 2;
            int width = Width - 1;
            int height = Height - 1;

            using (GraphicsPath path = new GraphicsPath())
            {
                // Vẽ khung bo góc
                path.StartFigure();
                path.AddArc(0, 0, arcSize, arcSize, 180, 90); // Trên trái
                path.AddArc(width - arcSize, 0, arcSize, arcSize, 270, 90); // Trên phải
                path.AddArc(width - arcSize, height - arcSize, arcSize, arcSize, 0, 90); // Dưới phải
                path.AddArc(0, height - arcSize, arcSize, arcSize, 90, 90); // Dưới trái
                path.CloseFigure();

                
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillPath(brush, path);
                }

                
                if (BorderThickness > 0)
                {
                    using (Pen pen = new Pen(BorderColor, BorderThickness))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }


                this.Region = new Region(path);
            }
        }
    }
}
