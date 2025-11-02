using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using BLL;
using DTO;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using _15NgayCuoiCung.Custom;
using DocumentFormat.OpenXml.Math;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;

namespace _15NgayCuoiCung.RVMFORM
{
    public partial class UC_RVM_Proj : UserControl
    {
        List<Dictionary<DateTime, Tuple<decimal, decimal>>> list;
        List<Dictionary<string, Tuple<decimal, decimal>>> listMonth;
        List<Dictionary<string, Tuple<decimal, decimal>>> listYear;

        List<Dictionary<string, int>> Pie;
        string manv;
        bool flagPanelXH = false;
        bool flagPanelXHNV = false;
        DateTime startPre, endPre;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_RVM_Proj(ACTIVITILOG log)
        {
            InitializeComponent();
            this.log = log;
        }

        private void UC_RVM_Proj_Load(object sender, EventArgs e)
        {
            list = BLL_RVM_PROJ.LayThongKeTheoNgay(DateStart.Value, DateEnd.Value);
            startPre = DateStart.Value;
            endPre = DateEnd.Value;
            LoadChart(list);
            Pie = BLL_RVM_PROJ.GetThongKeKhuVucTheoNgay(DateStart.Value, DateEnd.Value);
            LoadPieChart(Pie);
            setDefault();
        }
        private void setDefault()
        {
            chartMonth.Visible = false;
            chartYear.Visible = false;
            PanelXepHang.Visible = false;
            PanelXepHangNV.Visible = false;
            ThuongPhatPanel.Visible = false;
            SetupComboBox();
        }
        private void SetupComboBox()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("DisplayName", typeof(string));  
            dt.Columns.Add("Value", typeof(string));        

            dt.Rows.Add("Thưởng", "KT");
            dt.Rows.Add("Phạt", "KL");

            CboThuongPhat.DataSource = dt;
            CboThuongPhat.DisplayMember = "DisplayName"; 
            CboThuongPhat.ValueMember = "Value";        
        } 
        private void LoadChart(List<Dictionary<DateTime, Tuple<decimal, decimal>>> dataList)
        {
            chartDay.Series.Clear();
            chartDay.ChartAreas.Clear();
            chartDay.Legends.Clear();
            chartDay.Titles.Clear();
            chartDay.BackColor = System.Drawing.Color.WhiteSmoke; 
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Ngày";
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            decimal maxY = 0;
            foreach (var dict in dataList)
                foreach (var item in dict)
                    maxY = Math.Max(maxY, Math.Max(item.Value.Item1, item.Value.Item2));

            string donVi = "VNĐ";
            double chiaCho = 1;
            if (maxY >= 1_000_000_000)
            {
                donVi = "Tỷ VNĐ";
                chiaCho = 1_000_000_000;
            }
            else if (maxY >= 1_000_000)
            {
                donVi = "Triệu VNĐ";
                chiaCho = 1_000_000;
            }
            else if (maxY >= 1_000)
            {
                donVi = "Nghìn VNĐ";
                chiaCho = 1_000;
            }

            chartArea.AxisY.Title = $"Số tiền ({donVi})";

            double maxValueConverted = Math.Ceiling((double)(maxY / (decimal)chiaCho));
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = maxValueConverted;
            chartArea.AxisY.Interval = maxValueConverted / 5;

            // 3D style
            chartArea.Area3DStyle.Enable3D = true;
            chartArea.Area3DStyle.Inclination = 15;
            chartArea.Area3DStyle.Rotation = 10;
            chartArea.Area3DStyle.LightStyle = LightStyle.Realistic;
            chartArea.Area3DStyle.PointDepth = 80;
            chartArea.Area3DStyle.WallWidth = 0;

            chartDay.ChartAreas.Add(chartArea);

            Title title = new Title("Biểu đồ Doanh thu theo Ngày", Docking.Top, new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), System.Drawing.Color.DarkBlue);
            chartDay.Titles.Add(title);

            Series series1 = new Series("Dự tính")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.FromArgb(230, 60, 60),
                IsValueShownAsLabel = true,
                LabelForeColor = System.Drawing.Color.DarkRed,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            Series series2 = new Series("Thực tế")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.FromArgb(70, 100, 240),
                IsValueShownAsLabel = true,
                LabelForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            foreach (var dict in dataList)
            {
                foreach (var item in dict)
                {
                    string ngay = item.Key.ToString("dd/MM");
                    double duTinh = (double)(item.Value.Item1 / (decimal)chiaCho);
                    double thucTe = (double)(item.Value.Item2 / (decimal)chiaCho);

                    series1.Points.AddXY(ngay, duTinh);
                    series2.Points.AddXY(ngay, thucTe);
                }
            }

            chartDay.Series.Add(series1);
            chartDay.Series.Add(series2);

            Legend legend = new Legend
            {
                Docking = Docking.Top,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Regular)
            };
            chartDay.Legends.Add(legend);

            chartDay.ChartAreas[0].AxisX.Interval = 1;
            series1.ToolTip = "#VALX: #VAL " + donVi;
            series2.ToolTip = "#VALX: #VAL " + donVi;
        }
        private void LoadChartMonth(List<Dictionary<string, Tuple<decimal, decimal>>> dataList)
        {
            chartMonth.Series.Clear();
            chartMonth.ChartAreas.Clear();
            chartMonth.Legends.Clear();
            chartMonth.Titles.Clear();
            chartMonth.BackColor = System.Drawing.Color.WhiteSmoke;
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Tháng/Năm";
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);

            decimal maxY = 0;
            foreach (var dict in dataList)
                foreach (var item in dict)
                    maxY = Math.Max(maxY, Math.Max(item.Value.Item1, item.Value.Item2));


            string donVi = "VNĐ";
            double chiaCho = 1;
            if (maxY >= 1_000_000_000)
            {
                donVi = "Tỷ VNĐ";
                chiaCho = 1_000_000_000;
            }
            else if (maxY >= 1_000_000)
            {
                donVi = "Triệu VNĐ";
                chiaCho = 1_000_000;
            }
            else if (maxY >= 1_000)
            {
                donVi = "Nghìn VNĐ";
                chiaCho = 1_000;
            }

            chartArea.AxisY.Title = $"Số tiền ({donVi})";

            double maxValueConverted = Math.Ceiling((double)(maxY / (decimal)chiaCho));
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = maxValueConverted;
            chartArea.AxisY.Interval = maxValueConverted / 5;
            chartArea.Area3DStyle.Enable3D = true;
            chartArea.Area3DStyle.Inclination = 15;
            chartArea.Area3DStyle.Rotation = 10;
            chartArea.Area3DStyle.LightStyle = LightStyle.Realistic;
            chartArea.Area3DStyle.PointDepth = 80;
            chartArea.Area3DStyle.WallWidth = 0;

            chartMonth.ChartAreas.Add(chartArea);

            Title title = new Title("Biểu đồ Doanh thu theo Tháng", Docking.Top, new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), System.Drawing.Color.DarkBlue);
            chartMonth.Titles.Add(title);

            Series series1 = new Series("Dự tính")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.FromArgb(230, 60, 60),
                IsValueShownAsLabel = true,
                LabelForeColor = System.Drawing.Color.DarkRed,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            Series series2 = new Series("Thực tế")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.FromArgb(70, 100, 240),
                IsValueShownAsLabel = true,
                LabelForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            foreach (var dict in dataList)
            {
                foreach (var item in dict)
                {
                    string thangNam = item.Key; 
                    DateTime dt = DateTime.ParseExact(thangNam, "yyyy-MM", null);
                    string label = dt.ToString("MM/yyyy");

                    double duTinh = (double)(item.Value.Item1 / (decimal)chiaCho);
                    double thucTe = (double)(item.Value.Item2 / (decimal)chiaCho);

                    series1.Points.AddXY(label, duTinh);
                    series2.Points.AddXY(label, thucTe);
                }
            }

            chartMonth.Series.Add(series1);
            chartMonth.Series.Add(series2);

            Legend legend = new Legend
            {
                Docking = Docking.Top,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Regular)
            };
            chartMonth.Legends.Add(legend);

            chartMonth.ChartAreas[0].AxisX.Interval = 1;
            series1.ToolTip = "#VALX: #VAL " + donVi;
            series2.ToolTip = "#VALX: #VAL " + donVi;
        }

        private void LoadChartYear(List<Dictionary<string, Tuple<decimal, decimal>>> dataList)
        {
            chartYear.Series.Clear();
            chartYear.ChartAreas.Clear();
            chartYear.Legends.Clear();
            chartYear.Titles.Clear();
            chartYear.BackColor = System.Drawing.Color.WhiteSmoke;
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Năm";
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            decimal maxY = 0;
            foreach (var dict in dataList)
                foreach (var item in dict)
                    maxY = Math.Max(maxY, Math.Max(item.Value.Item1, item.Value.Item2));

            string donVi = "VNĐ";
            double chiaCho = 1;
            if (maxY >= 1_000_000_000)
            {
                donVi = "Tỷ VNĐ";
                chiaCho = 1_000_000_000;
            }
            else if (maxY >= 1_000_000)
            {
                donVi = "Triệu VNĐ";
                chiaCho = 1_000_000;
            }
            else if (maxY >= 1_000)
            {
                donVi = "Nghìn VNĐ";
                chiaCho = 1_000;
            }

            chartArea.AxisY.Title = $"Số tiền ({donVi})";

            double maxValueConverted = Math.Ceiling((double)(maxY / (decimal)chiaCho));
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = maxValueConverted;
            chartArea.AxisY.Interval = maxValueConverted / 5;

            chartArea.Area3DStyle.Enable3D = true;
            chartArea.Area3DStyle.Inclination = 15;
            chartArea.Area3DStyle.Rotation = 10;
            chartArea.Area3DStyle.LightStyle = LightStyle.Realistic;
            chartArea.Area3DStyle.PointDepth = 80;
            chartArea.Area3DStyle.WallWidth = 0;

            chartYear.ChartAreas.Add(chartArea);

            Title title = new Title("Biểu đồ Doanh thu theo Năm", Docking.Top, new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), System.Drawing.Color.DarkBlue);
            chartYear.Titles.Add(title);

            Series series1 = new Series("Dự tính")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.FromArgb(230, 60, 60),
                IsValueShownAsLabel = true,
                LabelForeColor = System.Drawing.Color.DarkRed,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            Series series2 = new Series("Thực tế")
            {
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.FromArgb(70, 100, 240),
                IsValueShownAsLabel = true,
                LabelForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            foreach (var dict in dataList)
            {
                foreach (var item in dict)
                {
                    string nam = item.Key;
                    DateTime dt = DateTime.ParseExact(nam, "yyyy", null);
                    string label = dt.ToString("yyyy");

                    double duTinh = (double)(item.Value.Item1 / (decimal)chiaCho);
                    double thucTe = (double)(item.Value.Item2 / (decimal)chiaCho);

                    series1.Points.AddXY(label, duTinh);
                    series2.Points.AddXY(label, thucTe);
                }
            }

            chartYear.Series.Add(series1);
            chartYear.Series.Add(series2);

            Legend legend = new Legend
            {
                Docking = Docking.Top,
                Font = new System.Drawing.Font("Segoe UI Semibold", 10)
            };
            chartYear.Legends.Add(legend);

            chartYear.ChartAreas[0].AxisX.Interval = 1;
            series1.ToolTip = "#VALX: #VAL " + donVi;
            series2.ToolTip = "#VALX: #VAL " + donVi;
        }
        private void LoadPieChart(List<Dictionary<string, int>> doanhThuTheoTinh)
        {
            chartTinh.Series.Clear();
            chartTinh.ChartAreas.Clear();
            chartTinh.Titles.Clear();
            chartTinh.Legends.Clear();
            chartTinh.BackColor = System.Drawing.Color.WhiteSmoke;
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.Area3DStyle.Enable3D = true;
            chartArea.Area3DStyle.Inclination = 45;
            chartArea.Area3DStyle.Rotation = 10;
            chartArea.Position = new ElementPosition(0, 0, 100, 100);
            chartArea.InnerPlotPosition = new ElementPosition(10, 10, 80, 80);
            chartTinh.ChartAreas.Add(chartArea);
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            Title title = new Title("Thống kê khu vực", Docking.Top, new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), System.Drawing.Color.DarkBlue);
            chartTinh.Titles.Add(title);

            Series series = new Series
            {
                ChartType = SeriesChartType.Pie,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold),
                Label = "#VAL",
                LabelForeColor = System.Drawing.Color.White,
                IsValueShownAsLabel = true
            };

            series["PieLabelStyle"] = "Inside";
            series["PieLineColor"] = "Transparent";
            series["PieDrawingStyle"] = "SoftEdge";
            series["LabelsRadialLineSize"] = "0";
            series.LegendText = "#VALX";
            series.ToolTip = "#VALX: #VAL ";
            Random rand = new Random();

            foreach (var dict in doanhThuTheoTinh)
            {
                foreach (var kvp in dict)
                {
                    series.Points.AddXY(kvp.Key, kvp.Value);
                }
            }


            chartTinh.Series.Add(series);

            Legend legend = new Legend
            {
                Docking = Docking.Bottom,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Regular)
            };
            chartTinh.Legends.Add(legend);
        }
        private void ChuyenTabBieuDo(RoundedPanel nutDuocChon, Chart chartDuocChon)
        {
            BtnDay.BackColor = System.Drawing.Color.LightGray;
            BtnMonth.BackColor = System.Drawing.Color.LightGray;
            BtnYear.BackColor = System.Drawing.Color.LightGray;

            chartDay.Visible = false;
            chartMonth.Visible = false;
            chartYear.Visible = false;

            nutDuocChon.BackColor = System.Drawing.Color.FromArgb(148, 8, 58);

            chartDuocChon.Visible = true;
        }

        private void BtnDay_Name_Click(object sender, EventArgs e)
        {
            ChuyenTabBieuDo(BtnDay, chartDay);
            Pie = BLL_RVM_PROJ.GetThongKeKhuVucTheoNgay(DateStart.Value, DateEnd.Value);
            LoadPieChart(Pie);
            list = BLL_RVM_PROJ.LayThongKeTheoNgay(DateStart.Value, DateEnd.Value);
            LoadChart(list);
        }

        private void BtnMonth_Name_Click(object sender, EventArgs e)
        {
            ChuyenTabBieuDo(BtnMonth, chartMonth);
            Pie = BLL_RVM_PROJ.GetThongKeKhuVucTheoNgay(DateStart.Value, DateEnd.Value);
            LoadPieChart(Pie);
            listMonth = BLL_RVM_PROJ.LayThongKeTheoThang(startPre, endPre);
            LoadChartMonth(listMonth);
        }

        private void BtnYear_Name_Click(object sender, EventArgs e)
        {
            ChuyenTabBieuDo(BtnYear, chartYear);
            Pie = BLL_RVM_PROJ.GetThongKeKhuVucTheoNgay(DateStart.Value, DateEnd.Value);
            LoadPieChart(Pie);
            listYear = BLL_RVM_PROJ.LayThongKeTheoNam(startPre, endPre);
            LoadChartYear(listYear);
        }
        private void DateStart_ValueChanged(object sender, EventArgs e)
        {
            list = BLL_RVM_PROJ.LayThongKeTheoNgay(DateStart.Value, DateEnd.Value);

            if (list != null && list.Count > 0)
            {
                startPre = DateStart.Value;
                endPre = DateEnd.Value;

                if (BtnDay.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    LoadChart(list);
                }
                else if (BtnMonth.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    listMonth = BLL_RVM_PROJ.LayThongKeTheoThang(startPre, endPre);
                    LoadChartMonth(listMonth);
                }
                else if (BtnYear.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    listYear = BLL_RVM_PROJ.LayThongKeTheoNam(startPre, endPre);
                    LoadChartYear(listYear); 
                }
                Pie = BLL_RVM_PROJ.GetThongKeKhuVucTheoNgay(DateStart.Value, DateEnd.Value);
                LoadPieChart(Pie);
            }
            else
            {

                MessageBox.Show("Không có khoảng tiền nào vào thời điểm bắt đầu từ " +
                    DateStart.Value.ToString("dd/MM/yyyy") + " tới " +
                    DateEnd.Value.ToString("dd/MM/yyyy"),
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DateStart.Value = startPre;
                DateEnd.Value = endPre;
            }
        }
        private void HienThiMotDuAn(ThongTinDuAn duAn, int index)
        {
            RoundedPanel rpDuAn = new RoundedPanel
            {
                Size = new Size(620, 45),
                BackColor = System.Drawing.Color.White,
                BorderRadius = 5,
                BorderColor = System.Drawing.Color.LightGray,
                BorderThickness = 2,
                Margin = new Padding(10, 5, 10, 5)
            };

            // Label số thứ tự
            Label lblIndex = new Label
            {
                Text = (index + 1).ToString(),
                Font = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(60, 45),
                Location = new Point(0, 0)
            };
            rpDuAn.Controls.Add(lblIndex);

            Label lblTenDuAn = new Label
            {
                Text = duAn.TenHD,
                Font = new System.Drawing.Font("Segoe UI Semibold", 11, FontStyle.Bold),
                ForeColor = System.Drawing.Color.Gray,
                AutoSize = false,
                Size = new Size(230, 40),
                Location = new Point(75, 3),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rpDuAn.Controls.Add(lblTenDuAn);

            Label lblNgay = new Label
            {
                Text = duAn.NgayKT.ToString("dd/MM/yyyy"),
                Font = new System.Drawing.Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = System.Drawing.Color.DarkSlateGray,
                AutoSize = false,
                Size = new Size(150, 40),
                Location = new Point(290, 3),
                TextAlign = ContentAlignment.MiddleCenter
            };
            rpDuAn.Controls.Add(lblNgay);

            Label lblTien = new Label
            {
                Text = string.Format("{0:#,##0} VNĐ", duAn.TienNghiemThu),
                Font = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = System.Drawing.Color.Green,
                AutoSize = false,
                Size = new Size(200, 40),
                Location = new Point(400, 3),
                TextAlign = ContentAlignment.MiddleRight
            };
            rpDuAn.Controls.Add(lblTien);

            Panel_XepHangChiTiet.Controls.Add(rpDuAn); 
        }
        private void HienThiDanhSachDuAn(List<ThongTinDuAn> danhSach)
        {

            Panel_XepHangChiTiet.Controls.Clear();
            for (int i = 0; i < danhSach.Count; i++)
            {
                HienThiMotDuAn(danhSach[i], i);
            }
        }

        private void XemXepHang_Click(object sender, EventArgs e)
        {
            if (!flagPanelXH)
            {
                flagPanelXH = true;
                PanelXepHang.Visible = true;
                XemXepHang_Panel.BackColor = System.Drawing.Color.FromArgb(148, 8, 58);
                HienThiDanhSachDuAn(BLL_RVM_PROJ.GetDanhSachDuAn(DateStart.Value, DateEnd.Value));
            }
            else
            {
                flagPanelXH = false;
                PanelXepHang.Visible = false;
                XemXepHang_Panel.BackColor = System.Drawing.Color.LightGray;
            }
        }
        private void HienThiMotNhanVien(ThuNhapNhanVien nv, int index)
        {
            RoundedPanel rpNhanVien = new RoundedPanel
            {
                Size = new Size(475, 45),
                BackColor = System.Drawing.Color.White,
                BorderRadius = 5,
                BorderColor = System.Drawing.Color.LightGray,
                BorderThickness = 2,
                Margin = new Padding(10, 5, 10, 5)
            };

            Label lblIndex = new Label
            {
                Text = (index + 1).ToString(),
                Font = new System.Drawing.Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                BackColor = System.Drawing.Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(60, 45),
                Location = new Point(0, 0)
            };
            rpNhanVien.Controls.Add(lblIndex);

            Label lblTenNV = new Label
            {
                Text = nv.TenNhanVien,
                Font = new System.Drawing.Font("Segoe UI Semibold", 11, FontStyle.Bold),
                ForeColor = System.Drawing.Color.Gray,
                AutoSize = false,
                Size = new Size(180, 40),
                Location = new Point(75, 3),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rpNhanVien.Controls.Add(lblTenNV);

            Label lblTien = new Label
            {
                Text = string.Format("{0:#,##0} KVNĐ", nv.TongTienNghiemThu / 1000),
                Font = new System.Drawing.Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = System.Drawing.Color.Green,
                AutoSize = false,
                Size = new Size(150, 40),
                Location = new Point(260, 3),
                TextAlign = ContentAlignment.MiddleRight
            };
            rpNhanVien.Controls.Add(lblTien);

            PictureBox picPlus = new PictureBox
            {
                Image = System.Drawing.Image.FromFile("picture\\Cong.jpg"),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(30, 30),
                Location = new Point(420, 7),
                Cursor = Cursors.Hand,
                Tag = nv
            };
            picPlus.Click += (s, e) =>
            {
                ThuongPhatPanel.Visible = true;
                txtThuongPhat.Text = $"Nhân viên: {nv.TenNhanVien}";
                manv = nv.Manv;
                ControlPanel.Location = new Point(662, 509);
            };
            rpNhanVien.Controls.Add(picPlus);

            Panel_XepHangChiTietNV.Controls.Add(rpNhanVien);
        }
        private void HienThiDanhSachNhanVien(List<ThuNhapNhanVien> danhSach)
        {
            Panel_XepHangChiTietNV.Controls.Clear();
            for (int i = 0; i < danhSach.Count; i++)
            {
                HienThiMotNhanVien(danhSach[i], i);
            }
        }
        private void BtnOKThuongPhat_Click(object sender, EventArgs e)
        {
            try
            {
                string hinhThuc = CboThuongPhat.SelectedValue.ToString();
                decimal soTien = decimal.Parse(TienThuongPhat.TextValue);
                BLL_RVM_PROJ.ComfirmThemThuongPhatNV(manv, hinhThuc, soTien);
                log.ActionCode = "Add";
                if (hinhThuc == "KT")
                {
                    MessageBox.Show("Nhân viên này đã được thưởng " + soTien.ToString("N0") + " đ");
                    log.Description = "Nhân viên có mã " + manv + " đã được thưởng " + soTien.ToString("N0") + " đ";
                }
                else
                {
                    MessageBox.Show("Nhân viên này bị phạt " + soTien.ToString("N0") + " đ");
                    log.Description = "Nhân viên có mã " + manv + " đã bị phạt " + soTien.ToString("N0") + " đ";
                }
                BLL_LOG.InsertLog(log);
                ThuongPhatPanel.Visible = false;
                ControlPanel.Location = new Point(662, 409);
            }
            catch
            {
                MessageBox.Show("Nhập thông tin hợp lệ nào bạn!");
                    return;
            }
        }
        private void XemXepHangNV_Click(object sender, EventArgs e)
        {
            if (!flagPanelXHNV)
            {
                flagPanelXHNV = true;
                PanelXepHangNV.Visible = true;
                XemXepHangNV_Panel.BackColor = System.Drawing.Color.FromArgb(148, 8, 58);
                HienThiDanhSachNhanVien(BLL_RVM_PROJ.GetDanhSachThuNhapNhanVien(DateStart.Value, DateEnd.Value));
            }
            else
            {
                flagPanelXHNV = false;
                PanelXepHangNV.Visible = false;
                XemXepHangNV_Panel.BackColor = System.Drawing.Color.LightGray;
                ThuongPhatPanel.Visible = false;
                ControlPanel.Location = new Point(662, 409);
            }
        }
        private void ExportDayReportPdf(List<Dictionary<DateTime, Tuple<decimal, decimal>>> dataList, string savePath)
        {

            string chartDayPath = Path.Combine(Path.GetTempPath(), "chart_day.png");
            chartDay.SaveImage(chartDayPath, ChartImageFormat.Png);


            var document = new Document();


            var section = document.AddSection();
            
            var img = section.AddImage(chartDayPath);
            img.Width = "16cm";
            img.LockAspectRatio = true;
            img.Top = ShapePosition.Top;
            img.Left = ShapePosition.Center;
            img.WrapFormat.Style = WrapStyle.TopBottom;
            section.AddParagraph().AddLineBreak();

            var title = section.AddParagraph("BÁO CÁO DOANH THU NGÀY");
            title.Format.Font.Size = 16;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = "0.5cm";
            title.Format.Alignment = ParagraphAlignment.Center;

            var table = section.AddTable();
            table.Borders.Width = 0.75;
            table.AddColumn("3.5cm");
            table.AddColumn("6cm");
            table.AddColumn("6cm");

            var header = table.AddRow();
            header.Shading.Color = Colors.LightBlue;
            header.Cells[0].AddParagraph("Thời gian");
            header.Cells[1].AddParagraph("Dự tính (VNĐ)");
            header.Cells[2].AddParagraph("Thực tế (VNĐ)");


            foreach (var dict in dataList)
            {
                foreach (var item in dict)
                {
                    var row = table.AddRow();
                    row.Cells[0].AddParagraph(item.Key.ToString("dd/MM/yyyy"));
                    row.Cells[1].AddParagraph(item.Value.Item1.ToString("N0"));
                    row.Cells[2].AddParagraph(item.Value.Item2.ToString("N0"));
                }
            }


            var renderer = new PdfDocumentRenderer(true);
            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(savePath);

            MessageBox.Show("Đã xuất báo cáo ngày thành công:\n" + savePath, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            log.ActionCode = "Exp";
            log.Description = "Đã xuất báo cáo từ ngày " + DateStart.Value.ToString("dd/MM/yyyy") + " tới ngày " + DateEnd.Value.ToString("dd/MM/yyyy");
            BLL_LOG.InsertLog(log);
        }


        private void ExportMonthReportPdf(List<Dictionary<string, Tuple<decimal, decimal>>> dataListMonth, string savePath)
        {

            string chartMonthPath = Path.Combine(Path.GetTempPath(), "chart_month.png");
            chartMonth.SaveImage(chartMonthPath, ChartImageFormat.Png);

            var document = new Document();


            var section = document.AddSection();


            var img = section.AddImage(chartMonthPath);
            img.Width = "16cm";
            img.LockAspectRatio = true;
            img.Top = ShapePosition.Top;
            img.Left = ShapePosition.Center;
            img.WrapFormat.Style = WrapStyle.TopBottom;
            section.AddParagraph().AddLineBreak();

            var title = section.AddParagraph("BÁO CÁO DOANH THU THEO THÁNG");
            title.Format.Font.Size = 16;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = "0.5cm";
            title.Format.Alignment = ParagraphAlignment.Center;

            var table = section.AddTable();
            table.Borders.Width = 0.75;
            table.AddColumn("3.5cm");
            table.AddColumn("6cm");
            table.AddColumn("6cm");

            var header = table.AddRow();
            header.Shading.Color = Colors.LightBlue;
            header.Cells[0].AddParagraph("Thời gian");
            header.Cells[1].AddParagraph("Dự tính (VNĐ)");
            header.Cells[2].AddParagraph("Thực tế (VNĐ)");


            foreach (var dict in dataListMonth)
            {
                foreach (var item in dict)
                {
                    var row = table.AddRow();
                    string label = item.Key;

                    if (DateTime.TryParseExact(label, "yyyy-MM", null, System.Globalization.DateTimeStyles.None, out DateTime dtMonth))
                    {
                        label = dtMonth.ToString("MM/yyyy");
                    }

                    row.Cells[0].AddParagraph(label);
                    row.Cells[1].AddParagraph(item.Value.Item1.ToString("N0"));
                    row.Cells[2].AddParagraph(item.Value.Item2.ToString("N0"));
                }
            }


            var renderer = new PdfDocumentRenderer(true);
            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(savePath);

            MessageBox.Show("Đã xuất báo cáo tháng thành công:\n" + savePath, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            log.ActionCode = "Exp";
            log.Description = "Đã xuất báo cáo từ tháng " + DateStart.Value.ToString("MM/yyyy") + " tới tháng " + DateEnd.Value.ToString("MM/yyyy");
            BLL_LOG.InsertLog(log);
        }
        private void ExportYearReportPdf(List<Dictionary<string, Tuple<decimal, decimal>>> dataListYear, string savePath)
        {
            string chartYearPath = Path.Combine(Path.GetTempPath(), "chart_year.png");
            chartYear.SaveImage(chartYearPath, ChartImageFormat.Png);
            var document = new Document();

   
            var section = document.AddSection();
            var img = section.AddImage(chartYearPath);
            img.Width = "16cm";
            img.LockAspectRatio = true;
            img.Top = ShapePosition.Top;
            img.Left = ShapePosition.Center;
            img.WrapFormat.Style = WrapStyle.TopBottom;
            section.AddParagraph().AddLineBreak();

            var title = section.AddParagraph("BÁO CÁO DOANH THU THEO NĂM");
            title.Format.Font.Size = 16;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = "0.5cm";
            title.Format.Alignment = ParagraphAlignment.Center;
            var table = section.AddTable();
            table.Borders.Width = 0.75;
            table.AddColumn("3.5cm");
            table.AddColumn("6cm");
            table.AddColumn("6cm");

            var header = table.AddRow();
            header.Shading.Color = Colors.LightBlue;
            header.Cells[0].AddParagraph("Thời gian");
            header.Cells[1].AddParagraph("Dự tính (VNĐ)");
            header.Cells[2].AddParagraph("Thực tế (VNĐ)");

            foreach (var dict in dataListYear)
            {
                foreach (var item in dict)
                {
                    var row = table.AddRow();
                    string label = item.Key;

                    if (DateTime.TryParseExact(label, "yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dtYear))
                    {
                        label = dtYear.ToString("yyyy");
                    }

                    row.Cells[0].AddParagraph(label);
                    row.Cells[1].AddParagraph(item.Value.Item1.ToString("N0"));
                    row.Cells[2].AddParagraph(item.Value.Item2.ToString("N0"));
                }
            }

            var renderer = new PdfDocumentRenderer(true);
            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(savePath);

            MessageBox.Show("Đã xuất báo cáo năm thành công:\n" + savePath, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            log.ActionCode = "Exp";
            log.Description = "Đã xuất báo cáo từ năm " + DateStart.Value.ToString("yyyy") + " tới năm " + DateEnd.Value.ToString("yyyy");
            BLL_LOG.InsertLog(log);
        }


        private void ExpPDF_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files (*.pdf)|*.pdf";

                Random rand = new Random();
                int randomNumber = rand.Next(100000, 1000000);
                string dateTimeString = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (BtnDay.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    sfd.FileName = $"BaoCaoTheoNgay_{dateTimeString}_{randomNumber}.pdf";
                }
                else if (BtnMonth.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    sfd.FileName = $"BaoCaoTheoThang_{dateTimeString}_{randomNumber}.pdf";
                }
                else if (BtnYear.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    sfd.FileName = $"BaoCaoTheoNam_{dateTimeString}_{randomNumber}.pdf";
                }

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (BtnDay.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                    {
                        ExportDayReportPdf(list, sfd.FileName);
                    }
                    else if (BtnMonth.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                    {
                        ExportMonthReportPdf(listMonth, sfd.FileName);
                    }
                    else if (BtnYear.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                    {
                        ExportYearReportPdf(listYear, sfd.FileName);
                    }
                }
            }
        }




        private void DateEnd_ValueChanged(object sender, EventArgs e)
        {
            list = BLL_RVM_PROJ.LayThongKeTheoNgay(DateStart.Value, DateEnd.Value);

            if (list != null && list.Count > 0)
            {
                startPre = DateStart.Value;
                endPre = DateEnd.Value;

                if (BtnDay.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    LoadChart(list); 
                }
                else if (BtnMonth.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    listMonth = BLL_RVM_PROJ.LayThongKeTheoThang(startPre, endPre);
                    LoadChartMonth(listMonth); 
                }
                else if (BtnYear.BackColor == System.Drawing.Color.FromArgb(148, 8, 58))
                {
                    listYear = BLL_RVM_PROJ.LayThongKeTheoNam(startPre, endPre);
                    LoadChartYear(listYear); 
                }
                Pie = BLL_RVM_PROJ.GetThongKeKhuVucTheoNgay(DateStart.Value, DateEnd.Value);
                LoadPieChart(Pie);
            }
            else
            {
                MessageBox.Show("Không có khoảng tiền nào vào thời điểm bắt đầu từ " +
                    DateStart.Value.ToString("dd/MM/yyyy") + " tới " +
                    DateEnd.Value.ToString("dd/MM/yyyy"),
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DateStart.Value = startPre;
                DateEnd.Value = endPre;
            }
        }

    }
}
