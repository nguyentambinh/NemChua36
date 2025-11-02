using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
namespace _15NgayCuoiCung.Custom
{
    public class LabeledComboBox : UserControl
    {
        private Label topLabel;
        private FlatComboBox comboBox; // Dùng ComboBox thường
        private Panel underlinePanel;

        public LabeledComboBox()
        {
            this.Width = 200;
            this.Height = 45;
            topLabel = new Label()
            {
                Text = "Label text",
                Font = new Font("Segoe UI Semibold", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(126, 126, 126),
                Location = new Point(0, 0),
                Size = new Size(this.Width, 16),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            comboBox = new FlatComboBox()
            {
                Location = new Point(0, 18),
                Width = this.Width,
                DrawMode = DrawMode.OwnerDrawFixed,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.Black,
            };
            comboBox.DrawItem += ComboBox_DrawItem;
            comboBox.DropDown += ComboBox_DropDown;
            underlinePanel = new Panel()
            {
                Height = 1,
                Dock = DockStyle.Bottom,
                BackColor = Color.LightGray
            };

            this.Controls.Add(underlinePanel);
            this.Controls.Add(comboBox);
            this.Controls.Add(topLabel);

        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            bool isHighlighted = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color backColor = isHighlighted ? Color.LightGray : comboBox.BackColor;
            Color textColor = Color.Black;

            using (SolidBrush backgroundBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

            string itemText = "";

            if (comboBox.DataSource != null && !string.IsNullOrEmpty(comboBox.DisplayMember))
            {
                var drv = comboBox.Items[e.Index] as DataRowView;
                if (drv != null)
                    itemText = drv[comboBox.DisplayMember].ToString();
            }
            else
            {
                itemText = comboBox.Items[e.Index].ToString();
            }

            using (SolidBrush textBrush = new SolidBrush(textColor))
                e.Graphics.DrawString(itemText, e.Font, textBrush, e.Bounds);

        }

        private void ComboBox_DropDown(object sender, EventArgs e)
        {
            var comboBox = sender as ComboBox;

            // Vẽ lại mũi tên đen và xóa nền xám phía sau mũi tên
            using (Graphics g = comboBox.CreateGraphics())
            {
                // Vẽ lại mũi tên đen
                int midX = comboBox.Width - 12;
                int midY = comboBox.Height / 2;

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
                    g.DrawLine(pen, 0, comboBox.Height - 1, comboBox.Width, comboBox.Height - 1);
                }
            }
        }

        // Properties
        [Category("Custom")]
        public string LabelText
        {
            get => topLabel.Text;
            set => topLabel.Text = value;
        }

        [Category("Custom")]
        public string TextValue
        {
            get => comboBox.Text;
            set => comboBox.Text = value;
        }

        [Category("Custom")]
        public object SelectedValue
        {
            get => comboBox.SelectedValue;
            set => comboBox.SelectedValue = value;
        }

        [Category("Custom")]
        public string ValueMember
        {
            get => comboBox.ValueMember;
            set => comboBox.ValueMember = value;
        }

        [Category("Custom")]
        public string DisplayMember
        {
            get => comboBox.DisplayMember;
            set => comboBox.DisplayMember = value;
        }

        [Category("Custom")]
        public object DataSource
        {
            get => comboBox.DataSource;
            set => comboBox.DataSource = value;
        }

        [Category("Custom")]
        public ComboBox.ObjectCollection Items => comboBox.Items;
        [Category("Custom")]
        public event EventHandler SelectedIndexChanged
        {
            add => comboBox.SelectedIndexChanged += value;
            remove => comboBox.SelectedIndexChanged -= value;
        }
    }
}
