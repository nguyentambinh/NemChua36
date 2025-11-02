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
using _15NgayCuoiCung.Custom;
using _15NgayCuoiCung.SubForms;
using System.Runtime.InteropServices.ComTypes;
namespace _15NgayCuoiCung.PJMFORM
{
    public partial class UC_PJM_Proj_More : UserControl
    {
        DuAnModel duAnModels;
        DateTime ngayHienTai = DateTime.Now;
        List<NHANVIEN> nvModels = new List<NHANVIEN>();
        Point ViTri = new Point(0, 0);
        private PJMForm _pjmForm;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_PJM_Proj_More(DuAnModel duAnModels, PJMForm pjmForm, ACTIVITILOG log)
        {
            InitializeComponent();
            this.duAnModels = duAnModels;
            _pjmForm = pjmForm;
            this.log = log;
        }

        private void findDuAn_Load(object sender, EventArgs e)
        {
            ThemTienDoDuAn(duAnModels.hd.NGAYBD, duAnModels.hd.NGAYKT_DUTINH);
            ThongTinDuAn();
            HienThiDSNhanVienThuocDuAn();
            ViTri = TinhToanViTri();
            setFalse();
        }
        private void setFalse()
        {
            tt_txtMADA.Enabled = false;
            tt_txtMAHD.Enabled = false;
            tt_TenDuAn.Enabled = false;
            tt_txtTienCoc.Enabled = false;
            tt_txtTienNghiemThu.Enabled = false;
            tt_txtLoaiHinh.Enabled = false;
            tt_txtKhuVuc.Enabled = false;
            BtnSave_DuAn.Visible = false;
        }
        private Point TinhToanViTri()
        {
            Point formLocation = this.Location;

            Point panelOuterLocation = new Point(336, 370);

            Point rpDuAnLocationInParent = new Point(23, 67);

            Point rpDuAnLocation = new Point(panelOuterLocation.X + rpDuAnLocationInParent.X, panelOuterLocation.Y + rpDuAnLocationInParent.Y);
            return rpDuAnLocation;
        }
        private void ThemTienDoDuAn(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            double totalDays = (ngayKetThuc - ngayBatDau).TotalDays;
            double passedDays = (ngayHienTai - ngayBatDau).TotalDays;
            double percent = Math.Max(0, Math.Min(1, passedDays / totalDays));

            int totalDaysInt = (int)Math.Floor(totalDays);
            int passedDaysInt = (int)Math.Floor(passedDays);
            tt_SoNgayConLai.Text = (totalDaysInt > passedDaysInt) ? $"{totalDaysInt - passedDaysInt} / {totalDaysInt}" : $"0 / {totalDaysInt}";

            percent = Math.Max(0, Math.Min(1, (DateTime.Now - ngayBatDau).TotalDays / (ngayKetThuc - ngayBatDau).TotalDays));
            DrawDonutChart(picProgress, percent);

            tt_Status.Text = passedDaysInt > totalDaysInt ? "Trạng thái: Đã hoàn thành" : "Trạng thái: Đang thực hiện";
        }
        private void DrawDonutChart(PictureBox pic, double percent)
        {
            Bitmap bmp = new Bitmap(pic.Width, pic.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (Pen grayPen = new Pen(Color.LightGray, 20))
                {
                    g.DrawArc(grayPen, 10, 10, pic.Width - 20, pic.Height - 20, 0, 360);
                }

                using (Pen colorPen = new Pen(Color.FromArgb(170, 69, 3), 20))
                {
                    float sweepAngle = (float)(360 * percent);
                    g.DrawArc(colorPen, 10, 10, pic.Width - 20, pic.Height - 20, -90, sweepAngle);
                }

                string text = $"{percent * 100:F2}%";
                using (Font font = new Font("Segoe UI", 14, FontStyle.Regular))
                using (Brush brush = new SolidBrush(Color.DimGray))
                {
                    SizeF textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                        (pic.Width - textSize.Width) / 2,
                        (pic.Height - textSize.Height) / 2);
                }

            }

            pic.Image = bmp;
        }
        private void HienThiMotNhanVienThuocDuAn(NHANVIEN nv, int index)
        {
            RoundedPanel rpDuAn = new RoundedPanel
            {
                Size = new Size(245, 40),
                BackColor = Color.White,
                BorderRadius = 5,
                BorderColor = Color.LightGray,
                BorderThickness = 3,
                Margin = new Padding(0, 5, 0, 5)
            };


            Label lblIndex = new Label
            {
                Text = (index + 1).ToString(),
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(30, 40),
                Location = new Point(0, 0)
            };
            rpDuAn.Controls.Add(lblIndex);


            Label lblTen = new Label
            {
                Text = nv.HOLOT + " " + nv.TENNV,
                Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(165, 30),
                Location = new Point(43, 5),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rpDuAn.Controls.Add(lblTen);

            RoundedPanel rpPlus = new RoundedPanel
            {
                Size = new Size(26, 26),
                Location = new Point(215, 7), 
                BackColor = Color.White,
                BorderRadius = 3,
                BorderColor = Color.LightGray,
                BorderThickness = 2
            };

            PictureBox picPlus = new PictureBox
            {

                Size = new Size(24, 24),
                Location = new Point(1, 1),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackgroundImage = Image.FromFile("D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\Cong.jpg"),
                BackgroundImageLayout = ImageLayout.Stretch,
                Cursor = Cursors.Hand
            };
            RoundedPanel rpNV = null;
            bool flag = false;
            picPlus.Click += (s, e) =>
            {
                if (!flag)
                {
                    flag = true;
                    Point subDuAn = rpDuAn.Location;
                    Point plus = rpPlus.Location;
                    Point ViTriPlus = new Point(ViTri.X + subDuAn.X + plus.X, ViTri.Y + subDuAn.Y + plus.Y);
                    rpNV = new RoundedPanel
                    {
                        Size = new Size(65, 45),
                        Location = new Point(ViTriPlus.X + 20, ViTriPlus.Y),
                        BackColor = Color.White,
                        BorderRadius = 5,
                        BorderColor = Color.LightGray,
                        BorderThickness = 3
                    };
                    Button btnDel = new Button
                    {
                        Text = "Xóa",
                        Size = new Size(50, 30),
                        Location = new Point(7, 7),
                        BackColor = Color.LightGray,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = Color.White
                    };
                    rpNV.Controls.Add(btnDel);
                    btnDel.Click += (sDel, eDel) =>
                    {
                        if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này khỏi dự án không?", "Xóa nhân viên", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            if(BLL_PJM_PROJ.ComfirmXoaNVKhoiDuAn(duAnModels, nv))
                            {
                                this.Controls.Remove(rpNV);
                                rpNV.Dispose();
                                FLPanel_DSNhanVien.Controls.Clear();
                                HienThiDSNhanVienThuocDuAn();
                                MessageBox.Show("Xóa nhân viên thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                log.ActionCode = "Del";
                                log.Description = "Đã xóa nhân viên có mã " + nv.MANV + " ra khỏi dự án có mã " + duAnModels.da.MADA ;
                                BLL_LOG.InsertLog(log);
                            }
                            else
                            {
                                MessageBox.Show("Không thể xóa nhân viên này khỏi dự án vì đây là nhân viên duy nhất trong dự án", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                    };
                    this.Controls.Add(rpNV);
                    rpNV.BringToFront();
                }
                else
                {
                    flag = false;
                    if (rpNV != null)
                    {
                        this.Controls.Remove(rpNV);
                        rpNV.Dispose();
                    }
                }
            };

            rpPlus.Controls.Add(picPlus);
            rpDuAn.Controls.Add(rpPlus);

            FLPanel_DSNhanVien.Controls.Add(rpDuAn);
        }

        string ChuyenDoiTenTinh(string tenTinh)
        {
            if (tenTinh.Contains("(Ô tô)"))
                return tenTinh.Replace(" (Ô tô)", " 1");
            else if (tenTinh.Contains("(Xe máy)"))
                return tenTinh.Replace(" (Xe máy)", " 2");
            else
                return tenTinh;
        }

        private void ThongTinDuAn()
        {
            tt_txtMADA.TextValue = duAnModels.da.MADA;
            tt_txtMAHD.TextValue = duAnModels.hd.MAHD;
            tt_TenDuAn.TextValue = duAnModels.hd.TENHD;
            tt_txtTienCoc.TextValue = $"{duAnModels.da.TIENCOC.ToString("N0")} đ";
            tt_TienCoc.Text = $"{duAnModels.da.TIENCOC.ToString("N0")} đ";
            tt_NgayBD_KT.TextValue = $"{duAnModels.hd.NGAYBD.ToString("dd/MM/yyyy")} - {duAnModels.hd.NGAYKT_DUTINH.ToString("dd/MM/yyyy")}";
            tt_txtMADA.Text = duAnModels.da.MADA;
            tt_txtMAHD.Text = duAnModels.hd.MAHD;
            tt_txtTienCoc.Text = duAnModels.da.TIENCOC.ToString();
            if(duAnModels.hd.NGAYKT_DUTINH > DateTime.Now)
            {
                tt_txtTienNghiemThu.TextValue = $"{duAnModels.da.TIENNGHIEMTHU_DUTINH.ToString("N0")} đ";
                tt_txtTienNghiemThu.PlaceholderText = "Tiền nghiệm thu dự kiến";
                tt_TienNghiemThu_Label.Text = "Tiền nghiệm thu dự kiến";
                tt_TienNghiemThu.Text = $"{duAnModels.da.TIENNGHIEMTHU_DUTINH.ToString("N0")} đ";
            }
            else
            {
                tt_txtTienNghiemThu.TextValue = $"{BLL_PJM_PROJ.GetTongTienNghiemThu(duAnModels).ToString("N0")}  đ";
                tt_txtTienNghiemThu.PlaceholderText = "Tiền nghiệm thu thực tế";
                tt_TienNghiemThu_Label.Text = "Tiền nghiệm thu thực tế";
                tt_TienNghiemThu.Text = $"{BLL_PJM_PROJ.GetTongTienNghiemThu(duAnModels).ToString("N0")}  đ"; 
            }

            DataTable dt = BLL_PJM_PROJ.GetToanBoLoaiHinh();
            tt_txtLoaiHinh.DataSource = dt;
            tt_txtLoaiHinh.DisplayMember = "TENLH";
            tt_txtLoaiHinh.ValueMember = "MALH";
            tt_txtLoaiHinh.SelectedValue = duAnModels.lh.MALH;

            DataTable dtKhuVuc = BLL_PJM_PROJ.GetToanBoKhuVuc();
            tt_txtKhuVuc.DataSource = dtKhuVuc;
            tt_txtKhuVuc.DisplayMember = "TENTINH";
            tt_txtKhuVuc.ValueMember = "MAKV";
            tt_txtKhuVuc.SelectedValue = duAnModels.kv.MAKV;

            tt_RuiRo.Text = $"{duAnModels.rr.TENRR} > {duAnModels.rr.HESORR}";
            string tenTinh = ChuyenDoiTenTinh(duAnModels.kv.TENTINH);
            tt_KhuVuc.Text = $"{tenTinh} > {duAnModels.kv.HESOKV}";
            tt_Tich.Text = Convert.ToDecimal(duAnModels.kv.HESOKV * duAnModels.rr.HESORR).ToString("N1");


        }
        private void HienThiDSNhanVienThuocDuAn()
        {
            nvModels = BLL.BLL_PJM_PROJ.GetDSNVThuocDuAn(duAnModels);
            FLPanel_DSNhanVien.Controls.Clear();
            for (int i = 0; i < nvModels.Count; i++)
            {
                HienThiMotNhanVienThuocDuAn(nvModels[i], i);
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            UC_PJM_Proj ucPJM_Proj = new UC_PJM_Proj(_pjmForm, log);
            ucPJM_Proj.Dock = DockStyle.Fill;
            _pjmForm.mainPanel.Controls.Clear();
            _pjmForm.mainPanel.Controls.Add(ucPJM_Proj);
        }

        private void BtnEdit_DuAn_Click(object sender, EventArgs e)
        {
            tt_TenDuAn.Enabled = true;
            tt_txtLoaiHinh.Enabled = true;
            tt_txtKhuVuc.Enabled = true;
            BtnSave_DuAn.Visible = true;
        }

        private void BtnSave_DuAn_Click(object sender, EventArgs e)
        {
            try
            {
                string CleanMoneyInput(string input)
                {
                    if (string.IsNullOrWhiteSpace(input)) return "0";
                    input = input.Replace("đ", "").Replace(" ", "").Trim();
                    input = input.Replace(".", "");
                    input = new string(input.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray());
                    input = input.Replace(",", "");
                    return input;
                }

                if (String.IsNullOrWhiteSpace(tt_TenDuAn.TextValue))
                {
                    MessageBox.Show("Vui lòng nhập tên dự án", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(tt_txtTienCoc.TextValue) || string.IsNullOrWhiteSpace(tt_txtTienNghiemThu.TextValue))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string cleanedTienCoc = CleanMoneyInput(tt_txtTienCoc.TextValue.Trim());
                string cleanedTienNghiemThu = CleanMoneyInput(tt_txtTienNghiemThu.TextValue.Trim());
                if (!decimal.TryParse(cleanedTienCoc, out decimal tienCoc) || !decimal.TryParse(cleanedTienNghiemThu, out decimal tienNghiemThu))
                {
                    MessageBox.Show("Vui lòng nhập đúng định dạng số cho các trường tiền", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Convert.ToDecimal(cleanedTienCoc) > Convert.ToDecimal(cleanedTienNghiemThu))
                {
                    MessageBox.Show("Tiền cọc không được lớn hơn tiền nghiệm thu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                duAnModels.hd.TENHD = tt_TenDuAn.TextValue;
                duAnModels.da.TIENCOC = Convert.ToDecimal(cleanedTienCoc);
                duAnModels.da.TIENNGHIEMTHU_DUTINH = Convert.ToDecimal(cleanedTienNghiemThu);

                duAnModels.lh.MALH = tt_txtLoaiHinh.SelectedValue?.ToString();
                duAnModels.kv.MAKV = tt_txtKhuVuc.SelectedValue?.ToString();
                duAnModels.kv.TENTINH = tt_txtKhuVuc.TextValue?.ToString();
                BLL_PJM_PROJ.ComfirmSuaThongTinDuAn(duAnModels);
                string tenTinh = ChuyenDoiTenTinh(duAnModels.kv.TENTINH);
                tt_KhuVuc.Text = $"{tenTinh} > {duAnModels.kv.HESOKV}";
                MessageBox.Show("Cập nhật thành công", "Thông báo");
                ThongTinDuAn();
                setFalse();
            }
            catch
            {

            }
        }


        private void BtnXoa_DuAn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa dự án này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                BLL_PJM_PROJ.ComfirmXoaDuAn(duAnModels);
                MessageBox.Show("Đã xóa thành công", "Thông báo");

                UC_PJM_Proj ucPJM_Proj = new UC_PJM_Proj(_pjmForm, log);
                ucPJM_Proj.Dock = DockStyle.Fill;
                _pjmForm.mainPanel.Controls.Clear();
                _pjmForm.mainPanel.Controls.Add(ucPJM_Proj);
            }

        }

        private void BtnAddNV_Click(object sender, EventArgs e)
        {
            UC_PJM_EMP uC_PJM_EMP = new UC_PJM_EMP(_pjmForm, duAnModels, log);
            _pjmForm.mainPanel.Controls.Clear();
            uC_PJM_EMP.Dock = DockStyle.Fill;
            _pjmForm.mainPanel.Controls.Add(uC_PJM_EMP);
            _pjmForm.setUnChoose("AddNV");
        }
    }
}
