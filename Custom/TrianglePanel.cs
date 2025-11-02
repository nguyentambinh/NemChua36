using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _15NgayCuoiCung.Custom
{
    internal class TrianglePanel : Panel
    {
        public TrianglePanel()
        {
            this.BackColor = Color.Red;
            this.SetStyle(ControlStyles.ResizeRedraw, true); // Vẽ lại khi resize
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Vẽ hình tam giác mũi tên chỉ sang phải
            Point[] trianglePoints = new Point[]
            {
            new Point(0, 0),                   // Trái trên
            new Point(this.Width, this.Height / 2),  // Giữa phải
            new Point(0, this.Height)          // Trái dưới
            };

            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillPolygon(brush, trianglePoints);
            }

            // Cập nhật vùng tương tác đúng hình tam giác
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(trianglePoints);
            this.Region = new Region(path);
        }
    }
}