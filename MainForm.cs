using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using _15NgayCuoiCung.Custom;
using _15NgayCuoiCung.SubForms;
using BLL;
using ClosedXML.Excel;
using DTO;

namespace _15NgayCuoiCung
{
    public partial class MainForm : Form
    {
        ACTIVITILOG log = new ACTIVITILOG();
        List<ACTIVITILOG> list = new List<ACTIVITILOG>();
        bool flagAct = false;
        public MainForm(USERS uSERS)
        {
            InitializeComponent();
            log.PerformedBy = uSERS.USERNAME;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            SetupFilterCode();
            createPanelHeader();
            list = BLL_LOG.GetAllLogs("", DateStart.Value, DateEnd.Value);
            HienThiDanhSachLog(list);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            this.Hide();
        }
        private void HienThiMotLog(ACTIVITILOG log, int index)
        {
            RoundedPanel itemPanel = new RoundedPanel
            {
                Size = new Size(860, 50),
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle,
                BorderRadius = 5,
                Margin = new Padding(10, 5, 10, 5)
            };

            Label lblTime = new Label
            {
                Text = log.ActionTime.ToString("dd/MM/yyyy HH:mm"),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(10, 12),
                Size = new Size(160, 25)
            };
            itemPanel.Controls.Add(lblTime);

            Label lblUser = new Label
            {
                Text = log.PerformedBy,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(180, 12),
                Size = new Size(220, 25)
            };
            itemPanel.Controls.Add(lblUser);

            Label lblAction = new Label
            {
                Text = log.ActionCode,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.DarkGreen,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(410, 12),
                Size = new Size(200, 25)
            };
            itemPanel.Controls.Add(lblAction);

            Button btnChiTiet = new Button
            {
                BackgroundImage = Image.FromFile("picture/Cong.jpg"),
                BackgroundImageLayout = ImageLayout.Stretch,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(40, 40),
                Location = new Point(790, 5),
                Tag = log.Description
            };
            btnChiTiet.FlatAppearance.BorderSize = 0;

            btnChiTiet.Click += (s, e) =>
            {
                LabelChiTiet.Text = log.Description;
            };

            itemPanel.Controls.Add(btnChiTiet);

            mainPanel.Controls.Add(itemPanel);
        }
        private void createPanelHeader()
        {
            RoundedPanel headerPanel = new RoundedPanel
            {
                Size = new Size(860, 40),
                BackColor = Color.DarkGray,
                BorderRadius = 5,
                Margin = new Padding(10, 5, 10, 5),
                Location = new Point(10, 0)
            };

            headerPanel.Controls.Add(new Label
            {
                Text = "Thời gian",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(10, 10),
                Size = new Size(160, 20),
                TextAlign = ContentAlignment.MiddleLeft
            });

            headerPanel.Controls.Add(new Label
            {
                Text = "Người thực hiện",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(180, 10),
                Size = new Size(220, 20),
                TextAlign = ContentAlignment.MiddleLeft
            });

            headerPanel.Controls.Add(new Label
            {
                Text = "Hành động",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(410, 10),
                Size = new Size(200, 20),
                TextAlign = ContentAlignment.MiddleLeft
            });

            headerPanel.Controls.Add(new Label
            {
                Text = "Chi tiết",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(790, 10),
                Size = new Size(60, 20),
                TextAlign = ContentAlignment.MiddleLeft
            });

            panelHeader.Controls.Add(headerPanel);
        }
        private void HienThiDanhSachLog(List<ACTIVITILOG> danhSach)
        {
            mainPanel.Controls.Clear();
            for (int i = 0; i < danhSach.Count; i++)
            {
                HienThiMotLog(danhSach[i], i);
            }
        }
        private void SetupFilterCode()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text", typeof(string));
            dt.Columns.Add("Value", typeof(string));

            dt.Rows.Add("Tất cả hành động", "None");
            dt.Rows.Add("Thêm", "Add");
            dt.Rows.Add("Xóa", "Del");
            dt.Rows.Add("Xuất", "Exp");
            dt.Rows.Add("Chỉnh sửa", "Set");

            FilterCode.DataSource = dt;
            FilterCode.DisplayMember = "Text";
            FilterCode.ValueMember = "Value";
            flagAct = true;
        }

        private void FilterCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!flagAct) return;
            if (FilterCode.SelectedValue.ToString() == "None") return;
            list = BLL_LOG.GetAllLogs("ActionCode = " + "\'" + FilterCode.SelectedValue.ToString() + "\'", DateStart.Value, DateEnd.Value);
            HienThiDanhSachLog(list);
        }

        private void DateStart_ValueChanged(object sender, EventArgs e)
        {
            if (!flagAct) return;
            if (FilterCode.SelectedValue.ToString() == "None") return;
            list = BLL_LOG.GetAllLogs("ActionCode = " + "\'" + FilterCode.SelectedValue.ToString() + "\'", DateStart.Value, DateEnd.Value);
            HienThiDanhSachLog(list);
        }

        private void DateEnd_ValueChanged(object sender, EventArgs e)
        {
            if (!flagAct) return;
            if (FilterCode.SelectedValue.ToString() == "None") return;
            list = BLL_LOG.GetAllLogs("ActionCode = " + "\'" + FilterCode.SelectedValue.ToString() + "\'", DateStart.Value, DateEnd.Value);
            HienThiDanhSachLog(list);
        }

        private void expExcel_Click(object sender, EventArgs e)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Activity Logs");

                worksheet.Cell(1, 1).Value = "Action Code";
                worksheet.Cell(1, 2).Value = "Action Time";
                worksheet.Cell(1, 3).Value = "Performed By";
                worksheet.Cell(1, 4).Value = "Description";

                var headerRange = worksheet.Range(1, 1, 1, 4);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                int row = 2;
                foreach (var log in list)
                {
                    worksheet.Cell(row, 1).Value = log.ActionCode;
                    worksheet.Cell(row, 2).Value = log.ActionTime.ToString("dd/MM/yyyy HH:mm");
                    worksheet.Cell(row, 3).Value = log.PerformedBy;
                    worksheet.Cell(row, 4).Value = log.Description;

                    row++;
                }
                Random rand = new Random();
                int randomNumber = rand.Next(100000, 1000000);
                worksheet.Columns().AdjustToContents();
                string fileName = $"ActivityLogs_{DateStart.Value:yyyyMMdd}_{DateEnd.Value:yyyyMMdd}_{randomNumber}.xlsx";
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = fileName
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("File Excel đã được lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
