using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace _15NgayCuoiCung.Custom
{
    public class FlatComboBox : ComboBox
    {
        private int selectedIndex = -1;
        private int hoveredIndex = -1;

        public FlatComboBox()
        {
            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.DropDownStyle = ComboBoxStyle.DropDownList;
            this.FlatStyle = FlatStyle.Flat;
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;
            this.Font = new Font("Segoe UI", 10);

            // Thêm sự kiện MouseMove
            this.MouseMove += FlatComboBox_MouseMove;
            this.SelectedIndexChanged += FlatComboBox_SelectedIndexChanged;

        }

        // Sự kiện MouseMove: Cập nhật mục đang hover
        private void FlatComboBox_MouseMove(object sender, MouseEventArgs e)
        {
            // Vẽ lại ComboBox khi chuột di chuyển
            this.Invalidate();
        }

        // Sự kiện SelectedIndexChanged: Cập nhật chỉ số mục đã chọn
        private void FlatComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedIndex = this.SelectedIndex; // Lưu lại chỉ số mục đã chọn
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            // Xử lý vẽ nền khi hover hoặc khi chọn
            Color backColor = (e.Index == hoveredIndex) ? Color.LightGray : this.BackColor; // Màu xám khi hover
            if (e.Index == selectedIndex)
            {
                backColor = Color.White; // Màu xám khi mục được chọn
            }

            // Vẽ nền
            using (Brush backgroundBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

            // Vẽ văn bản
            using (Brush textBrush = new SolidBrush(this.ForeColor))
            {
                string text = "";

                if (this.DataSource != null && this.DisplayMember != null)
                {
                    var drv = this.Items[e.Index] as DataRowView;
                    if (drv != null)
                        text = drv[this.DisplayMember].ToString();
                }
                else
                {
                    text = this.Items[e.Index].ToString();
                }

                e.Graphics.DrawString(text, this.Font, textBrush, e.Bounds);
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            const int WM_PAINT = 0xF;
            if (m.Msg == WM_PAINT)
            {
                using (Graphics g = this.CreateGraphics())
                {
                    // Xóa nền xám phía mũi tên
                    using (SolidBrush b = new SolidBrush(this.BackColor))
                    {
                        Rectangle rect = new Rectangle(this.Width - 21, 0, 21, this.Height);
                        g.FillRectangle(b, rect);
                    }

                    // Vẽ mũi tên đen
                    int midX = this.Width - 12;
                    int midY = this.Height / 2;

                    Point[] triangle = new Point[]
                    {
                    new Point(midX - 4, midY - 2),
                    new Point(midX + 4, midY - 2),
                    new Point(midX, midY + 2)
                    };
                    g.FillPolygon(Brushes.Black, triangle);

                    // Vẽ line dưới
                    using (Pen pen = new Pen(Color.LightGray, 1))
                    {
                        g.DrawLine(pen, 0, this.Height - 1, this.Width, this.Height - 1);
                    }
                }
            }
        }
    }
}