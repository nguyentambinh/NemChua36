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
using System.Globalization;
using _15NgayCuoiCung.SubForms;
namespace _15NgayCuoiCung.PJMFORM
{
    public partial class UC_PJM_EMP : UserControl
    {
        SubForms.PJMForm pJMForm;
        List<NVDAModel> modelList;
        List<DuAnModel> duAnModelList;
        DuAnModel DuAnModel;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_PJM_EMP(SubForms.PJMForm pJMForm, DuAnModel duAnModel, ACTIVITILOG log)
        {
            InitializeComponent();
            this.pJMForm = pJMForm;
            DuAnModel = duAnModel;
            if (!String.IsNullOrEmpty(DuAnModel.da.MADA))
            {
                hidePanel.Visible = false;
                HienThiDuAnChoosed(duAnModel);
            }
            ShowListNhanVien();
            ShowListDuAnUnChoose();
            pJMForm.setUnChoose("AddNV");
            pJMForm.NameTab_AddNV.ForeColor = Color.FromArgb(170, 69, 3);
            pJMForm.Pic_AddNV.BackgroundImage = Image.FromFile("picture/Pic_DuAn1.png");
            this.log = log;
        }
        private void MotNhanVien_ThemDuAn(NVDAModel model, int index)
        {
            int spacing = 10; 
            int panelsPerRow = 1; 

            if (Panel_DuAnNhanVien.Width > 250)
                panelsPerRow = Panel_DuAnNhanVien.Width / 220;

            int panelWidth = (Panel_DuAnNhanVien.Width - (panelsPerRow + 1) * spacing) / panelsPerRow;
            int panelHeight = 180;

            int posX = (index % panelsPerRow) * (panelWidth + spacing) + spacing;
            int posY = spacing; 


            RoundedPanel panelNV = new RoundedPanel
            {
                Size = new Size(panelWidth, panelHeight),
                BackColor = Color.White,
                BorderThickness = 3,
                BorderRadius = 2,
                BorderColor = Color.LightGray,
                Location = new Point(posX, posY) 
            };


            Label lblTen = new Label
            {
                Text = $"Tên: {model.nv.HOLOT} {model.nv.TENNV}",
                Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
                Location = new Point(10, 10),
                ForeColor = Color.DimGray,
                AutoSize = true
            };

            Label lblGioiTinh = new Label
            {
                Text = $"Giới tính: {(model.nv.GIOITINH ? "Nam" : "Nữ")}",
                Font = new Font("Segoe UI Semibold", 10),
                Location = new Point(10, 40),
                ForeColor = Color.DimGray,
                AutoSize = true
            };

            Label lblPhongBan = new Label
            {
                Text = $"Phòng ban: {model.pb.TENPB}",
                Font = new Font("Segoe UI Semibold", 9),
                Location = new Point(10, 65),
                ForeColor = Color.DarkGray,
                AutoSize = true
            };

            Label lblViTri = new Label
            {
                Text = $"Vị trí: {model.vt.TENCV}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, lblPhongBan.Location.Y + 25),
                ForeColor = Color.DarkGray,
                AutoSize = true
            };

            Button btnThem = new Button
            {
                Text = "Thêm vào dự án",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(panelWidth - 20, 35),
                Location = new Point(10, panelHeight - 45),
                BackColor = Color.FromArgb(170, 69, 3),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThem.FlatAppearance.BorderSize = 0;

            btnThem.Click += (s, e) =>
            {
                if (String.IsNullOrEmpty(DuAnModel.da.MADA))
                {
                    MessageBox.Show("Vui lòng chọn dự án!");
                    return;
                }
                BLL_PJM_PROJ.ComfirmThemNVVaoDuAn(DuAnModel, model.nv.MANV);
                MessageBox.Show("Thêm nhân viên vào dự án thành công!");
                HienThiDuAnChoosed(DuAnModel);
                ShowListNhanVien();
                log.ActionCode = "Add";
                log.Description = "Đã thêm nhân viên có mã " + model.nv.MANV + " vào dự án có mã " + DuAnModel.da.MADA;
                BLL_LOG.InsertLog(log);
            };

            panelNV.Controls.Add(lblTen);
            panelNV.Controls.Add(lblGioiTinh);
            panelNV.Controls.Add(lblPhongBan);
            panelNV.Controls.Add(lblViTri);
            panelNV.Controls.Add(btnThem);

            Panel_DuAnNhanVien.Controls.Add(panelNV);
        }
        public string ToTitleCase(string str)
        {
            if (string.IsNullOrEmpty(str)) return str;

            str = str.ToLower();
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(str);
        }
        private void HienThiDuAnChoosed(DuAnModel model)
        {
            hidePanel.Visible = false;
            NV_TenDA.Text = ToTitleCase(model.hd.TENHD.ToString());
            NhanSu_NgayBdKT.Text = $"{model.hd.NGAYBD.ToString("dd/MM/yyyy")} - {model.hd.NGAYKT_DUTINH.ToString("dd/MM/yyyy")}";
            NhanSu_KhuVuc.Text = model.kv.TENTINH;
            NhanSu_LoaiHinh.Text = model.lh.TENLH;
            NhanSu_SLNV.Text = BLL_PJM_PROJ.GETSLNV(model).ToString();
        }
        private void MotDuAn_HienThi(DuAnModel model, int index)
        {
            int spacing = 10;
            int panelsPerRow = 1;

            if (Panel_DuAnNhanVien.Width > 250)
                panelsPerRow = Panel_DuAnNhanVien.Width / 220;

            int panelWidth = (Panel_DuAnNhanVien.Width - (panelsPerRow + 1) * spacing) / panelsPerRow;
            int panelHeight = 160;

            int posX = (index % panelsPerRow) * (panelWidth + spacing) + spacing;
            int posY = (index / panelsPerRow) * (panelHeight + spacing) + spacing;

            RoundedPanel panelDA = new RoundedPanel
            {
                Size = new Size(panelWidth, panelHeight),
                BackColor = Color.White,
                BorderThickness = 2,
                BorderRadius = 3,
                BorderColor = Color.LightGray,
                Location = new Point(posX, posY)
            };

            Label lblTenDA = new Label
            {
                Text = $"{model.hd.TENHD}",
                Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                ForeColor = Color.Black,
                AutoSize = true
            };

            Label lblLoaiDA = new Label
            {
                Text = $"Loại dự án: {model.hd.LOAI}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 35),
                ForeColor = Color.DimGray,
                AutoSize = true
            };

            Label lblLoaiHinh = new Label
            {
                Text = $"Loại hình: {model.lh.TENLH}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 55),
                ForeColor = Color.DimGray,
                AutoSize = true
            };

            Label lblKhuVuc = new Label
            {
                Text = $"Khu vực: {model.kv.TENTINH}",
                Font = new Font("Segoe UI", 9),
                Location = new Point(10, 75),
                ForeColor = Color.DimGray,
                AutoSize = true
            };

            Button btnChon = new Button
            {
                Text = "Chọn",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(panelWidth - 20, 35),
                Location = new Point(10, panelHeight - 45),
                BackColor = Color.FromArgb(0, 123, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnChon.FlatAppearance.BorderSize = 0;

            btnChon.Click += (s, e) =>
            {
                DuAnModel = model;
                HienThiDuAnChoosed(model);
                ShowListDuAnUnChoose();
            };

            panelDA.Controls.Add(lblTenDA);
            panelDA.Controls.Add(lblLoaiDA);
            panelDA.Controls.Add(lblLoaiHinh);
            panelDA.Controls.Add(lblKhuVuc);
            panelDA.Controls.Add(btnChon);

            Panel_DuAnUnChoose.Controls.Add(panelDA);
        }


        private void ShowListNhanVien()
        {
            if (String.IsNullOrEmpty(DuAnModel.da.MADA))
            {
                modelList = BLL_PJM_PROJ.GetThongTinNhanVien("");
            }
            else modelList = BLL_PJM_PROJ.GetThongTinNhanVien(DuAnModel.da.MADA);
            Panel_DuAnNhanVien.Controls.Clear();
            int index = 0;
            foreach (var model in modelList)
            {
                MotNhanVien_ThemDuAn(model, index);
                index++;
            }
        }
        private void ShowListDuAnUnChoose()
        {
            if (String.IsNullOrEmpty(DuAnModel.da.MADA))
            {
                duAnModelList = BLL_PJM_PROJ.GetDanhSachDuAnUnChoose("");
            }
            duAnModelList = BLL_PJM_PROJ.GetDanhSachDuAnUnChoose(DuAnModel.da.MADA);
            int index = 0;
            Panel_DuAnUnChoose.Controls.Clear();
            foreach (var model in duAnModelList)
            {
                MotDuAn_HienThi(model, index);
                index++;
            }
        }
    }
}
