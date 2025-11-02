using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace _15NgayCuoiCung.Custom
{
    public class PlaceholderDateTimePicker : UserControl
    {
        private DateTimePicker dateTimePicker;
        private Label placeholderLabel;
        private Panel underlinePanel;
        private bool isValueSet = false;

        public PlaceholderDateTimePicker()
        {
            this.Height = 30;
            this.Width = 200;
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.None; // Bỏ viền xung quanh UserControl

            // Khởi tạo DateTimePicker
            dateTimePicker = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = " ", // Để hiển thị trống ban đầu
                ShowUpDown = false, // Hiển thị cuốn lịch, bỏ chế độ cuộn
                Location = new Point(2, 0),
                Width = this.Width,
                Font = new Font("Segoe UI Semibold", 10),
                CalendarForeColor = Color.Black,
                CalendarMonthBackground = Color.White,
                BackColor = Color.White
            };

            // Placeholder Label
            placeholderLabel = new Label()
            {
                Text = "Chọn ngày...",
                ForeColor = Color.Gray,
                Font = dateTimePicker.Font,
                Location = new Point(2, 0),
                AutoSize = false,
                Size = new Size(this.Width, dateTimePicker.Height),
                BackColor = Color.Transparent
            };

            // Panel dưới cùng
            underlinePanel = new Panel()
            {
                Height = 1,
                Dock = DockStyle.Bottom,
                BackColor = Color.LightGray
            };

            this.Controls.Add(underlinePanel);
            this.Controls.Add(placeholderLabel);
            this.Controls.Add(dateTimePicker);

            // Sự kiện khi click vào label
            placeholderLabel.Click += (s, e) => dateTimePicker.Focus();

            // Sự kiện thay đổi giá trị của DateTimePicker
            dateTimePicker.ValueChanged += (s, e) =>
            {
                isValueSet = true;
                UpdatePlaceholder();
            };

            // Cập nhật khi lấy hoặc mất focus
            dateTimePicker.GotFocus += (s, e) => UpdatePlaceholder();
            dateTimePicker.LostFocus += (s, e) => UpdatePlaceholder();

            UpdatePlaceholder();
        }

        private void UpdatePlaceholder()
        {
            // Hiển thị placeholder nếu giá trị chưa được chọn
            if (isValueSet)
            {
                dateTimePicker.CustomFormat = "dd/MM/yyyy";
                placeholderLabel.Visible = false;
            }
            else
            {
                dateTimePicker.CustomFormat = " ";
                placeholderLabel.Visible = true;
            }
        }

        [Category("Custom")]
        public string PlaceholderText
        {
            get => placeholderLabel.Text;
            set => placeholderLabel.Text = value;
        }

        [Category("Custom")]
        public DateTime? Value
        {
            get => isValueSet ? dateTimePicker.Value : (DateTime?)null;
            set
            {
                if (value.HasValue)
                {
                    dateTimePicker.Value = value.Value;
                    isValueSet = true;
                }
                else
                {
                    isValueSet = false;
                }
                UpdatePlaceholder();
            }
        }

        [Category("Custom")]
        public DateTimePicker InnerDateTimePicker => dateTimePicker;

        public void Clear()
        {
            isValueSet = false;
            UpdatePlaceholder();
        }
    }
}