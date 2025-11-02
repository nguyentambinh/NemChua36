using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace _15NgayCuoiCung.Custom
{
    public class UpPlaceHolderTextBox : UserControl
    {
        private TextBox textBox;
        private Label placeholderLabel;
        private Panel underlinePanel;

        private bool isFloating = false;

        public UpPlaceHolderTextBox()
        {
            this.Height = 45;
            this.Width = 200;
            this.BackColor = Color.White;

            textBox = new TextBox()
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(3, 20),
                Width = this.Width - 4,
                Font = new Font("Segoe UI Semibold", 10),
                ForeColor = Color.Black,
                BackColor = Color.White
            };

            placeholderLabel = new Label()
            {
                Text = "Placeholder...",
                Font = new Font("Segoe UI Semibold", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(126, 126, 126),
                Location = new Point(0, 22),
                Size = new Size(this.Width - 4, 20),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };


            underlinePanel = new Panel()
            {
                Height = 2,
                Dock = DockStyle.Bottom,
                BackColor = Color.LightGray
            };

            this.Controls.Add(underlinePanel);
            this.Controls.Add(placeholderLabel);
            this.Controls.Add(textBox);

            placeholderLabel.Click += (s, e) => textBox.Focus();
            textBox.TextChanged += (s, e) => UpdatePlaceholder();
            textBox.GotFocus += (s, e) => UpdatePlaceholder();
            textBox.LostFocus += (s, e) => UpdatePlaceholder();
        }

        private void UpdatePlaceholder()
        {
            bool hasText = !string.IsNullOrEmpty(textBox.Text);
            bool isFocused = textBox.Focused;

            if ((hasText || isFocused) && !isFloating)
            {
                // Bay lên
                placeholderLabel.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                placeholderLabel.Location = new Point(0, 2);
                isFloating = true;
            }
            else if (!hasText && !isFocused && isFloating)
            {
                // Bay xuống lại
                placeholderLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                placeholderLabel.Location = new Point(0, 22);
                isFloating = false;
            }

            // Màu sắc riêng biệt
            placeholderLabel.ForeColor = isFocused ? Color.DeepSkyBlue : Color.Gray;
            underlinePanel.BackColor = isFocused ? Color.DeepSkyBlue : Color.LightGray;
        }


        [Category("Custom")]
        public string PlaceholderText
        {
            get => placeholderLabel.Text;
            set => placeholderLabel.Text = value;
        }

        [Category("Custom")]
        public string TextValue
        {
            get => textBox.Text;
            set
            {
                textBox.Text = value;
                UpdatePlaceholder(); // cập nhật vị trí placeholder nếu set từ code
            }
        }

        [Category("Custom")]
        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                textBox.Font = value;
                placeholderLabel.Font = value;
            }
        }

        [Category("Custom")]
        public override Color BackColor
        {
            get => base.BackColor;
            set
            {
                base.BackColor = value;
                if (textBox != null)
                    textBox.BackColor = value;
            }
        }

        public TextBox InnerTextBox => textBox;
    }
}