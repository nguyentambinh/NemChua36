using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
namespace _15NgayCuoiCung.HRMForm
{
    public partial class HRM_Health : UserControl
    {
        THONGTINSUCKHOE sk = new THONGTINSUCKHOE();
        THONGTINBAOHIEM bh = new THONGTINBAOHIEM();
        NHANVIEN nv = new NHANVIEN();
        private string manv = "";
        String goToManv = "";
        ACTIVITILOG log = new ACTIVITILOG();
        public HRM_Health(string manv, ACTIVITILOG log)
        {
            InitializeComponent();
            goToManv = manv;
            LoadDataNhanVien();
            setFalseAll();
            this.log = log;
        }
        public void LoadDataNhanVien()
        {
            DataTable dt = BLL_HRM_HEALTH.ComfirmLoadNhanVien();
            DataRow row = dt.NewRow();
            row["MANV"] = "XXXXXX";
            row["HOVATEN"] = "Chọn nhân viên";
            dt.Rows.InsertAt(row, 0);
            
            Choose_NhanVien.ValueMember = "MANV";
            Choose_NhanVien.DisplayMember = "HOVATEN";
            Choose_NhanVien.DataSource = dt;
            if (goToManv == "")
            {
                Choose_NhanVien.SelectedValue = "XXXXXX";
            }
            else
            {
                Choose_NhanVien.SelectedValue = goToManv;
            }
        }
        private void hideUnderline()
        {
            
        }
        private void HRM_Health_Load(object sender, EventArgs e)
        {
            hideUnderline();
            SucKhoe_BaoHiem_BtnEdit.Visible = false;
        }
        private void clearData()
        {
            Value_Height.TextValue = "";
            Value_Weight.TextValue = "";
            Value_Illness.TextValue = "";
            Value_Visible.TextValue = "";
            Value_UpdateDate.Value = DateTime.Now;
            nv = new NHANVIEN();
            sk = new THONGTINSUCKHOE();
            bh = new THONGTINBAOHIEM();
        }
        private async void Choose_NhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            clearData();
            if (Choose_NhanVien.SelectedValue == null || Choose_NhanVien.SelectedValue.ToString() == "XXXXXX")
            {
                return;
            }
            await Task.Delay(2000);
            try
            {
                SucKhoe_BaoHiem_BtnEdit.Visible = true;
                // Lấy thông tin sức khỏe
                BLL_HRM_HEALTH.ComfirmGetThongTinSucKhoe(sk, Choose_NhanVien.SelectedValue.ToString());

                Value_Height.TextValue = (sk.CHIEUCAO == 0 || string.IsNullOrEmpty(sk.CHIEUCAO.ToString())) ? "Chưa cập nhật" : sk.CHIEUCAO.ToString();
                Value_Weight.TextValue = (sk.CANNANG == 0 || string.IsNullOrEmpty(sk.CANNANG.ToString())) ? "Chưa cập nhật" : sk.CANNANG.ToString();
                Value_Illness.TextValue = string.IsNullOrEmpty(sk.TIENSUBENH) ? "Chưa cập nhật" : sk.TIENSUBENH;
                Value_Visible.TextValue = (sk.THILUCTREN10 == 0 || string.IsNullOrEmpty(sk.THILUCTREN10.ToString())) ? "Chưa cập nhật" : sk.THILUCTREN10.ToString();
                Value_UpdateDate.Value = (sk.NGAYCAPNHAT == null || sk.NGAYCAPNHAT < new DateTime(1950, 1, 1)) ? DateTime.Now : sk.NGAYCAPNHAT;
                Display_Height.Text = (sk.CHIEUCAO == 0 || string.IsNullOrEmpty(sk.CHIEUCAO.ToString())) ? "Chưa cập nhật" : sk.CHIEUCAO.ToString() + " cm";
                Display_Weight.Text = (sk.CANNANG == 0 || string.IsNullOrEmpty(sk.CANNANG.ToString())) ? "Chưa cập nhật" : sk.CANNANG.ToString() + " kg";
                Display_Visible.Text = (sk.THILUCTREN10 == 0 || string.IsNullOrEmpty(sk.THILUCTREN10.ToString())) ? "Chưa cập nhật" : sk.THILUCTREN10.ToString() + "/10";

                Pic_Main.Size =
                    new Size(
                        Pic_Main.Width,
                        (sk.CHIEUCAO == 0 || string.IsNullOrEmpty(sk.CHIEUCAO.ToString())) ? 170 : sk.CHIEUCAO * 2
                    );
                Pic_Height.Size =
                    new Size(
                        Pic_Height.Width,
                        (sk.CHIEUCAO == 0 || string.IsNullOrEmpty(sk.CHIEUCAO.ToString())) ? 170 : sk.CHIEUCAO * 2

                    );
                bh.SOBAOHIEM = "";
                // Lấy thông tin bảo hiểm
                BLL_HRM_HEALTH.ComfirmGetThongTinBaoHiem(bh, Choose_NhanVien.SelectedValue.ToString());
                BLL_HRM_HEALTH.ComfirmGetThongTinNhanVien(nv, Choose_NhanVien.SelectedValue.ToString());
                if (bh.SOBAOHIEM == null || bh.SOBAOHIEM.Length < 4)
                {
                    BaoHiem_MS0.Text = "0";
                    BaoHiem_MS1.Text = "0";
                    BaoHiem_MS2.Text = "0";
                    BaoHiem_MS3.Text = "0";
                }
                else
                {
                    BaoHiem_MS0.Text = bh.SOBAOHIEM[0].ToString();
                    BaoHiem_MS1.Text = bh.SOBAOHIEM[1].ToString();
                    BaoHiem_MS2.Text = bh.SOBAOHIEM[2].ToString();
                    BaoHiem_MS3.Text = bh.SOBAOHIEM[3].ToString();
                }
                BaoHiem_lbHoVaTen.Text = nv.HOLOT + " " + nv.TENNV;
                BaoHiem_NamSinh.Text = nv.NAMSINH.ToString();
                if (bh.THOIHAN == null || bh.THOIHAN < new DateTime(1950, 1, 1))
                {
                    BaoHiem_ThoiHan_Display.Text = "Chưa cập nhật";
                }
                else
                {
                    BaoHiem_ThoiHan_Display.Text = bh.THOIHAN.ToString("dd/MM/yyyy");
                }

                BaoHiem_Loai.Text = bh.LOAIBAOHIEM != null ? bh.LOAIBAOHIEM.ToUpper() : "";
                setFalseAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return;
            }
        }
        private void setFalseAll()
        {
            Value_Height.Enabled = false;
            Value_Weight.Enabled = false;
            Value_Illness.Enabled = false;
            Value_Visible.Enabled = false;
            Value_UpdateDate.Enabled = false;
            BaoHiem_Update_MS.Enabled = false;
            BaoHiem_ThoiHan_Name.Visible = false;
            BaoHiem_ThoiHan_Value.Visible = false;
            SucKhoe_BaoHiem_BtnCancle.Visible = false;
            SucKhoe_BaoHiem_BtnSave.Visible = false;
            BaoHiem_Loai_Name.Visible = false;
            BaoHiem_Loai_Value.Visible = false;
            BaoHiem_Update_MS.Visible = false;
        }
        private void setTrueAll()
        {
            Value_Height.Enabled = true;
            Value_Weight.Enabled = true;
            Value_Illness.Enabled = true;
            Value_Visible.Enabled = true;
            Value_UpdateDate.Enabled = true;
            BaoHiem_Update_MS.Enabled = true;
            BaoHiem_ThoiHan_Name.Visible = true;
            BaoHiem_ThoiHan_Value.Visible = true;
            SucKhoe_BaoHiem_BtnCancle.Visible = true;
            SucKhoe_BaoHiem_BtnSave.Visible = true;
            BaoHiem_Loai_Name.Visible = true;
            BaoHiem_Loai_Value.Visible = true;
            BaoHiem_Update_MS.Visible = true;
        }
        private void SucKhoe_BaoHiem_BtnEdit_Click(object sender, EventArgs e)
        {
            setTrueAll();
            BaoHiem_Update_MS.TextValue = BaoHiem_MS0.Text + BaoHiem_MS1.Text + BaoHiem_MS2.Text + BaoHiem_MS3.Text;
            BaoHiem_Loai_Value.Text = bh.LOAIBAOHIEM;
            manv = Choose_NhanVien.SelectedValue.ToString();
            if (bh.THOIHAN == null || bh.THOIHAN < new DateTime(1950, 1, 1))
            {
                BaoHiem_ThoiHan_Value.Value = DateTime.Now;
            }
            else
            {
                BaoHiem_ThoiHan_Value.Value = (DateTime)bh.THOIHAN;
            }

        }

        private void SucKhoe_BaoHiem_BtnCancle_Click(object sender, EventArgs e)
        {
            Choose_NhanVien.SelectedValue = "XXXXXX";
            Choose_NhanVien.SelectedValue = manv;
            setFalseAll();
        }
        private bool kiemTraUpdateBaoHiem()
        {
            if (String.IsNullOrEmpty(BaoHiem_Update_MS.TextValue.Trim().ToString()))
            {
                MessageBox.Show("Mã số bảo hiểm không được để trống");
                return false;
            }
            else if (BaoHiem_Update_MS.TextValue.Trim().Count() != 4)
            {
                MessageBox.Show("Mã số bảo hiểm phải đúng 4 số");
                return false;
            }

            DateTime thoiHan = BaoHiem_ThoiHan_Value.Value;
            int namSinh = nv.NAMSINH;
            DateTime ngayHienTai = DateTime.Now;

            if (thoiHan.Year <= namSinh)
            {
                MessageBox.Show("Thời hạn bảo hiểm phải sau năm sinh của nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            return true;
        }
        private void setupDataBaoHiem()
        {
            bh.MANV = Choose_NhanVien.SelectedValue.ToString();
            bh.SOBAOHIEM = BaoHiem_Update_MS.TextValue;
            bh.THOIHAN = BaoHiem_ThoiHan_Value.Value;
            bh.LOAIBAOHIEM = BaoHiem_Loai_Value.Text;
        }
        private bool kiemTraUpdateSucKhoe()
        {
            // Chiều cao
            string height = Value_Height.TextValue.Trim();
            if (string.IsNullOrEmpty(height) || height.Equals("Chưa cập nhật", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Chiều cao không được để trống hoặc là 'Chưa cập nhật'");
                return false;
            }
            if (!int.TryParse(height, out int heightValue) || heightValue <= 0)
            {
                MessageBox.Show("Chiều cao không hợp lệ (phải là số dương)");
                return false;
            }

            // Cân nặng
            string weight = Value_Weight.TextValue.Trim();
            if (string.IsNullOrEmpty(weight) || weight.Equals("Chưa cập nhật", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Cân nặng không được để trống hoặc là 'Chưa cập nhật'");
                return false;
            }
            if (!int.TryParse(weight, out int weightValue) || weightValue <= 0)
            {
                MessageBox.Show("Cân nặng không hợp lệ (phải là số dương)");
                return false;
            }

            // Thị lực
            string visible = Value_Visible.TextValue.Trim();
            if (string.IsNullOrEmpty(visible) || visible.Equals("Chưa cập nhật", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Thị lực không được để trống hoặc là 'Chưa cập nhật'");
                return false;
            }
            if (!int.TryParse(visible, out int visibleValue) || visibleValue < 0 || visibleValue > 10)
            {
                MessageBox.Show("Thị lực không hợp lệ (phải là số từ 0 đến 10)");
                return false;
            }

            // Tiền sử bệnh
            string illness = Value_Illness.TextValue.Trim();
            if (string.IsNullOrEmpty(illness) || illness.Equals("Chưa cập nhật", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Tiền sử bệnh không được để trống hoặc là 'Chưa cập nhật'");
                return false;
            }
            return true;
        }
        private void setupDataSucKhoe()
        {
            sk.MANV = Choose_NhanVien.SelectedValue.ToString();
            sk.CHIEUCAO = Convert.ToByte(Value_Height.TextValue);
            sk.CANNANG = Convert.ToByte(Value_Weight.TextValue);
            sk.TIENSUBENH = Value_Illness.TextValue;
            sk.THILUCTREN10 = Convert.ToByte(Value_Visible.TextValue);
            sk.NGAYCAPNHAT = Value_UpdateDate.Value;
        }
        private void SucKhoe_BaoHiem_BtnSave_Click(object sender, EventArgs e)
        {        
            try 
            {
                if (!kiemTraUpdateBaoHiem()) return;
                if (!kiemTraUpdateSucKhoe()) return;
                String old_MaBH = bh.SOBAOHIEM;
                String new_MaBH = BaoHiem_Update_MS.TextValue.Trim();
                setupDataBaoHiem();
                if (old_MaBH == new_MaBH)
                {
                    if(BLL_HRM_HEALTH.ComfirmUpdateBaoHiem(bh, nv))
                    {
                        MessageBox.Show("Đã thêm thành công bảo hiểm");
                        log.ActionCode = "Add";
                        log.Description = "Đã thêm thành công bảo hiểm cho nhân viên có mã " + nv.MANV;
                        BLL_LOG.InsertLog(log);
                    }
                    else
                    {
                        MessageBox.Show("Đã cập nhật thành công bảo hiểm");
                        log.ActionCode = "Set";
                        log.Description = "Đã cập nhật thành công bảo hiểm cho nhân viên có mã " + nv.MANV;
                        BLL_LOG.InsertLog(log);
                    }
                }
                else if (!BLL_HRM_HEALTH.checkExistBaoHiem(bh))
                {
                    if (BLL_HRM_HEALTH.ComfirmUpdateBaoHiem(bh, nv))
                    {
                        MessageBox.Show("Đã thêm thành công bảo hiểm");
                        log.ActionCode = "Add";
                        log.Description = "Đã bảo hiểm cho nhân viên có mã " + nv.MANV;
                        BLL_LOG.InsertLog(log);
                    }
                    else
                    {
                        MessageBox.Show("Đã cập nhật thành công bảo hiểm");
                        log.ActionCode = "Set";
                        log.Description = "Đã cập nhật bảo hiểm cho nhân viên có mã " + nv.MANV;
                        BLL_LOG.InsertLog(log);
                    }
                }
                else
                {
                    MessageBox.Show("Mã số bảo hiểm đã tồn tại");
                    return;
                }
                setupDataSucKhoe();
                if(BLL_HRM_HEALTH.ComfirmUpdateSucKhoe(sk, nv))
                {
                    MessageBox.Show("Đã thêm thành công sức khỏe");
                    log.ActionCode = "Add";
                    log.Description = "Đã thêm bảo hiểm cho nhân viên có mã " + nv.MANV;
                    BLL_LOG.InsertLog(log);
                }
                else
                {
                    MessageBox.Show("Đã cập nhật thành công sức khỏe");
                    log.ActionCode = "Set";
                    log.Description = "Đã cập nhật sức khỏe cho nhân viên có mã " + nv.MANV;
                    BLL_LOG.InsertLog(log);
                }
                String manv = nv.MANV;
                Choose_NhanVien.SelectedValue = "XXXXXX";
                Choose_NhanVien.SelectedValue = manv;

                setFalseAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return;
            }
        }

        private void Value_Height_Click(object sender, EventArgs e)
        {
            Value_Height.TextValue = "";
        }

        private void Value_Visible_Click(object sender, EventArgs e)
        {
            Value_Visible.TextValue = "";
        }

        private void Value_Weight_Click(object sender, EventArgs e)
        {
            Value_Weight.TextValue = "";
        }

        private void Value_Illness_Click(object sender, EventArgs e)
        {
            Value_Illness.TextValue = "";   
        }
    }
}
