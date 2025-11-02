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
namespace _15NgayCuoiCung.PJMFORM
{
    public partial class UC_PJM_Add_Infor : UserControl
    {
        DuAnModel duAnModel;
        FlagHJM_Add flagHJM_Add;
        UC_PJM_Add uC_PJM_Add;
        SubForms.PJMForm pJMFORM;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_PJM_Add_Infor(DuAnModel duAnModel, FlagHJM_Add flagHJM_Add, UC_PJM_Add uC_PJM_Add, SubForms.PJMForm pJMFORM, ACTIVITILOG log)
        {
            InitializeComponent();
            this.duAnModel = duAnModel;
            this.flagHJM_Add  = flagHJM_Add;
            this.uC_PJM_Add = uC_PJM_Add;
            this.pJMFORM = pJMFORM;
            txtTienCoc.TextAlign = HorizontalAlignment.Center; 
            txtTienNghiemThu.TextAlign = HorizontalAlignment.Center;
            setDefault();
            LuuVet();
            this.log = log;
        }
        private void LuuVet()
        {
            if (duAnModel.rr.MARR != null)
            {
                txtRuiRo.SelectedValue = duAnModel.rr.MARR;
            }
            else return;
            txtKhuVuc.SelectedValue = duAnModel.kv.MAKV;
            txtLoaiHinh.SelectedValue = duAnModel.lh.MALH;
            txtTienCoc.TextValue = duAnModel.da.TIENCOC.ToString("0");
            txtTienNghiemThu.TextValue = duAnModel.da.TIENNGHIEMTHU_DUTINH.ToString("0");
        }
        private void setDefault()
        {
            DataTable dt = new DataTable();
            dt = BLL_PJM_PROJ.GetToanBoRuiRo();
            txtRuiRo.DataSource = dt;
            txtRuiRo.ValueMember = "MARR";
            txtRuiRo.DisplayMember = "TENRR";

            dt = BLL_PJM_PROJ.GetToanBoKhuVuc();
            txtKhuVuc.DataSource = dt;
            txtKhuVuc.ValueMember = "MAKV";
            txtKhuVuc.DisplayMember = "TENTINH";

            dt = BLL_PJM_PROJ.GetToanBoLoaiHinh();
            txtLoaiHinh.DataSource = dt;
            txtLoaiHinh.ValueMember = "MALH";
            txtLoaiHinh.DisplayMember = "TENLH";
        }

        private void TienTrinh_BtnThongTin_Click(object sender, EventArgs e)
        {
            decimal tienCoc = Convert.ToDecimal(txtTienCoc.TextValue.ToString().Trim());
            decimal tienNghiemThu = Convert.ToDecimal(txtTienNghiemThu.TextValue.ToString().Trim());
            duAnModel.kv.MAKV = txtKhuVuc.SelectedValue.ToString();
            duAnModel.kv.TENTINH = txtKhuVuc.Text.ToString();
            duAnModel.rr.MARR = txtRuiRo.SelectedValue.ToString();
            duAnModel.rr.TENRR = txtRuiRo.Text.ToString();
            duAnModel.lh.MALH = txtLoaiHinh.SelectedValue.ToString();
            duAnModel.lh.TENLH = txtLoaiHinh.Text.ToString();
            duAnModel.da.TIENCOC = tienCoc;
            duAnModel.da.TIENNGHIEMTHU_DUTINH = tienNghiemThu;
            MessageBox.Show("Thêm thông tin cho dự án thành công! Tiếp tục", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            flagHJM_Add.FlagThongTin = true;
            uC_PJM_Add.setChoose("XacNhan");
            UC_PJM_Add_Comfirm uC_PJM_Add_Comfirm = new UC_PJM_Add_Comfirm(duAnModel, flagHJM_Add, uC_PJM_Add, pJMFORM, log);
            uC_PJM_Add_Comfirm.Dock = DockStyle.Fill;
            uC_PJM_Add.AddMainPanel.Controls.Clear();
            uC_PJM_Add.AddMainPanel.Controls.Add(uC_PJM_Add_Comfirm);
        }
       

        private void txtTienCoc_Leave(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(txtTienCoc.TextValue.ToString().Trim()))
                {
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                if (String.IsNullOrEmpty(txtTienNghiemThu.TextValue.ToString().Trim()))
                {
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                decimal tienCoc = Convert.ToDecimal(txtTienCoc.TextValue.ToString().Trim());
                decimal tienNghiemThu = Convert.ToDecimal(txtTienNghiemThu.TextValue.ToString().Trim());
                if (tienCoc < 0)
                {
                    MessageBox.Show("Vui lòng nhập tiền cọc hợp lệ!");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                if (tienNghiemThu < 0)
                {
                    MessageBox.Show("Vui lòng nhập tiền nghiệm thu hợp lệ!");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                if (tienCoc > tienNghiemThu)
                {
                    MessageBox.Show("Tiền cọc không được lớn hơn tiền nghiệm thu");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                string loai = duAnModel.hd.LOAI;
                if (loai == "1" && tienCoc < 50000000)
                {
                    MessageBox.Show("Dự án loại 1 yêu cầu cọc ít nhất 50 triệu đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                else if (loai == "2" && tienCoc < 500000000)
                {
                    MessageBox.Show("Dự án loại 2 yêu cầu cọc ít nhất 500 triệu đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                else if (loai == "3" && tienCoc < 1000000000)
                {
                    MessageBox.Show("Dự án loại 3 yêu cầu cọc ít nhất 1 tỷ đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                else if (loai == "4" && tienCoc < 2000000000)
                {
                    MessageBox.Show("Dự án loại 4 yêu cầu cọc ít nhất 2 tỷ đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                TienTrinh_BtnThongTin.BackColor = Color.FromArgb(170, 69, 3);
                TienTrinh_BtnThongTin.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Giá trị không hợp lệ");
            }
        }

        private void txtTienNghiemThu_Leave(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(txtTienCoc.TextValue.ToString().Trim()))
                {
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                if (String.IsNullOrEmpty(txtTienNghiemThu.TextValue.ToString().Trim()))
                {
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                decimal tienCoc = Convert.ToDecimal(txtTienCoc.TextValue.ToString().Trim());
                decimal tienNghiemThu = Convert.ToDecimal(txtTienNghiemThu.TextValue.ToString().Trim());
                if (tienCoc < 0)
                {
                    MessageBox.Show("Vui lòng nhập tiền cọc hợp lệ!");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                if (tienNghiemThu < 0)
                {
                    MessageBox.Show("Vui lòng nhập tiền nghiệm thu hợp lệ!");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                if (tienCoc > tienNghiemThu)
                {
                    MessageBox.Show("Tiền cọc không được lớn hơn tiền nghiệm thu");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                string loai = duAnModel.hd.LOAI;
                if (loai == "1" && tienCoc < 50000000)
                {
                    MessageBox.Show("Dự án loại 1 yêu cầu cọc ít nhất 50 triệu đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                else if (loai == "2" && tienCoc < 500000000)
                {
                    MessageBox.Show("Dự án loại 2 yêu cầu cọc ít nhất 500 triệu đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                else if (loai == "3" && tienCoc < 1000000000)
                {
                    MessageBox.Show("Dự án loại 3 yêu cầu cọc ít nhất 1 tỷ đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                else if (loai == "4" && tienCoc < 2000000000)
                {
                    MessageBox.Show("Dự án loại 4 yêu cầu cọc ít nhất 2 tỷ đồng");
                    TienTrinh_BtnThongTin.BackColor = Color.LightGray;
                    TienTrinh_BtnThongTin.Enabled = false;
                    return;
                }
                TienTrinh_BtnThongTin.BackColor = Color.FromArgb(170, 69, 3);
                TienTrinh_BtnThongTin.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Giá trị không hợp lệ");
            }

        }
    }
}
