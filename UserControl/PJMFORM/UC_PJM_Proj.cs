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
namespace _15NgayCuoiCung.PJMFORM
{
    public partial class UC_PJM_Proj : UserControl
    {
        List<DuAnModel> duAnModels = new List<DuAnModel>();
        private PJMForm _pjmForm;
        ACTIVITILOG ACTIVITILOG = new ACTIVITILOG();
        public UC_PJM_Proj(PJMForm form, ACTIVITILOG aCTIVITILOG)
        {
            InitializeComponent();
            _pjmForm = form;
            ACTIVITILOG = aCTIVITILOG;
        }
        private void HienThiMotDuAn(DuAnModel model, int index)
        {
            RoundedPanel rpDuAn = new RoundedPanel
            {
                Size = new Size(220, 80),
                BackColor = Color.White,
                BorderRadius = 5,
                BorderColor = Color.LightGray,
                BorderThickness = 3,
                Margin = new Padding(0, 5, 0, 5)
            };
            Color color = Color.Transparent;
            if (model.hd.NGAYKT_DUTINH < DateTime.Now)
            {
                color = Color.Green;
            }
            else if (model.hd.NGAYKT_DUTINH < DateTime.Now.AddMonths(6))
            {
                color = Color.Yellow;
            }
            else if (model.hd.NGAYKT_DUTINH > DateTime.Now.AddMonths(1))
            {
                color = Color.Orange;
            }
            else if (model.hd.NGAYKT_DUTINH > DateTime.Now.AddDays(7))
            {
                color = Color.Red;
            }
            Panel leftBar = new Panel
            {
                Size = new Size(5, rpDuAn.Height),
                Location = new Point(0, 0),
                BackColor = color
            };
            rpDuAn.Controls.Add(leftBar);

            Label lblTenDuAn = new Label
            {
                Text = model.hd.TENHD,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = false,
                Size = new Size(200, 20),
                Location = new Point(10, 10)
            };
            rpDuAn.Controls.Add(lblTenDuAn);

            Label lblNgay = new Label
            {
                Text = $"{model.hd.NGAYBD:dd/MM/yyyy} - {model.hd.NGAYKT_DUTINH:dd/MM/yyyy}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Black,
                AutoSize = false,
                Size = new Size(200, 20),
                Location = new Point(10, 30)
            };
            rpDuAn.Controls.Add(lblNgay);

            Label lblTienCoc = new Label
            {
                Text = $"Tiền cọc: {model.da.TIENCOC.ToString("N0")} đ",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = false,
                Size = new Size(200, 20),
                Location = new Point(10, 50)
            };
            rpDuAn.Controls.Add(lblTienCoc);

            RoundedPanel arrowWrapper = new RoundedPanel
            {
                Size = new Size(30, 40),
                Location = new Point(180, 20),
                BackColor = Color.White,
                BorderRadius = 5,
                BorderColor = Color.Orange,
                BorderThickness = 2
            };
            int loai = Convert.ToInt32(model.hd.LOAI);
            string imagePath = "D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\arl1.png";
            if (loai == 2)
            {
                imagePath = "D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\arl2.png";
            }
            else if (loai == 3)
            {
                imagePath = "D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\arl3.png";
            }
            else if (loai == 4)
            {
                imagePath = "D:\\WindowForm\\15NgayCuoiCung\\bin\\Debug\\picture\\arl4.png";
            }
            PictureBox picArrow = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                BackgroundImage = Image.FromFile(imagePath),
                BackgroundImageLayout = ImageLayout.Stretch,
                
            };
            picArrow.Click += (s, e) =>
            {
                UC_PJM_Proj_More ucPJM_Proj_More = new UC_PJM_Proj_More(model, _pjmForm, ACTIVITILOG);
                ucPJM_Proj_More.Dock = DockStyle.Fill;
                _pjmForm.mainPanel.Controls.Clear();
                _pjmForm.mainPanel.Controls.Add(ucPJM_Proj_More);

            };
            arrowWrapper.Controls.Add(picArrow);
            rpDuAn.Controls.Add(arrowWrapper);
            arrowWrapper.BringToFront();

            if (loai == 1)
            {
                PanelLoai1.Controls.Add(rpDuAn);
            }
            else if (loai == 2)
            {
                PanelLoai2.Controls.Add(rpDuAn);
            }
            else if (loai == 3)
            {
                PanelLoai3.Controls.Add(rpDuAn);
            }
            else if (loai == 4)
            {
                PanelLoai4.Controls.Add(rpDuAn);
            }
        }
        private void HienThiDanhSachDuAn()
        {
            PanelLoai1.Controls.Clear();
            PanelLoai2.Controls.Clear();
            PanelLoai3.Controls.Clear();
            PanelLoai4.Controls.Clear();
            var danhSachSapXep = duAnModels
                                .OrderBy(duAn => duAn.hd.NGAYKT_DUTINH)
                                .ToList();
            int index = 0;
            foreach (var model in danhSachSapXep)
            {
                HienThiMotDuAn(model, index);
                index++;
            }
        }
        private void UC_PJM_Proj_Load(object sender, EventArgs e)
        {
            duAnModels = BLL_PJM_PROJ.GetThongTinDuAnVaHopDong();
            HienThiDanhSachDuAn();
        }
    }
}
