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
namespace _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room
{
    public partial class UC_HRM_Room_AddNV : UserControl
    {
        List<NHANVIEN> listNV = new List<NHANVIEN>();
        PHONGBAN pb = new PHONGBAN();
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_HRM_Room_AddNV(PHONGBAN pb, ACTIVITILOG log)
        {
            InitializeComponent();
            this.pb = pb;
            this.log = log;
        }
        private void UC_HRM_Room_AddNV_Load(object sender, EventArgs e)
        {
            listNV = BLL_HRM_ROOM.GetDSNhanVienKhongThuocPB(pb.MAPB);
            ShowDSNhanVien();
        }
        private void MotNhanVien(string tenNV, int namSinh, string gioiTinh, string viTri, DateTime hopDong, int index)
        {
            int panelWidth = 200;
            int panelHeight = 150;
            int spacing = 40;
            int panelsPerRow = 3;

            int posX = (index % panelsPerRow) * (panelWidth + spacing);
            int posY = (index / panelsPerRow) * (panelHeight + spacing);

            Panel panelNV = new Panel
            {
                Size = new Size(panelWidth, panelHeight),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Location = new Point(posX, posY)
            };

            Label lblTen = new Label
            {
                Size = new Size(panelWidth, 40),
                Text = tenNV,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 120, 215),
                Dock = DockStyle.Top
            };

            Label lblNamSinh = new Label
            {
                Size = new Size(panelWidth, 25),
                Text = $"Năm sinh: {namSinh}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Top
            };

            Label lblGioiTinh = new Label
            {
                Size = new Size(panelWidth, 25),
                Text = $"Giới tính: {gioiTinh}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Top
            };

            Label lblViTri = new Label
            {
                Size = new Size(panelWidth, 25),
                Text = $"Vị trí: {viTri}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Top
            };

            Label lblHopDong = new Label
            {
                Size = new Size(panelWidth, 25),
                Text = $"HĐLĐ: {hopDong:dd/MM/yyyy}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Top
            };
            Button btnThem = new Button
            {
                Size = new Size(50, 25),
                Text = "Thêm",
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnThem.Location = new Point(panelNV.Width - btnThem.Width - 10, panelNV.Height - btnThem.Height - 10);

            btnThem.Click += (s, e) =>
            {
                var result = MessageBox.Show($"Bạn có chắc muốn thêm nhân viên {listNV[index].TENNV} vào phòng ban?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool isAdded = BLL_HRM_ROOM.ComfirmAddNV(listNV[index].MANV, pb.MAPB);
                    if (isAdded)
                    {
                        MessageBox.Show("Đã thêm nhân viên vào phòng ban.", "Thông báo");
                        listNV = BLL_HRM_ROOM.GetDSNhanVienKhongThuocPB(pb.MAPB);
                        ShowDSNhanVien();
                        log.ActionCode = "Add";
                        log.Description = "Đã thêm nhân viên có mã " + listNV[index].MANV + " vào phòng ban có mã " + pb.MAPB;
                        BLL_LOG.InsertLog(log);
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm! Nhân viên là trưởng phòng phòng khác!", "Lỗi");
                    }
                }
            };
            panelNV.Controls.Add(btnThem);
            panelNV.Controls.Add(lblHopDong);
            panelNV.Controls.Add(lblViTri);
            panelNV.Controls.Add(lblGioiTinh);
            panelNV.Controls.Add(lblNamSinh);
            panelNV.Controls.Add(lblTen);

            mainPanel.Controls.Add(panelNV);
        }
        private void ShowDSNhanVien()
        {
            mainPanel.Controls.Clear();
            int index = 0;
            foreach (var nv in listNV)
            {
                string tencv = BLL_HRM_ROOM.GetTenCongViec(nv.MACV);
                MotNhanVien(nv.HOLOT + " " + nv.TENNV, nv.NAMSINH, (nv.GIOITINH) == true ? "Nam" : "Nữ", tencv, nv.HDLD, index);
                index++;
            }
        }

        
    }
}
