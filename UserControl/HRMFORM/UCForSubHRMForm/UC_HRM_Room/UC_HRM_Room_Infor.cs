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
using System.Text.RegularExpressions;
namespace _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room
{
    public partial class UC_HRM_Room_Infor : UserControl
    {
        PHONGBAN pb = new PHONGBAN();
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_HRM_Room_Infor(PHONGBAN pHONGBAN, ACTIVITILOG log)
        {
            InitializeComponent();
            pb = pHONGBAN;
            this.log = log;
        }

        private void loadViTriCongViec()
        {
            DataTable dt = BLL_HRM_ROOM.GetThongKeCongViec(pb.MAPB);
            Chart_ViTriCongViec.Series.Clear();

            Series series = new Series("Công việc");
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Inside";
            series["PieDrawingStyle"] = "Concave";
            series.LabelForeColor = Color.White;

            series.Label = "#PERCENT";
            series.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            series.LabelForeColor = Color.White;

            double tong = dt.AsEnumerable().Sum(r => Convert.ToDouble(r["SLNV"]));
            foreach (DataRow row in dt.Rows)
            {
                string tenCV = row["TENCV"].ToString();
                double sl = Convert.ToDouble(row["SLNV"]);
                double tile = (sl / tong) * 100;
                int index = series.Points.AddXY(tenCV, sl);
                series.Points[index].Label = $"{tile:0.##}%";
                series.Points[index].LegendText = tenCV;
            }

            Chart_ViTriCongViec.Series.Add(series);

            Chart_ViTriCongViec.Titles.Clear();
            Title title = new Title("Tỉ lệ công việc", Docking.Top, new Font("Segoe UI", 12, FontStyle.Bold), Color.Black);
            Chart_ViTriCongViec.Titles.Add(title);

            Chart_ViTriCongViec.Legends.Clear();
            Legend legend = new Legend();
            legend.Docking = Docking.Right;
            legend.Alignment = StringAlignment.Center;
            legend.Font = new Font("Segoe UI", 7);
            legend.ForeColor = Color.Black;
            Chart_ViTriCongViec.Legends.Add(legend);
        }
        private void loadGioiTinh()
        {
            DataTable dt = BLL_HRM_ROOM.GetThongKeGioiTinh(pb.MAPB);
            double tong = dt.AsEnumerable().Sum(r => Convert.ToDouble(r["SLNV"]));

            Series series = new Series("Giới tính");
            series.ChartType = SeriesChartType.Pie;
            series["PieLabelStyle"] = "Inside";
            series["PieDrawingStyle"] = "Concave";
            series.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            series.LabelForeColor = Color.White;

            foreach (DataRow row in dt.Rows)
            {
                string gioiTinh = row["GIOITINH"].ToString() == "True" ? "Nam" : "Nữ";
                double sl = Convert.ToDouble(row["SLNV"]);
                int index = series.Points.AddXY(gioiTinh, sl);
                series.Points[index].LegendText = gioiTinh;

                double percentage = (sl / tong) * 100;
                series.Points[index].Label = $"{percentage:0.##}%";

                if (gioiTinh == "Nam")
                    series.Points[index].Color = Color.FromArgb(173, 216, 230);
                else
                    series.Points[index].Color = Color.FromArgb(255, 182, 193);
            }

            Chart_GioiTinh.Series.Clear();
            Chart_GioiTinh.Series.Add(series);

            Chart_GioiTinh.ChartAreas[0].Position = new ElementPosition(-22, 20
                , 100
                , 80); 
            Chart_GioiTinh.ChartAreas[0].AlignWithChartArea = string.Empty;

            Chart_GioiTinh.Titles.Clear();
            Title title = new Title("Tỉ lệ giới tính", Docking.Top, new Font("Segoe UI", 12, FontStyle.Bold), Color.Black);
            Chart_GioiTinh.Titles.Add(title);

            Chart_GioiTinh.Legends.Clear();
            Legend legend = new Legend();
            legend.Font = new Font("Segoe UI", 9);
            legend.ForeColor = Color.Black;
            legend.Position = new ElementPosition(50, 50, 30, 30);
            legend.Alignment = StringAlignment.Center;
            Chart_GioiTinh.Legends.Add(legend);
        }
        private void loadDiaDiem()
        {
            CTPB_Infor_Display_MaPB.Text = pb.MAPB;
            CTPB_Infor_MaDiaDiem.DataSource = BLL_HRM_ROOM.GetDSDiaDiem();
            CTPB_Infor_MaDiaDiem.DisplayMember = "TENTINH";
            CTPB_Infor_MaDiaDiem.ValueMember = "MAKV";
            CTPB_Infor_MaDiaDiem.SelectedValue = pb.DIADIEM;
        }
        private void setFalseAll()
        {
            CTPB_Infor_MaDiaDiem.Enabled = false;
            CTPB_Infor_Value_MaPB.Visible = false;
        }
        private void setTrueAll()
        {
            CTPB_Infor_MaDiaDiem.Enabled = true;
            CTPB_Infor_Value_MaPB.Visible = true;
        }   
        private void UC_HRM_Room_Infor_Load(object sender, EventArgs e)
        {
            loadDiaDiem();
            loadViTriCongViec();
            loadGioiTinh();
            setFalseAll();
        }

        private void Infor_BtnEdit_Click(object sender, EventArgs e)
        {
            setTrueAll();
            CTPB_Infor_Value_MaPB.TextValue = CTPB_Infor_Display_MaPB.Text;
        }


        private void Infor_BtnEdit_OK_Click(object sender, EventArgs e)
        {
            if(CTPB_Infor_Value_MaPB.TextValue == "")
            {
                MessageBox.Show("Vui lòng nhập mã phòng ban", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (CTPB_Infor_Value_MaPB.TextValue.Length != 5)
            {
                MessageBox.Show("Mã phòng ban phải đúng 5 ký tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(CTPB_Infor_Value_MaPB.TextValue, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Mã phòng ban chỉ được chứa chữ cái không dấu và số, không ký tự đặc biệt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (BLL_HRM_ROOM.ComfirmUpdatePB(pb, CTPB_Infor_Value_MaPB.TextValue, Convert.ToByte(CTPB_Infor_MaDiaDiem.SelectedValue)))
            {
                MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CTPB_Infor_Display_MaPB.Text = CTPB_Infor_Value_MaPB.TextValue;
                pb.MAPB = CTPB_Infor_Value_MaPB.TextValue;
                CTPB_Infor_Value_MaPB.TextValue = "";
                //MessageBox.Show(CTPB_Infor_Display_MaPB.Text);
                pb.DIADIEM = Convert.ToByte(CTPB_Infor_MaDiaDiem.SelectedValue);
                loadDiaDiem();
                setFalseAll();
                CTPB_Infor_Display_MaPB.Visible = false;
                CTPB_Infor_Display_MaPB.Visible = true;
                log.ActionCode = "Set";
                log.Description = "Đã cập nhật phòng ban có mã " + pb.MAPB;
                BLL_LOG.InsertLog(log);
            }
            else
            {
                MessageBox.Show("Mã phòng ban đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
