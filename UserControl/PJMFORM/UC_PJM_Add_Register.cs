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
    public partial class UC_PJM_Add_Register : UserControl
    {
        DuAnModel duAnModel;
        FlagHJM_Add flagHJM_Add;
        UC_PJM_Add UC_PJM_Add;
        SubForms.PJMForm pJMFORM;
        bool flagFisrt = false;
        ACTIVITILOG log;
        public UC_PJM_Add_Register(DuAnModel duAnModel, FlagHJM_Add flagHJM_Add, UC_PJM_Add uC_PJM_Add, SubForms.PJMForm pJMFORM, ACTIVITILOG log)
        {
            InitializeComponent();
            this.duAnModel = duAnModel;
            this.flagHJM_Add = flagHJM_Add;
            TienTrinh_BtnDangKy.Visible = false;
            UC_PJM_Add = uC_PJM_Add;
            this.pJMFORM = pJMFORM;
            setGiaTriChoLoai();
            TienTrinh_BtnDangKy.Enabled = false;
            TienTrinh_BtnDangKy.BackColor = Color.LightGray;
            this.log = log;
        }
        private void LuuVet()
        {
            if(duAnModel.hd.TENHD != null)
            {
                txtTenHD.TextValue = duAnModel.hd.TENHD;       
            }else return;
            txtLoaiHD.SelectedValue = duAnModel.hd.LOAI;
            txtNgayBD.Value = duAnModel.hd.NGAYBD;
            txtNgayKT.Value = duAnModel.hd.NGAYKT_DUTINH;
            DangKy_ComfirmPanel.Visible = true;
        }
        private void setGiaTriChoLoai()
        {
            DataTable dtLoaiHD = new DataTable();
            dtLoaiHD.Columns.Add("Key", typeof(int));
            dtLoaiHD.Columns.Add("Value", typeof(string));

            dtLoaiHD.Rows.Add(1, "Loại 1 - Dự án nhỏ, chi phí thấp");
            dtLoaiHD.Rows.Add(2, "Loại 2 - Dự án nhà dân, biệt thự");
            dtLoaiHD.Rows.Add(3, "Loại 3 - Dự án cầu đường, chi phí lớn");
            dtLoaiHD.Rows.Add(4, "Loại 4 - Công trình chính phủ");

            txtLoaiHD.DataSource = dtLoaiHD;
            txtLoaiHD.DisplayMember = "Value";
            txtLoaiHD.ValueMember = "Key";
        }
        private void UC_PJM_Add_Register_Load(object sender, EventArgs e)
        {
            DangKy_ComfirmPanel.Visible = false;
            LuuVet();
        }
        private void DangKy_XacNhanThongTin()
        {
            if (!flagFisrt)
            {
                flagFisrt = true;
                return;
            }
            
            string tenHD = txtTenHD.TextValue?.Trim() ?? "";
            if (String.IsNullOrWhiteSpace(tenHD))
            {
                MessageBox.Show("Hãy điền tên hợp đồng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DangKy_ComfirmPanel.Visible = false;
                TienTrinh_BtnDangKy.Visible = false;
                return;
            }
            if (tenHD.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length < 3)
            {
                MessageBox.Show("Tên hợp đồng phải có ít nhất 3 từ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DangKy_ComfirmPanel.Visible = false;
                TienTrinh_BtnDangKy.Visible = false;
                return;
            }
            if (tenHD.Length > 40)
            {
                MessageBox.Show("Tên hợp đồng không được quá 40 kí tự", "Thông báo");
                DangKy_ComfirmPanel.Visible = false;
                TienTrinh_BtnDangKy.Visible = false;
                return;
            }
            if (txtNgayKT.Value < txtNgayBD.Value)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn ngày bắt đầu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DangKy_ComfirmPanel.Visible = true;

            string rawText = txtTenHD.TextValue?.Trim() ?? "";
            string[] word = rawText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < word.Length; i++)
            {
                word[i] = char.ToUpper(word[i][0]) + word[i].Substring(1).ToLower();
            }
            TenHD.Text = string.Join(" ", word);


            string[] words = tenHD.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string prefix = string.Concat(words[0][0], words[1][0], words[2][0]).ToUpper();

            Random rand = new Random();
            int soNgauNhien = rand.Next(1, 100);
            string suffix = soNgauNhien.ToString("D2"); 

            maHD.Text = prefix + suffix;

            loaiHD.Text = $"Hợp đồng loại {txtLoaiHD.SelectedValue.ToString()}";

            ngayBdKt.Text = $"{txtNgayBD.Value.ToString("dd/MM/yyyy")} - {txtNgayKT.Value.ToString("dd/MM/yyyy")}";
            TienTrinh_BtnDangKy.Visible = true;
        }

        private void txtTenHD_Leave(object sender, EventArgs e)
        {
            if(txtTenHD.TextValue.Length > 0)
            {
                TienTrinh_BtnDangKy.Enabled = true;
                TienTrinh_BtnDangKy.BackColor = Color.FromArgb(170, 69, 3);
            }
            else
            {
                TienTrinh_BtnDangKy.Enabled = false;
                TienTrinh_BtnDangKy.BackColor = Color.LightGray;
            }
            DangKy_XacNhanThongTin();
        }

        private void txtLoaiHD_SelectedIndexChanged(object sender, EventArgs e)
        {
            DangKy_XacNhanThongTin();
        }

        private void txtNgayBD_ValueChanged(object sender, EventArgs e)
        {
            DangKy_XacNhanThongTin();
        }

        private void txtNgayKT_ValueChanged(object sender, EventArgs e)
        {
            DangKy_XacNhanThongTin();
        }

        private void TienTrinh_BtnDangKy_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn chắc chắn đăng ký hợp dồng với thông tin trên chưa?", "Hỏi lại cho chắc", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                string rawText = txtTenHD.TextValue?.Trim() ?? "";
                string[] word = rawText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < word.Length; i++)
                {
                    word[i] = char.ToUpper(word[i][0]) + word[i].Substring(1).ToLower();
                }
                TenHD.Text = string.Join(" ", word);
                String tenhd = TenHD.Text;
                duAnModel.hd.TENHD = tenhd;
                duAnModel.hd.MAHD = maHD.Text;
                if(txtLoaiHD.SelectedValue.ToString().Equals("1"))
                {
                    duAnModel.da.MADA = "1" + duAnModel.hd.MAHD;
                }
                else if(txtLoaiHD.SelectedValue.ToString().Equals("2"))
                {
                    duAnModel.da.MADA = "2" + duAnModel.hd.MAHD;
                }
                else if (txtLoaiHD.SelectedValue.ToString().Equals("3")){
                    duAnModel.da.MADA = "3" + duAnModel.hd.MAHD;
                }
                else
                {
                    duAnModel.da.MADA = "4" + duAnModel.hd.MAHD;
                }
                duAnModel.hd.NGAYBD = txtNgayBD.Value;
                duAnModel.hd.NGAYKT_DUTINH = txtNgayKT.Value;
                duAnModel.hd.LOAI = txtLoaiHD.SelectedValue.ToString();
            }
            UC_PJM_Add.setChoose("ThongTin");
            flagHJM_Add.FlagDangKy = true;
            UC_PJM_Add_Infor uC_PJM_Add_Infor = new UC_PJM_Add_Infor(duAnModel, flagHJM_Add, UC_PJM_Add, pJMFORM, log);
            uC_PJM_Add_Infor.Dock = DockStyle.Fill;   
            UC_PJM_Add.AddMainPanel.Controls.Clear();
            UC_PJM_Add.AddMainPanel.Controls.Add(uC_PJM_Add_Infor);
        }

    }
}
