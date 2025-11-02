using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace _15NgayCuoiCung.Custom
{
    public class PlaceholderTextBox : UserControl
    {
        private TextBox textBox;
        private Label placeholderLabel;
        private Panel underlinePanel;

        // Thuộc tính mới để chọn có hoặc không đường kẻ dưới
        private bool showUnderline = true;

        public PlaceholderTextBox()
        {
            this.Height = 30;
            this.Width = 200;
            this.BackColor = Color.White;

            textBox = new TextBox()
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(2, 0),
                Width = this.Width,
                Font = new Font("Segoe UI Semibold", 10),
                ForeColor = Color.Black,
                BackColor = Color.White
            };

            placeholderLabel = new Label()
            {
                Text = "Placeholder...",
                ForeColor = Color.Gray,
                Font = textBox.Font,
                Location = new Point(2, 0),
                AutoSize = false,
                Size = new Size(this.Width, textBox.Height),
                BackColor = Color.Transparent
            };

            underlinePanel = new Panel()
            {
                Height = 1,
                Dock = DockStyle.Bottom,
                BackColor = Color.LightGray
            };

            this.Controls.Add(placeholderLabel);
            this.Controls.Add(textBox);

            if (showUnderline)
            {
                this.Controls.Add(underlinePanel);  // Thêm underline nếu showUnderline = true
            }

            placeholderLabel.Click += (s, e) => textBox.Focus();
            textBox.TextChanged += (s, e) => UpdatePlaceholder();
            textBox.GotFocus += (s, e) => UpdatePlaceholder();
            textBox.LostFocus += (s, e) => UpdatePlaceholder();
        }

        private void UpdatePlaceholder()
        {
            placeholderLabel.Visible = string.IsNullOrEmpty(textBox.Text) && !textBox.Focused;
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
            set => textBox.Text = value;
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

        // Thuộc tính ShowUnderline để bật/tắt đường kẻ dưới
        [Category("Custom")]
        public bool ShowUnderline
        {
            get => showUnderline;
            set
            {
                showUnderline = value;
                if (showUnderline)
                {
                    if (!this.Controls.Contains(underlinePanel))
                    {
                        this.Controls.Add(underlinePanel);
                    }
                }
                else
                {
                    if (this.Controls.Contains(underlinePanel))
                    {
                        this.Controls.Remove(underlinePanel);
                    }
                }
            }
        }
        [Category("Action")]
        public event EventHandler TextValueChanged
        {
            add => textBox.TextChanged += value;
            remove => textBox.TextChanged -= value;
        }
        [Category("Custom")]
        public HorizontalAlignment TextAlign
        {
            get => textBox.TextAlign;
            set => textBox.TextAlign = value;
        }

        public TextBox InnerTextBox => textBox;
    }
}