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
    public partial class HRM_Room : UserControl
    {
        PHONGBAN pb = new PHONGBAN();
        int choosedIndex = -1;
        private List<PHONGBAN> dsPhongBan = BLL_HRM_ROOM.GetDSPhongBan();
        private List<NHANVIEN> listNV = new List<NHANVIEN>();
        bool flagChange = false;
        bool flagAdd = false;
        ACTIVITILOG log = new ACTIVITILOG();    
        public HRM_Room(ACTIVITILOG log)
        {
            InitializeComponent();
            ShowDSPhongBan();
            this.log = log;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
        private void HRM_Room_Load(object sender, EventArgs e)
        {
            setFalseAll();
        }
        private void setFalseAll()
        {
            Panel_ChiTietPhongBan.Visible = false;
            CTPB_txtName.Visible = false;
            CTPB_TRGPHG.Enabled = false;
            CTPB_SuaPB_OK.Visible = false;
            PanelAddPB.Visible = false;
        }
        private void khoiTaoPhongBan(int index)
        {
            Panel_ChiTietPhongBan.Visible = true;
            choosedIndex = index;
            listNV = BLL_HRM_ROOM.GetThongTinNhanVienThuocPhongBan(dsPhongBan[choosedIndex].MAPB);
            DataTable dt = new DataTable();
            dt.Columns.Add("MANV", typeof(string)); 
            dt.Columns.Add("HOTEN", typeof(string));

            DataRow firstRow = dt.NewRow();
            firstRow["MANV"] = "XXXXXX";
            firstRow["HOTEN"] = "Chọn trưởng phòng";
            dt.Rows.InsertAt(firstRow, 0);
            foreach (var nv in listNV)
            {
                DataRow row = dt.NewRow();
                row["MANV"] = nv.MANV;
                row["HOTEN"] = nv.HOLOT + " " + nv.TENNV;
                dt.Rows.Add(row);
            }
            CTPB_TRGPHG.DataSource = dt;
            CTPB_TRGPHG.ValueMember = "MANV";
            CTPB_TRGPHG.DisplayMember = "HOTEN";

            this.BeginInvoke((Action)(() =>
            {
                if (dsPhongBan[index].MATRG_PHG != null && dt.AsEnumerable().Any(row => row["MANV"].ToString() == dsPhongBan[index].MATRG_PHG))
                {
                    CTPB_TRGPHG.SelectedValue = dsPhongBan[index].MATRG_PHG;
                }
                else
                {
                    CTPB_TRGPHG.SelectedValue = "XXXXXX";
                }
            }));

            CTPB_Name.Text = dsPhongBan[choosedIndex].TENPB;

            _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room.UC_HRM_Room ucRoom = new _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room.UC_HRM_Room(dsPhongBan[choosedIndex], log);
            ucRoom.Dock = DockStyle.Fill;
            CTPB_MainPanel.Controls.Clear();
            CTPB_MainPanel.Controls.Add(ucRoom);
        }
        private void MotPhongBan(string tenPB, string tenTruongPhong, int index, string maPB, string diaDiem)
        {
            int panelWidth = 190;
            int panelHeight = 160;
            int spacing = 25;
            int panelsPerRow = 4;

            int posX = (index % panelsPerRow) * (panelWidth + spacing);
            int posY = (index / panelsPerRow) * (panelHeight + spacing);

            Panel panelPB = new Panel
            {
                Size = new Size(panelWidth, panelHeight),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(posX, posY),
                Margin = new Padding(10)
            };

            Label lblTenPB = new Label
            {
                Size = new Size(panelWidth, 40),
                Text = tenPB,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(29, 152, 89),
                Dock = DockStyle.Top
            };

            Label lblTruongPhong = new Label
            {
                Size = new Size(panelWidth, 30),
                Text = $"Trưởng phòng: \n {tenTruongPhong}",
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI ", 10),
                Dock = DockStyle.Top
            };

            Label lblDiaDiem = new Label
            {
                Size = new Size(panelWidth, 30),
                Text = $"Địa điểm: {diaDiem}",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI ", 10),
                Dock = DockStyle.Top
            };
            Button btnChiTiet = new Button
            {
                Size = new Size(90, 30),
                Text = "Xem chi tiết",
                BackColor = Color.Black,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnChiTiet.Location = new Point(panelPB.Width - btnChiTiet.Width - 10, panelPB.Height - btnChiTiet.Height - 10);


            panelPB.Controls.Add(btnChiTiet);
            panelPB.Controls.Add(lblDiaDiem);
            panelPB.Controls.Add(lblTruongPhong);
            panelPB.Controls.Add(lblTenPB);
            btnChiTiet.Click += (s, e) =>
            {
                khoiTaoPhongBan(index);

            };
            flowLayoutPanelPhongBan.Controls.Add(panelPB);
        }
        private void ShowDSPhongBan()
        {
            foreach (PHONGBAN pb in dsPhongBan)
            {
                int index = dsPhongBan.IndexOf(pb);
                string tenPB = pb.TENPB;
                string tenTruongPhong = BLL_HRM_ROOM.GetTenTruongPhong(pb.MATRG_PHG);
                string maPB = pb.MAPB;
                string diaDiem = BLL_HRM_ROOM.GetDiaDiemPhongBan(pb.DIADIEM);
                MotPhongBan(tenPB, tenTruongPhong, index, maPB, diaDiem);
            }
        }


        private void BtnGoBack_Click(object sender, EventArgs e)
        {
            Panel_ChiTietPhongBan.Visible = false;
            CTPB_MainPanel.Controls.Clear();
            flowLayoutPanelPhongBan.Controls.Clear();

            dsPhongBan.Clear();
            dsPhongBan = BLL_HRM_ROOM.GetDSPhongBan();
            ShowDSPhongBan();
        }

        private void CTPB_ChuyenDoi_Click(object sender, EventArgs e)
        {
            if (!flagChange)
            {
                flagChange = true;
                CTPB_MainPanel.Controls.Clear();
                _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room.UC_HRM_Room_Infor uc = new _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room.UC_HRM_Room_Infor(dsPhongBan[choosedIndex], log);
                CTPB_NameControl.Text = "Thông tin khác";
                uc.Location = new Point(0, 0);
                CTPB_MainPanel.Controls.Add(uc);
            }
            else
            {
                khoiTaoPhongBan(choosedIndex);
                CTPB_NameControl.Text = "Danh sách nhân sự";
                flagChange = false;
            }
        }

        private void CTPB_SuaPB_Click(object sender, EventArgs e)
        {
            CTPB_txtName.Visible = true;
            CTPB_txtName.TextValue = dsPhongBan[choosedIndex].TENPB;
            CTPB_TRGPHG.Enabled = true;
            CTPB_SuaPB_OK.Visible = true;
        }

        private void CTPB_SuaPB_OK_Click(object sender, EventArgs e)
        {
            if (CTPB_txtName.TextValue == "")
            {
                MessageBox.Show("Tên phòng không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(CTPB_txtName.TextValue.Length > 30)
            {
                MessageBox.Show("Tên phòng không được quá 30 ký tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string input = CTPB_txtName.TextValue;
            if (!input.All(c => (Char.IsLetter(c) || Char.IsWhiteSpace(c)) ||
    (c >= 'à' && c <= 'ỹ') || c == 'đ' || c == 'Đ'))
            {
                MessageBox.Show("Tên phòng chỉ được chứa chữ cái tiếng Việt có dấu và khoảng trắng, không có ký tự đặc biệt hoặc số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CTPB_TRGPHG.SelectedValue.ToString() == "XXXXXX")
            {
                MessageBox.Show("Vui lòng chọn trưởng phòng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (CTPB_txtName.TextValue == dsPhongBan[choosedIndex].TENPB && CTPB_TRGPHG.SelectedValue.ToString() == dsPhongBan[choosedIndex].MATRG_PHG)
            {
                MessageBox.Show("Không có thay đổi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn thay đổi trưởng phòng và tên phòng không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                pb.MAPB = dsPhongBan[choosedIndex].MAPB;
                pb.TENPB = CTPB_txtName.TextValue;
                pb.MATRG_PHG = CTPB_TRGPHG.SelectedValue.ToString();
                BLL_HRM_ROOM.ComfirmUpdatePB_1(pb, CTPB_TRGPHG.SelectedValue.ToString());
                CTPB_Name.Text = CTPB_txtName.TextValue;
                CTPB_txtName.Visible = false;
                CTPB_TRGPHG.Enabled = false;
                CTPB_TRGPHG.SelectedValue = pb.MATRG_PHG;
                CTPB_txtName.TextValue = "";
                CTPB_SuaPB_OK.Visible = false;
                MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                log.ActionCode = "Set";
                log.Description = "Đã cập nhật phòng ban có mã " + pb.MAPB;
                BLL_LOG.InsertLog(log);
            }
            else
            {
                MessageBox.Show("Cập nhật không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CTPB_ThemNV_Click(object sender, EventArgs e)
        {
            CTPB_MainPanel.Controls.Clear();
            _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room.UC_HRM_Room_AddNV uc = new _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room.UC_HRM_Room_AddNV(dsPhongBan[choosedIndex], log);
            CTPB_NameControl.Text = "Thêm nhân viên";
            //uc.Dock = DockStyle.Fill;
            CTPB_MainPanel.AutoScroll = false;
            uc.Location = new Point(-40, -40);
            uc.Anchor = AnchorStyles.Top | AnchorStyles.Left ;
            CTPB_MainPanel.Controls.Add(uc);
        }

        private void CTPB_XoaPB_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn xóa phòng ban này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                BLL_HRM_ROOM.ComfirmXoaPhongBan(dsPhongBan[choosedIndex].MAPB);
                dsPhongBan.Clear();
                flowLayoutPanelPhongBan.Controls.Clear();
                Panel_ChiTietPhongBan.Visible = false;
                dsPhongBan = BLL_HRM_ROOM.GetDSPhongBan();
                ShowDSPhongBan();
                MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                log.ActionCode = "Del";
                log.Description = "Đã xóa phòng ban có mã " + pb.MAPB;
                BLL_LOG.InsertLog(log);
            }
            else
            {
                MessageBox.Show("Xóa không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CTPB_ThemPB_Click(object sender, EventArgs e)
        {
            ThemPB_DiaDiem.DataSource = BLL_HRM_ROOM.GetDSDiaDiem();
            ThemPB_DiaDiem.DisplayMember = "TENTINH";
            ThemPB_DiaDiem.ValueMember = "MAKV";
            if (!flagAdd)
            {
                flagAdd = true;
                PanelAddPB.Visible = true;
            }
            else
            {
                flagAdd = false;
                PanelAddPB.Visible = false;
            }
        }

        private void ThemPB_OK_Click(object sender, EventArgs e)
        {
            if(ThemPB_MaPB.TextValue == "")
            {
                MessageBox.Show("Mã phòng không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ThemPB_MaPB.TextValue.Length != 5)
            {
                MessageBox.Show("Mã phòng phải đúng 5 ký tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(ThemPB_MaPB.TextValue, @"^[a-zA-Z0-9]+$"))
            {
                MessageBox.Show("Mã phòng chỉ được chứa chữ cái không dấu và số, không ký tự đặc biệt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ThemPB_TenPB.TextValue == "")
            {
                MessageBox.Show("Tên phòng không được để trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ThemPB_TenPB.TextValue.Length > 30)
            {
                MessageBox.Show("Tên phòng không được quá 30 ký tự", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string input = ThemPB_TenPB.TextValue;
            if (!input.All(c => (Char.IsLetter(c) || Char.IsWhiteSpace(c)) ||
    (c >= 'à' && c <= 'ỹ') || c == 'đ' || c == 'Đ'))
            {
                MessageBox.Show("Tên phòng chỉ được chứa chữ cái tiếng Việt có dấu và khoảng trắng, không có ký tự đặc biệt hoặc số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            pb.MAPB = ThemPB_MaPB.TextValue;
            pb.TENPB = ThemPB_TenPB.TextValue;
            pb.DIADIEM = byte.Parse(ThemPB_DiaDiem.SelectedValue.ToString());
            pb.MATRG_PHG = null;
            if(!BLL_HRM_ROOM.ComfirmAddPhongBan(pb))
            {
                MessageBox.Show("Mã phòng đã tồn tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ThemPB_MaPB.TextValue = "";
            ThemPB_TenPB.TextValue = "";
            dsPhongBan = BLL_HRM_ROOM.GetDSPhongBan();
            flowLayoutPanelPhongBan.Controls.Clear();
            ShowDSPhongBan();
            PanelAddPB.Visible = false;
            MessageBox.Show("Thêm phòng ban thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            log.ActionCode = "Add";
            log.Description = "Đã thêm phòng ban có mã " + pb.MAPB;
            BLL_LOG.InsertLog(log);
        }
    }
}
