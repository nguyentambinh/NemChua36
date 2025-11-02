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
using System.Text.RegularExpressions;
namespace _15NgayCuoiCung.HRMForm
{
    public partial class   HRM_Infor : UserControl
    {
        NHANVIEN nv = new NHANVIEN();
        bool More_HopDongNV_flag = false;
        _15NgayCuoiCung.SubForms.HRMForm parentForm;
        ACTIVITILOG log;    
        public HRM_Infor(_15NgayCuoiCung.SubForms.HRMForm parent, ACTIVITILOG log)
        {
            InitializeComponent();
            this.parentForm = parent;
            this.log = log;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        public void HideLoad()
        {
            LoadDSNhanVien("", "", "", "");
            LoadCongViec();
            LoadPhongBan();
            Find_CongViec.SelectedValue = "TCCCV";
            Find_PhongBan.SelectedValue = "TCCPB";
            Find_Gender.SelectedItem = "Tất cả giới tính";
        }
        private void FirstSetup()
        {
            More_Infor.Visible = false;
            More_HopDongNV.Visible = false;
            GoTo_Health.Visible = false;
        }
        public async void Infor_Load(object sender, EventArgs e)
        {
            FirstSetup();
            await Task.Delay(1000);
            HideLoad();
        }

        private void LoadDSNhanVien(String MaPB, String MaCV, String GioiTinh, String TenNV)
        {
            dgv.Columns.Clear();
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 60;
            DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            imgCol.HeaderText = "Ảnh";
            imgCol.Name = "ANH";
            dgv.Columns.Add(imgCol);
            dgv.Columns.Add("MANV", "Mã NV");
            dgv.Columns.Add("HOLOT", "Họ lót");
            dgv.Columns.Add("TENNV", "Tên NV");
            dgv.Columns.Add("NAMSINH", "Năm sinh");
            dgv.Columns.Add("GIOITINH", "Giới tính");
            dgv.Columns.Add("MAPB", "Mã PB");
            dgv.Columns.Add("MACV", "Mã CV");
            dgv.Columns.Add("HDLD", "HĐLĐ");
            this.Controls.Add(dgv);
            DataTable dt = BLL_HRM_INFOR.ComfirmLoadNhanVien(MaPB, MaCV, GioiTinh, TenNV);

            foreach (DataRow row in dt.Rows)
            {
                byte[] imgBytes = row["ANH"] != DBNull.Value ? (byte[])row["ANH"] : null;
                Image img = null;
                if (imgBytes != null)
                {
                    using (MemoryStream ms = new MemoryStream(imgBytes))
                    {
                        img = Image.FromStream(ms);
                    }
                }

                dgv.Rows.Add(
                    img,
                    row["MANV"].ToString(),
                    row["HOLOT"].ToString(),
                    row["TENNV"].ToString(),
                    row["NAMSINH"].ToString(),
                    (bool)row["GIOITINH"] ? "Nam" : "Nữ",
                    row["MAPB"].ToString(),
                    row["MACV"].ToString(),
                    Convert.ToDateTime(row["HDLD"]).ToShortDateString()
                );
            }
        }
        private void LoadCongViec()
        {
            DataTable dt = BLL_HRM_INFOR.ComfirmLoadCongViec();
            DataRow row = dt.NewRow();
            row["MaCV"] = "TCCCV";
            row["TenCV"] = "Tất cả công việc";

            dt.Rows.InsertAt(row, 0);

            Find_CongViec.DataSource = null;
            Find_CongViec.ValueMember = "MACV";
            Find_CongViec.DisplayMember = "TENCV";
            Find_CongViec.DataSource = dt;

            More_CongViecNV.ValueMember = "MACV";
            More_CongViecNV.DisplayMember = "TENCV";
            More_CongViecNV.DataSource = dt;
        }
        private void LoadPhongBan()
        {
            DataTable dt = BLL_HRM_INFOR.ComfirmLoadPhongBan();
            DataRow row = dt.NewRow();
            row["MaPB"] = "TCCPB";

            row["TenPB"] = "Tất cả phòng ban";
            dt.Rows.InsertAt(row, 0);
            Find_PhongBan.DataSource = null;
            Find_PhongBan.ValueMember = "MAPB";
            Find_PhongBan.DisplayMember = "TENPB";
            Find_PhongBan.DataSource = dt;

            More_PhongBanNV.ValueMember = "MAPB";
            More_PhongBanNV.DisplayMember = "TENPB";
            More_PhongBanNV.DataSource = dt;
        }

        private void ExportExcel_Click(object sender, EventArgs e)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DataTable dt = new DataTable();


            dt.Columns.Add("STT");

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col is DataGridViewImageColumn) continue; 
                dt.Columns.Add(col.HeaderText);
            }

            int stt = 1;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    DataRow dr = dt.NewRow();
                    dr[0] = stt++; 

                    int colIndex = 1;
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        if (col is DataGridViewImageColumn) continue;
                        dr[colIndex++] = row.Cells[col.Index].Value?.ToString();
                    }

                    dt.Rows.Add(dr);
                }
            }
            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(dt, "Danh sách nhân viên");

                ws.Row(1).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
                Random rand = new Random();

                int randomNumber = rand.Next(100000, 1000000);

                string dateTimeString = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                saveFileDialog.FileName = $"DsNhanVien_{dateTimeString}_{randomNumber}.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    wb.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    log.ActionCode = "Exp";
                    log.Description = "Đã xuất một file Exp";
                    BLL_LOG.InsertLog(log);
                }
            }
        }
        private void setFalseAll()
        {
            Find_BTN.Enabled = false;
            Find_Name.Enabled = false;
            Find_PhongBan.Enabled = false;
            Find_CongViec.Enabled = false;
            Add_Button.Enabled = false;
            Find_Gender.Enabled = false;
            ExportExcel.Enabled = false;
        }
        private void setTrueAll()
        {
            Find_BTN.Enabled = true;
            Find_Name.Enabled = true;
            Find_PhongBan.Enabled = true;
            Find_Gender.Enabled = true;
            Find_CongViec.Enabled = true;
            Add_Button.Enabled = true;
            ExportExcel.Enabled = true;
        }
        private void moreSetTrueAll()
        {
            More_HoVaTenNV.Enabled = true;
            More_MaNV.Enabled = true;
            More_NamSinhNV.Enabled = true;
            More_PhongBanNV.Enabled = true;
            More_CongViecNV.Enabled = true;
            More_NamNV.Enabled = true;
            More_NuNV.Enabled = true;
            More_NuNV.Visible = true;
            More_NamNV.Visible = true;
            More_txtHoVaTenNV.Visible = true;
            More_ChangePic.Visible = true;
            More_BtnEditOK.Visible = true;
        }
        private void moreSetFalseAll()
        {
            More_HoVaTenNV.Enabled = false;
            More_MaNV.Enabled = false;
            More_NamSinhNV.Enabled = false;
            More_PhongBanNV.Enabled = false;
            More_CongViecNV.Enabled = false;
            More_NamNV.Enabled = false;
            More_NuNV.Enabled = false;
            More_txtHoVaTenNV.Visible = false;
            More_ChangePic.Visible = false;
            More_BtnEditOK.Visible = false;
            Add_Button_OK.Visible = false;
        }
        private string SafeToString(object value)
        {
            return value != null ? value.ToString() : "";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            setFalseAll();
            GoTo_Health.Visible = true;
            More_Infor.Visible = true;
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    DataGridViewRow row = dgv.Rows[e.RowIndex];
                    if (row.Cells["MANV"].Value == null)
                    {
                        More_Infor.Visible = false;
                        MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    nv.MANV = row.Cells["MANV"].Value.ToString();
                    nv.HOLOT = row.Cells["HOLOT"].Value.ToString();
                    nv.TENNV = row.Cells["TENNV"].Value.ToString();


                    if (row.Cells["GIOITINH"].Value.ToString() == "Nam")
                    {
                        nv.GIOITINH = true;
                    }
                    else
                    {
                        nv.GIOITINH = false;
                    }
                    nv.MAPB = row.Cells["MAPB"].Value.ToString();
                    nv.MACV = row.Cells["MACV"].Value.ToString();
                    nv.HDLD = Convert.ToDateTime(row.Cells["HDLD"].Value.ToString());
                    nv.NAMSINH = Convert.ToInt16(row.Cells["NAMSINH"].Value.ToString());
                    object cellValue = row.Cells["ANH"].Value;

                    if (cellValue != DBNull.Value && cellValue != null)
                    {
                        if (cellValue is Image img)
                        {
                            nv.ANH = ConvertImageToByteArray(img);
                            More_Pic.Image = ConvertByteArrayToImage(nv.ANH);
                        }
                        else
                        {
                            nv.ANH = null;
                            More_Pic.Image = Image.FromFile("D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\picNV\\defaultAnhNV.png");
                        }
                    }
                    else
                    {
                        nv.ANH = null;
                        More_Pic.Image = Image.FromFile("D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\picNV\\defaultAnhNV.png");
                    }
                    if (nv.GIOITINH)
                    {
                        More_NamNV.Visible = true;
                        More_NuNV.Visible = false;
                    }
                    else
                    {
                        More_NuNV.Visible = true;
                        More_NamNV.Visible = false;
                    }
                    More_BtnDel.Visible = true;
                    More_BtnEdit.Visible = true;
                    More_XemHopDong.Visible = true;
                    More_NuNV.ForeColor = Color.White;
                    More_NamNV.ForeColor = Color.White;
                    More_txtHoVaTenNV.TextValue = "";
                    More_txtHoVaTenNV.Location = new Point(341, -3);
                    More_HoVaTenNV.Text = nv.HOLOT + " " + nv.TENNV;
                    More_MaNV.TextValue = nv.MANV;
                    More_NamSinhNV.TextValue = nv.NAMSINH.ToString();
                    More_PhongBanNV.SelectedValue = nv.MAPB;
                    More_CongViecNV.SelectedValue = nv.MACV;

                }
                moreSetFalseAll();
            }
            catch
            {
                return;

            }
            
        }

        private void More_Out_Click(object sender, EventArgs e)
        {
            More_Infor.Visible = false;
            More_HopDongNV.Visible = false;
            Find_CongViec.SelectedValue = "TCCCV";
            Find_PhongBan.SelectedValue = "TCCPB";
            setTrueAll();
        }


        private void More_XemHopDong_Click(object sender, EventArgs e)
        {
            if(More_HopDongNV_flag == true)
            {
                More_HopDongNV.Visible = false;
                More_HopDongNV_flag = false;
                return;
            }
            else
            {
                More_HopDongNV.Visible = true;
                More_HopDongNV_flag = true;
                More_HopDongNV_Ngay.Text = nv.HDLD.Day.ToString();
                More_HopDongNV_Thang.Text = nv.HDLD.Month.ToString();
                More_HopDongNV_Nam.Text = nv.HDLD.Year.ToString();
                More_HopDongNV_HoVaTen.Text = nv.HOLOT + " " + nv.TENNV;
                More_HopDongNV_ChuKi_HoVaTen.Text = nv.HOLOT + " " + nv.TENNV;
                More_HopDongNV_ChuKi_Ten.Text = nv.TENNV;
                return;
            }
        }

        private void More_HopDongNv_Out_Click(object sender, EventArgs e)
        {
            More_HopDongNV.Visible = false;
        }

        private void More_BtnEdit_Click(object sender, EventArgs e)
        {
            moreSetTrueAll();
            More_txtHoVaTenNV.TextValue = More_HoVaTenNV.Text;
        }

        private void More_ChangePic_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string selectedImagePath = ofd.FileName;
                    More_Pic.Image = Image.FromFile(selectedImagePath);
                    More_Pic.Tag = selectedImagePath;         
                }
            }
        }
        public static byte[] ConvertImageToByteArray(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (Bitmap bmp = new Bitmap(img))
                {
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                }
                return ms.ToArray();
            }
        }

        public static Image ConvertByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }


        private void More_BtnEditOK_Click(object sender, EventArgs e)
        {
            try
            {
                string hoten = More_txtHoVaTenNV.Text.Trim();
                string holot = "";
                string tennv = "";
                string[] parts;
                if (!String.IsNullOrWhiteSpace(More_txtHoVaTenNV.TextValue.ToString().Trim()))
                {
                    parts = More_txtHoVaTenNV.TextValue.ToString().Trim().Split(' ');
                }
                else parts = More_HoVaTenNV.Text.ToString().Trim().Split(' ');
                tennv = parts.Last();
                holot = string.Join(" ", parts.Take(parts.Length - 1));

                nv.ANH = More_Pic.Image != null ? ConvertImageToByteArray(More_Pic.Image) : null;
                nv.HOLOT = holot;
                nv.TENNV = tennv;
                nv.NAMSINH = Convert.ToInt16(More_NamSinhNV.TextValue);
                nv.GIOITINH = More_NamNV.ForeColor == Color.Red ? true : false;
                nv.MACV = More_CongViecNV.SelectedValue.ToString();
                String newMaNV = More_MaNV.TextValue.ToString().Trim();
                string pb = More_PhongBanNV.SelectedValue.ToString().Trim();
                if (newMaNV.Count() > 10 || newMaNV.Count() < 6)
                {
                    MessageBox.Show("Mã nhân viên phải từ 6 đến 10 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (String.IsNullOrWhiteSpace(More_txtHoVaTenNV.TextValue.ToString().Trim()))
                {
                    MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (More_PhongBanNV.SelectedValue == null || More_PhongBanNV.SelectedValue.ToString() == "TCCPB")
                {
                    MessageBox.Show("Vui lòng chọn phòng ban!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (More_CongViecNV.SelectedValue == null || More_CongViecNV.SelectedValue.ToString() == "TCCCV")
                {
                    MessageBox.Show("Vui lòng chọn công việc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (More_NamSinhNV.TextValue.ToString().Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập năm sinh nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string nsStr = More_NamSinhNV.TextValue.ToString().Trim();
                if (!int.TryParse(nsStr, out int namSinh))
                {
                    MessageBox.Show("Năm sinh chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (namSinh < 1900 || namSinh > DateTime.Now.Year)
                {
                    MessageBox.Show("Năm sinh không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    int check = BLL_HRM_INFOR.ComfirmEditNhanVien(nv, newMaNV, More_PhongBanNV.SelectedValue.ToString());
                    if (check == 2)
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        More_HoVaTenNV.Text = nv.HOLOT + " " + nv.TENNV;
                        moreSetFalseAll();
                        log.ActionCode = "Set";
                        log.Description = "Đã chỉnh sửa nhân viên có mã " + nv.MANV;
                        LoadDSNhanVien("", "", "", "");
                        BLL_LOG.InsertLog(log);
                    }
                    else if (check == 1)
                    {
                        MessageBox.Show("Nhân viên đang là trưởng phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        More_PhongBanNV.SelectedValue = nv.MAPB;
                        return;

                    }
                    else
                    {
                        MessageBox.Show("Mã Nhân viên đã tồn tại! Cập nhật thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        More_MaNV.TextValue = nv.MANV;
                        return;

                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show("Lỗi SQL: " + sqlEx.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi chung: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch { }
            
        }

        private void Add_Button_Click(object sender, EventArgs e)
        {
            
            More_txtHoVaTenNV.Location = new Point(157, -4);
            More_txtHoVaTenNV.TextValue = "";
            More_NamSinhNV.TextValue = "";
            More_HoVaTenNV.Text = "";
            More_MaNV.TextValue = "";
            More_Pic.Image = null;

            More_Infor.Visible = true;
            More_NuNV.Visible = true;
            More_NamNV.Visible = true;
            Add_Button_OK.Visible = true;
            moreSetTrueAll();

            More_BtnEdit.Visible = false;
            More_XemHopDong.Visible = false;
            More_BtnDel.Visible = false;
            More_BtnEditOK.Visible = false;
        }

        private void More_NamNV_Click(object sender, EventArgs e)
        {
            nv.GIOITINH = true;
            More_NamNV.ForeColor = Color.Red;
            More_NuNV.ForeColor = Color.White;
        }

        private void More_NuNV_Click(object sender, EventArgs e)
        {
            nv.GIOITINH = false;
            More_NuNV.ForeColor = Color.Red;
            More_NamNV.ForeColor = Color.White;
        }

        private void Add_Button_OK_Click(object sender, EventArgs e)
        {
            if(String.IsNullOrWhiteSpace(More_txtHoVaTenNV.TextValue.ToString().Trim()))
            {
                MessageBox.Show("Vui lòng nhập họ tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (String.IsNullOrWhiteSpace(More_MaNV.TextValue.ToString().Trim()))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if(More_MaNV.TextValue.ToString().Trim().Length > 10 || More_MaNV.TextValue.ToString().Trim().Length < 6)
            {
                MessageBox.Show("Mã nhân viên phải từ 6 đến 10 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (More_NamSinhNV.TextValue.ToString().Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập năm sinh nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nsStr = More_NamSinhNV.TextValue.ToString().Trim();
            if (!int.TryParse(nsStr, out int namSinh))
            {
                MessageBox.Show("Năm sinh chỉ được nhập số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (namSinh < 1900 || namSinh > DateTime.Now.Year)
            {
                MessageBox.Show("Năm sinh không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (More_NamNV.ForeColor == Color.White && More_NuNV.ForeColor == Color.White)
            {
                MessageBox.Show("Vui lòng chọn giới tính nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(More_PhongBanNV.SelectedValue == null || More_PhongBanNV.SelectedValue.ToString() == "TCCPB")
            {
                MessageBox.Show("Vui lòng chọn phòng ban!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (More_CongViecNV.SelectedValue == null || More_CongViecNV.SelectedValue.ToString() == "TCCCV")
            {
                MessageBox.Show("Vui lòng chọn công việc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(More_Pic.Image == null)
            {
                MessageBox.Show("Vui lòng chọn ảnh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                String[] parts = More_txtHoVaTenNV.TextValue.ToString().Trim().Split(' ');
                nv.TENNV = parts.Last();
                nv.HOLOT = string.Join(" ", parts.Take(parts.Length - 1));
                nv.MANV = More_MaNV.TextValue.ToString().Trim();
                nv.NAMSINH = Convert.ToInt16(More_NamSinhNV.TextValue);
                nv.MAPB = More_PhongBanNV.SelectedValue.ToString();
                nv.MACV = More_CongViecNV.SelectedValue.ToString();
                nv.ANH = More_Pic.Image != null ? ConvertImageToByteArray(More_Pic.Image) : null;
                nv.HDLD = DateTime.Now;
                if (BLL_HRM_INFOR.ComfirmAddNhanVien(nv))
                {
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GoTo_Health.Visible = true;
                    LoadDSNhanVien("", "", "", "");
                    More_Infor.Visible = false;
                    moreSetTrueAll();
                    Find_CongViec.SelectedValue = "TCCCV";
                    Find_PhongBan.SelectedValue = "TCCPB";
                    log.ActionCode = "Add";
                    log.Description = "Đã thêm một nhân viên có mã " + nv.MANV;
                    BLL_LOG.InsertLog(log);
                }
                else
                {
                    MessageBox.Show("Mã Nhân viên đã tồn tại! Thêm thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch 
            {
            }
        }


        private void More_BtnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (!BLL_HRM_INFOR.ComfirmDeleteNhanVien(nv))
                    {
                        MessageBox.Show("Nhân viên là trưởng phòng không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    LoadDSNhanVien("", "", "", "");
                    More_Infor.Visible = false;
                    setTrueAll();
                    Find_CongViec.SelectedValue = "TCCCV";
                    Find_PhongBan.SelectedValue = "TCCPB";
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    log.ActionCode = "Del";
                    log.Description = "Đã xóa một nhân viên có mã " + nv.MANV;
                    BLL_LOG.InsertLog(log);
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Lỗi SQL: " + sqlEx.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chung: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void Find_BTN_Click(object sender, EventArgs e)
        {
            string gender = "";
            string phongban = "";
            string congviec = "";
            if (Find_Gender.SelectedItem?.ToString() != "Tất cả giới tính")
            {
                gender = Find_Gender.SelectedItem?.ToString(); 
            }
            if (Find_CongViec.SelectedValue != null && Find_CongViec.SelectedValue.ToString() != "TCCCV")
            {
                congviec = Find_CongViec.SelectedValue.ToString();
            }
            if(Find_PhongBan.SelectedValue != null && Find_PhongBan.SelectedValue.ToString() != "TCCPB")
            {
                phongban = Find_PhongBan.SelectedValue.ToString();
            }   
            LoadDSNhanVien(
                phongban,
                congviec,
                gender,
                Find_Name.TextValue
            );
        }

        private void GoTo_Health_Click(object sender, EventArgs e)
        {
            parentForm.visibleTab_Health(nv.MANV);
        }
    }
}
