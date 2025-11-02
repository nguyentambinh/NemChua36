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
    public partial class UC_HRM_Room : UserControl
    {
        List<NHANVIEN> listNV = new List<NHANVIEN>();
        PHONGBAN pb = new PHONGBAN();
        ACTIVITILOG  log = new ACTIVITILOG();
        public UC_HRM_Room(PHONGBAN pb, ACTIVITILOG aCTIVITILOG)
        {
            InitializeComponent();
            this.pb = pb;
            log = aCTIVITILOG;
        }
        private void UC_HRM_Room_Load(object sender, EventArgs e)
        {
            listNV = BLL_HRM_ROOM.GetThongTinNhanVienThuocPhongBan(pb.MAPB);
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
            Button btnXoa = new Button
            {
                Size = new Size(50, 25),
                Text = "Xóa",
                BackColor = Color.DarkRed,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnXoa.Location = new Point(panelNV.Width - btnXoa.Width - 10, panelNV.Height - btnXoa.Height - 10);

            btnXoa.Click += (s, e) =>
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa nhân viên {tenNV} khỏi phòng ban?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    bool isDeleted = BLL_HRM_ROOM.ComfirmXoaNhanVien(listNV[index].MANV, pb.MAPB); 
                    if (isDeleted)
                    {
                        MessageBox.Show("Đã xóa nhân viên khỏi phòng ban.", "Thông báo");
                        listNV = BLL_HRM_ROOM.GetThongTinNhanVienThuocPhongBan(pb.MAPB);
                        ShowDSNhanVien();
                        log.ActionCode = "Del";
                        log.Description = "Đã xóa nhân viên có mã " + listNV[index].MANV + " ra khỏi phòng ban có mã " + pb.MAPB;
                        BLL_LOG.InsertLog(log);
                    }
                    else
                    {
                        MessageBox.Show("Nhân viên là trường phòng không thể xóa", "Lỗi");
                    }
                }
            };
            panelNV.Controls.Add(btnXoa);   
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
