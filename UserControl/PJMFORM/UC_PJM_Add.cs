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
    public partial class UC_PJM_Add : UserControl
    {
        public FlagHJM_Add flagHjm = new FlagHJM_Add();
        DuAnModel duAnModel = new DuAnModel();
        SubForms.PJMForm pJMFORM;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_PJM_Add(SubForms.PJMForm pJMFORM, ACTIVITILOG aCTIVITILOG)
        {
            InitializeComponent();
            this.pJMFORM = pJMFORM;
            setChoose("DangKy");
            log = aCTIVITILOG;
            setDefault();
        }
        public void setChoose(string choose)
        {
            Color active = Color.FromArgb(170, 69, 3);
            Color inactive = Color.LightGray;

            TienTrinh_DangKy.BackColor = active;
            TienTrinh_DangKy_Line.BackColor = choose == "DangKy" ? inactive : active;
            TienTrinh_ThongTin.BackColor = choose == "ThongTin" || choose == "XacNhan" ? active : inactive;
            TienTrinh_ThongTin_Line.BackColor = choose == "XacNhan" ? active : inactive;
            TienTrinh_XacNhan.BackColor = choose == "XacNhan" ? active : inactive;
        }
        private void setDefault()
        {
            UC_PJM_Add_Register uc = new UC_PJM_Add_Register(duAnModel, flagHjm, this, pJMFORM, log);
            AddMainPanel.Controls.Clear();
            AddMainPanel.Controls.Add(uc);
        }
        private void TienTrinh_BtnDangKy_Click(object sender, EventArgs e)
        {
            setChoose("DangKy");
            setDefault();
        }

        private void TienTrinh_BtnThongTin_Click(object sender, EventArgs e)
        {
            if (!flagHjm.FlagDangKy)
            {
                MessageBox.Show("Vui lòng hoàn thành \"Đăng ký hợp đồng \"");
                return;
            }
            setChoose("ThongTin");
            UC_PJM_Add_Infor uC_PJM_Add_Infor = new UC_PJM_Add_Infor(duAnModel, flagHjm, this, pJMFORM, log);
            uC_PJM_Add_Infor.Dock = DockStyle.Fill;
            this.AddMainPanel.Controls.Clear();
            this.AddMainPanel.Controls.Add(uC_PJM_Add_Infor);
        }

        private void TienTrinh_BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (!flagHjm.FlagDangKy)
            {
                MessageBox.Show("Vui lòng hoàn thành \"Đăng ký hợp đồng \"");
                return;
            }
            if (!flagHjm.FlagThongTin)
            {
                MessageBox.Show("Vui lòng hoàn thành \"Thông tin dự án \"");
                return;
            }
            setChoose("XacNhan");
            UC_PJM_Add_Comfirm uC_PJM_Add_Comfirm = new UC_PJM_Add_Comfirm(duAnModel, flagHjm, this, pJMFORM, log);
            uC_PJM_Add_Comfirm.Dock = DockStyle.Fill;
            this.AddMainPanel.Controls.Clear();
            this.AddMainPanel.Controls.Add(uC_PJM_Add_Comfirm);
        }

        private void UC_PJM_Add_Load(object sender, EventArgs e)
        {

        }
    }
}
