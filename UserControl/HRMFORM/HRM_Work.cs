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
using System.Globalization;
namespace _15NgayCuoiCung.HRMForm
{
    public partial class HRM_Work : UserControl
    {
        DateTime startOfWeek = DateTime.Now;
        DateTime endOfWeek = DateTime.Now.AddDays(7);
        List<LichLamViecModel> ds = BLL_HRM_WORK.GetThongTinLamViec();
        bool flagThem = false;
        bool flagSua = false;
        bool flagIndex = false;
        string noidung = "";
        Dictionary<string, Color> colorMap = new Dictionary<string, Color>();
        ACTIVITILOG log = new ACTIVITILOG();
        public HRM_Work(ACTIVITILOG log)
        {
            InitializeComponent();
            this.log = log;
        }
        private void HRM_Work_Load(object sender, EventArgs e)
        {
            LayNgayBatDauVaKetThuc(out startOfWeek, out endOfWeek, chooseDate.Value);
            HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            setNgayTuongUng();
            LLV_Them_Panel.Visible = false;
            LLV_Sua_Panel_Find.Visible = false;
            LLV_Sua_Panel_Replace.Visible = false;
        }
        private void LayNgayBatDauVaKetThuc(out DateTime startOfWeek, out DateTime endOfWeek, DateTime chooseDate)
        {
            int daysToSubtract = (int)chooseDate.DayOfWeek - (int)DayOfWeek.Monday;
            if (chooseDate.DayOfWeek == DayOfWeek.Sunday)
            {
                daysToSubtract = -6; 
            }

            startOfWeek = chooseDate.AddDays(-daysToSubtract).Date;
            endOfWeek = startOfWeek.AddDays(6).Date;
        }

        private void HienThiTatCaLichLamViec(List<LichLamViecModel> danhSach, DateTime startOfWeek, DateTime endOfWeek)
        {
            FLPanel_Main.Controls.Clear();
            int employeeCount = 0;
            foreach (var item in danhSach)
            {
                var filteredCongViec = item.DanhSachCongViec
                                            .Where(c => c.NgayLamViec >= startOfWeek && c.NgayLamViec <= endOfWeek)
                                            .ToList();
                if (filteredCongViec.Any())
                {
                    item.DanhSachCongViec = filteredCongViec;
                    HienThiMotLichLamViec(item);
                    employeeCount++;
                }
                
            }
            txtCountEmp.Text = employeeCount.ToString();
        }

        private void HienThiMotLichLamViec(LichLamViecModel model)
        {
            RoundedPanel rpChinh = new RoundedPanel
            {
                Size = new Size(850, 65),
                BackColor = Color.White,
                Margin = new Padding(0),
                BorderRadius = 1,
                BorderThickness = 0,
                BorderColor = Color.LightGray,
            };

            Image avatarImage = null;
            if (model.AnhDaiDien != null && model.AnhDaiDien.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(model.AnhDaiDien))
                {
                    avatarImage = Image.FromStream(ms);
                }
            }
            else
            {
                avatarImage = Image.FromFile("D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\picNV\\defaultAnhNV.png");
            }

            // Panel đầu tiên chứa ảnh và thông tin
            RoundedPanel rpThongTin = new RoundedPanel
            {
                Size = new Size(257, 60),
                Location = new Point(0, 0),
                BackColor = Color.White,
                Margin = new Padding(0),
                BorderRadius = 1,
                BorderColor = Color.LightGray
            };

            PictureBox pic = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(5, 5),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = avatarImage
            };
            rpThongTin.Controls.Add(pic);

            PlaceholderTextBox ptbTen = new PlaceholderTextBox
            {
                Size = new Size(180, 22),
                Location = new Point(60, 15),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = model.HoTen,
                PlaceholderText = model.HoTen,
                ShowUnderline = false,
            };
            rpThongTin.Controls.Add(ptbTen);

            PlaceholderTextBox ptbViTri = new PlaceholderTextBox
            {
                Size = new Size(180, 22),
                Location = new Point(60, 30),
                Font = new Font("Segoe UI", 9),
                Text = model.ViTri,
                PlaceholderText = model.ViTri,
                ShowUnderline = false,
            };
            rpThongTin.Controls.Add(ptbViTri);

            rpChinh.Controls.Add(rpThongTin);
            ptbViTri.BringToFront();

            Random rand = new Random();
            int startX = 257;
            int spacing = 0;

            for (int i = 0; i < 7; i++)
            {
                RoundedPanel rp = new RoundedPanel
                {
                    Size = new Size(85, 60),
                    Location = new Point(startX + i * (85 + spacing), 0),
                    BackColor = Color.LightGray,
                    BorderColor = Color.LightGray,
                    Margin = new Padding(0),
                    BorderRadius = 1
                };

                DateTime currentDay = startOfWeek.AddDays(i); 
                var cv = model.DanhSachCongViec.FirstOrDefault(c => c.NgayLamViec.Date == currentDay.Date); 

                if (cv != null)
                {
                    if (!colorMap.ContainsKey(cv.NoiDung.ToLower()))
                    {
                        colorMap[cv.NoiDung.ToLower()] = Color.FromArgb(rand.Next(30, 100), rand.Next(30, 100), rand.Next(30, 100));
                    }
                    rp.BackColor = colorMap[cv.NoiDung.ToLower()];

                    Label lblNoiDung = new Label
                    {
                        Text = cv.NoiDung,
                        AutoSize = true,
                        MaximumSize = new Size(80, 25),
                        Size = new Size(80, 25),
                        Location = new Point(2, 15),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    Label lblHeSo = new Label
                    {
                        Text = $"Hệ số: {cv.HeSoLuong}",
                        AutoSize = false,
                        Size = new Size(80, 20),
                        Location = new Point(2, 35),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8),
                        TextAlign = ContentAlignment.MiddleCenter
                    };

                    rp.Controls.Add(lblNoiDung);
                    rp.Controls.Add(lblHeSo);
                }

                rpChinh.Controls.Add(rp);
            }

            FLPanel_Main.Controls.Add(rpChinh);
        }

        private void setNgayTuongUng()
        {
            Date_Thuhai.Text = startOfWeek.AddDays(0).ToString("dd");
            Date_Thuba.Text = startOfWeek.AddDays(1).ToString("dd");
            Date_Thutu.Text = startOfWeek.AddDays(2).ToString("dd");
            Date_Thunam.Text = startOfWeek.AddDays(3).ToString("dd");
            Date_Thusau.Text = startOfWeek.AddDays(4).ToString("dd");
            Date_Thubay.Text = startOfWeek.AddDays(5).ToString("dd");
            Date_Chunhat.Text = startOfWeek.AddDays(6).ToString("dd");
        }
        private void chooseDate_ValueChanged(object sender, EventArgs e)
        {
            LayNgayBatDauVaKetThuc(out startOfWeek, out endOfWeek, chooseDate.Value);
            setNgayTuongUng();
            HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
        }

        private void previousWeak_Click(object sender, EventArgs e)
        {
            startOfWeek = startOfWeek.AddDays(-7);
            endOfWeek = endOfWeek.AddDays(-7);
            chooseDate.Value = startOfWeek;
            setNgayTuongUng();
            GetNgayTrongTuan(Them_txtDate, false);
            GetNgayTrongTuan(Sua_Find_Date, true);
            GetNhanVienTrongTuan(startOfWeek, endOfWeek, Sua_Find_txtName);
            if (String.IsNullOrWhiteSpace(txtTimKiem.TextValue))
            {
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
            else
            {
                ds = BLL_HRM_WORK.GetThongTinLamViecTheoTen(txtTimKiem.TextValue);
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
        }

        private void nextWeek_Click(object sender, EventArgs e)
        {
            startOfWeek = startOfWeek.AddDays(7);
            endOfWeek = endOfWeek.AddDays(7);
            chooseDate.Value = startOfWeek;
            setNgayTuongUng();
            GetNgayTrongTuan(Them_txtDate, false);
            GetNgayTrongTuan(Sua_Find_Date, true);
            GetNhanVienTrongTuan(startOfWeek, endOfWeek, Sua_Find_txtName);
            if (String.IsNullOrWhiteSpace(txtTimKiem.TextValue))
            {
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
            else
            {
                ds = BLL_HRM_WORK.GetThongTinLamViecTheoTen(txtTimKiem.TextValue);
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
        }
        private DataTable loadNhanVien()
        {
            return BLL_HRM_WORK.GetDSNhanVien();
        }
        private void GetNgayTrongTuan(LabeledComboBox lbCB, bool checkLich)
        {
            DateTime chooseDate = this.chooseDate.Value;
            DataTable dtNgayTrongTuan = new DataTable();
            dtNgayTrongTuan.Columns.Add("Display", typeof(string));
            dtNgayTrongTuan.Columns.Add("Value", typeof(DateTime));

            int diff = ((int)chooseDate.DayOfWeek + 6) % 7;
            DateTime startOfWeek = chooseDate.AddDays(-diff).Date;

            for (int i = 0; i < 7; i++)
            {
                DateTime currentDate = startOfWeek.AddDays(i);
                string dayOfWeek = CultureInfo.GetCultureInfo("vi-VN").DateTimeFormat.GetDayName(currentDate.DayOfWeek);
                string display = $"Ngày {currentDate.Day} {CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dayOfWeek)}";
                if (checkLich && Sua_Find_txtName.SelectedValue != null)
                {
                    LICHLAMVIEC llv = new LICHLAMVIEC();
                    llv.MANV = Sua_Find_txtName.SelectedValue.ToString();
                    llv.NGAYLAMVIEC = currentDate;
                    if (BLL_HRM_WORK.CheckLichLamViec(llv))
                    {
                        dtNgayTrongTuan.Rows.Add(display, currentDate);
                    }
                    
                }
                else dtNgayTrongTuan.Rows.Add(display, currentDate);
            }

            lbCB.DataSource = dtNgayTrongTuan;
            lbCB.DisplayMember = "Display";
            lbCB.ValueMember = "Value";
        }

        private void LLV_Them_Click(object sender, EventArgs e)
        {
            if (flagThem == false)
            {
                LLV_Them.Location = new Point(407, 25);
                flagThem = true;
                LLV_Them_Panel.Visible = true;
                Them_txtName.DataSource = loadNhanVien();
                Them_txtName.DisplayMember = "HOTEN";
                Them_txtName.ValueMember = "MANV";

                GetNgayTrongTuan(Them_txtDate, false); 
                if(flagSua == true)
                {
                    flagSua = false;
                    LLV_Sua.Location = new Point(729, 577);
                    LLV_Sua_Panel_Find.Visible = false;
                    LLV_Sua_Panel_Replace.Visible = false;
                }
            }
            else
            {
                flagThem = false;
                LLV_Them.Location = new Point(820, 577);
                LLV_Them_Panel.Visible = false;
            }
        }

        private void Them_BtnOK_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(Them_txtContent.TextValue))
            {
                MessageBox.Show("Vui lòng nhập nội dung công việc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LICHLAMVIEC llv = new LICHLAMVIEC();
            llv.MANV = Them_txtName.SelectedValue.ToString();
            llv.NGAYLAMVIEC = Convert.ToDateTime(Them_txtDate.SelectedValue);
            llv.NOIDUNGLAMVIEC = Them_txtContent.TextValue;
            if (BLL_HRM_WORK.ComfirmThemLichLamViec(llv))
            { 
                flagThem = false;
                LLV_Them.Location = new Point(820, 577);
                LLV_Them_Panel.Visible = false;
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
                MessageBox.Show("Thêm lịch làm việc thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                log.ActionCode = "Add";
                log.Description = "Đã thêm lịch làm việc cho nhân viên có mã " + llv.MANV + " vào " + llv.NGAYLAMVIEC.ToString("dd/MM/yyyy");
                BLL_LOG.InsertLog(log);
            }
            else
            {
                MessageBox.Show("Thêm lịch làm việc thất bại! Nhân viên đã làm hôm đấy rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GetNhanVienTrongTuan(DateTime s, DateTime e, LabeledComboBox lbCB)
        {
            DataTable dt = BLL_HRM_WORK.GetDSNhanVienTrongTuan(s, e);
            lbCB.DataSource = dt;
            lbCB.DisplayMember = "HOTEN";
            lbCB.ValueMember = "MANV";
        }
        private void Sua_Find_txtName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(flagIndex == false)
            {
                flagIndex = true;
            }
            else
            {
                GetNgayTrongTuan(Sua_Find_Date, true);
                GetNoiDungCongViec(Sua_Find_txtName.SelectedValue.ToString(), Convert.ToDateTime(Sua_Find_Date.SelectedValue));
                Sua_Replace_txtName.SelectedValue = (Sua_Find_txtName.SelectedValue != null) ? Sua_Find_txtName.SelectedValue.ToString() : "";
                noidung = Sua_Content.TextValue;
            }  
        }
        private void GetNoiDungCongViec(string manv, DateTime nlv)
        {
            Sua_Content.TextValue = BLL_HRM_WORK.LoadNoiDungLamViec(manv, nlv).Trim();

        }
        private void LLV_Sua_Click(object sender, EventArgs e)
        {
            if(flagSua == false)
            {
                LLV_Sua.Location = new Point(400, 25);
                flagSua = true;
                LLV_Sua_Panel_Find.Visible = true;
                LLV_Sua_Panel_Replace.Visible = true;
                GetNhanVienTrongTuan(startOfWeek, endOfWeek, Sua_Find_txtName);
                GetNgayTrongTuan(Sua_Find_Date, true);
                GetNoiDungCongViec(Sua_Find_txtName.SelectedValue.ToString(), Convert.ToDateTime(Sua_Find_Date.SelectedValue));
                Sua_Replace_txtName.DataSource = BLL_HRM_WORK.GetDSNhanVien();
                Sua_Replace_txtName.DisplayMember = "HOTEN";
                Sua_Replace_txtName.ValueMember = "MANV";
                Sua_Replace_txtName.SelectedValue = Sua_Find_txtName.SelectedValue.ToString();
                noidung = Sua_Content.TextValue;
                if (flagThem == true)
                {
                    flagThem = false;
                    LLV_Them.Location = new Point(820, 577);
                    LLV_Them_Panel.Visible = false;
                }
            }
            else
            {
                flagSua = false;
                LLV_Sua.Location = new Point(729, 577);
                LLV_Sua_Panel_Find.Visible = false;
                LLV_Sua_Panel_Replace.Visible = false;
            }
        }

        private void Sua_BtnOK_Click(object sender, EventArgs e)
        {
            string manv_find = Sua_Find_txtName.SelectedValue.ToString();
            string manv_replace = Sua_Replace_txtName.SelectedValue.ToString();
            DateTime ngaylamviec_find = Convert.ToDateTime(Sua_Find_Date.SelectedValue);
            string noidung_replace = Sua_Content.TextValue;
            if(String.IsNullOrWhiteSpace(noidung_replace))
            {
                MessageBox.Show("Vui lòng nhập nội dung công việc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int check = BLL_HRM_WORK.ComfirmSuaLichLamViec(manv_find, manv_replace, ngaylamviec_find, noidung, noidung_replace);
            if (check == 2)
            {
                flagSua = false;
                LLV_Sua.Location = new Point(729, 577);
                LLV_Sua_Panel_Find.Visible = false;
                LLV_Sua_Panel_Replace.Visible = false;
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
                MessageBox.Show("Sửa lịch làm việc thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                log.ActionCode = "Set";
                log.Description = "Đã thay đổi lịch làm việc cho nhân viên có mã " + manv_find + " thành nhân viên có mã " + manv_replace;
                BLL_LOG.InsertLog(log);
            }
            else if (check == 1) 
            {
                MessageBox.Show("Lịch làm việc không có gì thay đổi", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Nhân viên đã có lịch làm việc tại hôm đó rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtTimKiem.TextValue))
            {
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
            else
            {
                ds = BLL_HRM_WORK.GetThongTinLamViecTheoTen(txtTimKiem.TextValue);
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (String.IsNullOrWhiteSpace(txtTimKiem.TextValue))
                {
                    ds = BLL_HRM_WORK.GetThongTinLamViec();
                    HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
                }
                else
                {
                    ds = BLL_HRM_WORK.GetThongTinLamViecTheoTen(txtTimKiem.TextValue);
                    HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
                }
            }
        }


        private void HRM_Work_Enter(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtTimKiem.TextValue))
            {
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
            else
            {
                ds = BLL_HRM_WORK.GetThongTinLamViecTheoTen(txtTimKiem.TextValue);
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtTimKiem.TextValue))
            {
                ds = BLL_HRM_WORK.GetThongTinLamViec();
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
            else
            {
                ds = BLL_HRM_WORK.GetThongTinLamViecTheoTen(txtTimKiem.TextValue);
                HienThiTatCaLichLamViec(ds, startOfWeek, endOfWeek);
            }
        }
    }
}