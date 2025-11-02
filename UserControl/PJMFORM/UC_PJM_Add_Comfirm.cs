using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Windows.Forms;
using ClosedXML.Excel;
using BLL;
using DTO;
using System.Data.SqlClient;
using _15NgayCuoiCung.SubForms;
namespace _15NgayCuoiCung.PJMFORM
{
    public partial class UC_PJM_Add_Comfirm : UserControl
    {
        DuAnModel duAnModel;
        FlagHJM_Add flagHJM_Add;
        UC_PJM_Add uC_PJM_Add;
        SubForms.PJMForm pJMFORM;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_PJM_Add_Comfirm(DuAnModel duAnModel, FlagHJM_Add flagHJM_Add, UC_PJM_Add uC_PJM_Add, SubForms.PJMForm pJMFORM, ACTIVITILOG log)
        {
            InitializeComponent();
            this.duAnModel = duAnModel;
            this.flagHJM_Add = flagHJM_Add;
            this.uC_PJM_Add = uC_PJM_Add;
            this.pJMFORM = pJMFORM;
            setDefault();
            this.log = log;
        }
        private void setDefault()
        {
            Dip_TenHD.Text = $"DỰ ÁN: {duAnModel.hd.TENHD.ToUpper()}";
            Dip_NgayBdKt.Text = $"{duAnModel.hd.NGAYBD.ToString("dd/MM/yyyy")} - {duAnModel.hd.NGAYKT_DUTINH.ToString("dd/MM/yyyy")}";
            Dip_RuiRo.Text = duAnModel.rr.TENRR;
            Dip_KhuVuc.Text = duAnModel.kv.TENTINH;
            Dip_LoaiHinh.Text = duAnModel.lh.TENLH;
            Dip_Loai.Text = $"LOẠI: {duAnModel.hd.LOAI}";
            Dip_TienCoc.Text = $"{duAnModel.da.TIENCOC.ToString("N0")} đ";
            Dip_TienNghiemThu.Text = $"{duAnModel.da.TIENNGHIEMTHU_DUTINH.ToString("N0")} đ";
            BtnThemNV.Visible = false;
            exportPDF.Visible = false;
            PanelXuat.Visible = false;
        }
        private void Dip_XacNhan_Click(object sender, EventArgs e)
        {
            if (!BLL_PJM_PROJ.ComfirmTaoMoiDuAn(duAnModel))
            {
                MessageBox.Show("Hợp đồng đã tồn tại");
                return;
            }
            BtnThemNV.Visible = true;
            exportPDF.Visible = true;
            PanelXuat.Visible = true;
            MessageBox.Show("Dự án đã được tạo mới!");
            log.ActionCode = "Add";
            log.Description = "Đã thêm mới dự án có mã" + duAnModel.da.MADA;
            BLL_LOG.InsertLog(log);
        }

        private void exportPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";

            string dateTimePart = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            Random rand = new Random();
            string randomPart = rand.Next(100000, 999999).ToString();

            sfd.FileName = $"DangKyDuAn_{duAnModel.hd.MAHD}_{dateTimePart}_{randomPart}.pdf";


            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                doc.Open();

                string segoePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "segoeui.ttf");
                BaseFont baseSegoe = BaseFont.CreateFont(segoePath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseSegoe, 16);
                iTextSharp.text.Font headerFont = new iTextSharp.text.Font(baseSegoe, 12);
                iTextSharp.text.Font contentFont = new iTextSharp.text.Font(baseSegoe, 12);

                Paragraph title = new Paragraph($"ĐĂNG KÝ DỰ ÁN - {duAnModel.hd.TENHD}", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                doc.Add(title);

                PdfPTable table = new PdfPTable(2);
                table.WidthPercentage = 100;
                table.SpacingBefore = 10f;
                table.SpacingAfter = 10f;
                table.SetWidths(new float[] { 2f, 3f });

                void AddRow(string label, string value)
                {
                    PdfPCell cell1 = new PdfPCell(new Phrase(label, headerFont));
                    PdfPCell cell2 = new PdfPCell(new Phrase(value, contentFont));
                    cell1.Padding = 5;
                    cell2.Padding = 5;
                    table.AddCell(cell1);
                    table.AddCell(cell2);
                }

                AddRow("Loại dự án", duAnModel.hd.LOAI.ToString());
                AddRow("Ngày bắt đầu", duAnModel.hd.NGAYBD.ToShortDateString());
                AddRow("Ngày kết thúc", duAnModel.hd.NGAYKT_DUTINH.ToShortDateString());
                AddRow("Loại hình", duAnModel.lh.TENLH);
                AddRow("Rủi ro", duAnModel.rr.TENRR);
                AddRow("Khu vực", duAnModel.kv.TENTINH);
                AddRow("Tiền cọc", $"{duAnModel.da.TIENCOC:N0} đ");
                AddRow("Tiền nghiệm thu", $"{duAnModel.da.TIENNGHIEMTHU_DUTINH:N0} đ");

                doc.Add(table);
                doc.Close();

                MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                log.ActionCode = "Exp";
                log.Description = "Đã xuất PDF của dự án có mã" + duAnModel.da.MADA;
                BLL_LOG.InsertLog(log);
            }
        }

        private void Comfirm_BtnClear_Click(object sender, EventArgs e)
        {
            pJMFORM.mainPanel.Controls.Clear();
            DuAnModel duAnModel = new DuAnModel();
            FlagHJM_Add flagHJM_Add = new FlagHJM_Add();
            UC_PJM_Add uC_PJM_Add = new UC_PJM_Add(pJMFORM, log);
            uC_PJM_Add.Dock = DockStyle.Fill;
            pJMFORM.mainPanel.Controls.Add(uC_PJM_Add);
        }

        private void Comfirm_BtnAddNV_Click(object sender, EventArgs e)
        {
            UC_PJM_EMP uC_PJM_EMP = new UC_PJM_EMP(pJMFORM, duAnModel, log);
            pJMFORM.mainPanel.Controls.Clear();
            uC_PJM_EMP.Dock = DockStyle.Fill;
            pJMFORM.mainPanel.Controls.Add(uC_PJM_EMP);
            pJMFORM.setUnChoose("AddNV");
        }
    }
}
