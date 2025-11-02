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
using System.Windows.Forms.DataVisualization.Charting;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Drawing.Imaging;
namespace _15NgayCuoiCung.RVMFORM
{
    public partial class UC_RVM_Serv : UserControl
    {
        List<Dictionary<DateTime, Tuple<decimal, decimal>>> listDay;
        Dictionary<string, int> listSD;
        Dictionary<string, Tuple<decimal, decimal>> listCNDN;
        ACTIVITILOG log = new ACTIVITILOG();
        public UC_RVM_Serv(ACTIVITILOG log)
        {
            InitializeComponent();
            this.log = log;
        }

        private void UC_RVM_Serv_Load(object sender, EventArgs e)
        {
            try
            {
                listDay = BLL_RVM_SERV.LoadDichVuDataNgay(DateStart.Value, DateEnd.Value);
                LoadChart(listDay);
                listSD = BLL_RVM_SERV.LoadDichVuSuDungTheoTen(DateStart.Value, DateEnd.Value);
                LoadChartSDDV(listSD);
                listCNDN = BLL_RVM_SERV.GetDoanhThuTheoLoaiKhachHang(DateStart.Value, DateEnd.Value);
                LoadBarChart_CaNhanVsDoanhNghiep(listCNDN);
            }
            catch { }
        }

        private void DateStart_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                listDay = BLL_RVM_SERV.LoadDichVuDataNgay(DateStart.Value, DateEnd.Value);
                LoadChart(listDay);
                listSD = BLL_RVM_SERV.LoadDichVuSuDungTheoTen(DateStart.Value, DateEnd.Value);
                LoadChartSDDV(listSD);
                listCNDN = BLL_RVM_SERV.GetDoanhThuTheoLoaiKhachHang(DateStart.Value, DateEnd.Value);
                LoadBarChart_CaNhanVsDoanhNghiep(listCNDN);
            }
            catch { }
        }

        private void DateEnd_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                listDay = BLL_RVM_SERV.LoadDichVuDataNgay(DateStart.Value, DateEnd.Value);
                LoadChart(listDay);
                listSD = BLL_RVM_SERV.LoadDichVuSuDungTheoTen(DateStart.Value, DateEnd.Value);
                LoadChartSDDV(listSD);
                listCNDN = BLL_RVM_SERV.GetDoanhThuTheoLoaiKhachHang(DateStart.Value, DateEnd.Value);
                LoadBarChart_CaNhanVsDoanhNghiep(listCNDN);
            }
            catch { }
        }

        private void LoadChart(List<Dictionary<DateTime, Tuple<decimal, decimal>>> dataList)
        {
            chartDay.Series.Clear();
            chartDay.ChartAreas.Clear();
            chartDay.Legends.Clear();
            chartDay.Titles.Clear();
            chartDay.BackColor = System.Drawing.Color.White;

            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "Thời gian";
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;

            decimal maxY = 0;
            foreach (var dict in dataList)
                foreach (var item in dict)
                    maxY = Math.Max(maxY, Math.Max(item.Value.Item1, item.Value.Item2));

            string donVi = "VNĐ";
            double chiaCho = 1;
            if (maxY >= 1_000_000_000)
            {
                donVi = "Tỷ VNĐ";
                chiaCho = 1_000_000_000;
            }
            else if (maxY >= 1_000_000)
            {
                donVi = "Triệu VNĐ";
                chiaCho = 1_000_000;
            }
            else if (maxY >= 1_000)
            {
                donVi = "Nghìn VNĐ";
                chiaCho = 1_000;
            }

            chartArea.AxisY.Title = $"Doanh thu ({donVi})";
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 9F, FontStyle.Regular);
            double maxValueConverted = Math.Ceiling((double)(maxY / (decimal)chiaCho));
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = maxValueConverted;
            chartArea.AxisY.Interval = maxValueConverted / 5;

            chartDay.ChartAreas.Add(chartArea);

            Title title = new Title("Biểu đồ Doanh thu Dịch vụ", Docking.Top, new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), System.Drawing.Color.DarkBlue);
            chartDay.Titles.Add(title);

            Series seriesDuTinh = new Series("Giá cả dự tính")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.OrangeRed,
                BorderWidth = 3,
                IsValueShownAsLabel = true,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                LabelForeColor = System.Drawing.Color.Black,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };

            Series seriesTong = new Series("Giá cả tổng")
            {
                ChartType = SeriesChartType.Line,
                Color = System.Drawing.Color.MediumBlue,
                BorderWidth = 3,
                IsValueShownAsLabel = true,
                MarkerStyle = MarkerStyle.Diamond,
                MarkerSize = 8,
                LabelForeColor = System.Drawing.Color.Black,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };
            seriesTong.ToolTip = "#VALX: #VAL " + donVi;
            seriesDuTinh.ToolTip = "#VALX: #VAL " + donVi;
            foreach (var dict in dataList)
            {
                foreach (var item in dict)
                {
                    string thoiGian = item.Key.ToString("dd/MM");
                    double duTinh = (double)(item.Value.Item1 / (decimal)chiaCho);
                    double tong = (double)(item.Value.Item2 / (decimal)chiaCho);

                    seriesDuTinh.Points.AddXY(thoiGian, duTinh);
                    seriesTong.Points.AddXY(thoiGian, tong);
                }
            }

            chartDay.Series.Add(seriesDuTinh);
            chartDay.Series.Add(seriesTong);

            Legend legend = new Legend
            {
                Docking = Docking.Top,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            };
            chartDay.Legends.Add(legend);

            chartDay.ChartAreas[0].AxisX.Interval = 1;
        }
        private void LoadChartSDDV(Dictionary<string, int> data)
        {
            ChartSDDV.Series.Clear();
            ChartSDDV.ChartAreas.Clear();
            ChartSDDV.Legends.Clear();
            ChartSDDV.Titles.Clear();
            ChartSDDV.BackColor = System.Drawing.Color.White;

            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.Area3DStyle.Enable3D = true;
            chartArea.Area3DStyle.Inclination = 25;
            chartArea.Area3DStyle.Rotation = 15;
            chartArea.AxisX.Title = "Dịch vụ";
            chartArea.AxisY.Title = "Số lượng khách sử dụng";
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            ChartSDDV.ChartAreas.Add(chartArea);

            Series series = new Series("Dịch vụ");
            series.ChartType = SeriesChartType.Column;
            series["DrawingStyle"] = "Cylinder"; // Cột tròn 3D
            series.IsValueShownAsLabel = true;
            series.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
            series.Color = System.Drawing.Color.MediumSlateBlue;
            series.ToolTip = "#VALX: #VAL ";
            int maxValue = 0;

            foreach (var item in data)
            {
                series.Points.AddXY(item.Key, item.Value);
                maxValue = Math.Max(maxValue, item.Value);
            }

            ChartSDDV.Series.Add(series);

            Title title = new Title("Thống kê Sử dụng Dịch vụ", Docking.Top, new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), System.Drawing.Color.DarkSlateBlue);
            ChartSDDV.Titles.Add(title);

            Legend legend = new Legend
            {
                Docking = Docking.Top,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            };
            ChartSDDV.Legends.Add(legend);

            ChartSDDV.ChartAreas[0].AxisY.Maximum = maxValue + 1;
        }


        private void LoadBarChart_CaNhanVsDoanhNghiep(Dictionary<string, Tuple<decimal, decimal>> dataDict)
        {
            ChartCHDN.Series.Clear();
            ChartCHDN.ChartAreas.Clear();
            ChartCHDN.Legends.Clear();
            ChartCHDN.Titles.Clear();
            ChartCHDN.BackColor = Color.White;

            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.AxisX.MajorGrid.LineColor = Color.LightGray;
            chartArea.AxisY.MajorGrid.Enabled = false;

 
            decimal maxVal = dataDict.Values.Max(v => Math.Max(v.Item1, v.Item2));
            string donVi = "VNĐ";
            double chiaCho = 1;
            if (maxVal >= 1_000_000_000)
            {
                donVi = "Tỷ VNĐ";
                chiaCho = 1_000_000_000;
            }
            else if (maxVal >= 1_000_000)
            {
                donVi = "Triệu VNĐ";
                chiaCho = 1_000_000;
            }
            else if (maxVal >= 1_000)
            {
                donVi = "Nghìn VNĐ";
                chiaCho = 1_000;
            }

            chartArea.AxisY.Title = $"Doanh thu ({donVi})";
            chartArea.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            chartArea.AxisX.Minimum = 0;
            ChartCHDN.ChartAreas.Add(chartArea);


            ChartCHDN.Titles.Add(new Title("So sánh doanh thu Cá nhân và Doanh nghiệp", Docking.Top,
                new System.Drawing.Font("Segoe UI", 14, FontStyle.Bold), Color.DarkBlue));


            Series seriesCaNhan = new Series("Cá nhân")
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.Orange,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold),
                IsValueShownAsLabel = true
            };

  
            Series seriesDoanhNghiep = new Series("Doanh nghiệp")
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.SteelBlue,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold),
                IsValueShownAsLabel = true
            };

            foreach (var item in dataDict)
            {
                string tenDichVu = item.Key;
                double giaCaNhan = (double)(item.Value.Item1 / (decimal)chiaCho);
                double giaDoanhNghiep = (double)(item.Value.Item2 / (decimal)chiaCho);

                seriesCaNhan.Points.AddXY(tenDichVu, giaCaNhan);
                seriesDoanhNghiep.Points.AddXY(tenDichVu, giaDoanhNghiep);
            }

            ChartCHDN.Series.Add(seriesCaNhan);
            ChartCHDN.Series.Add(seriesDoanhNghiep);

            ChartCHDN.Legends.Add(new Legend()
            {
                Docking = Docking.Bottom,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            });

            chartDay.ChartAreas[0].AxisY.Interval = 1;
            seriesCaNhan.ToolTip = "#VALX: #VAL " + donVi;
            seriesDoanhNghiep.ToolTip = "#VALX: #VAL " + donVi;
        }

        private void ExpPDF_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                Random rand = new Random();
                int randomNumber = rand.Next(100000, 1000000);
                string dateTimeString = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                saveFileDialog.FileName = $"BaoCaoDoanhThuDichVu_{dateTimeString}_{randomNumber}.pdf";
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string pdfFilePath = saveFileDialog.FileName;

                    try
                    {
                        Document document = new Document();
                        PdfWriter.GetInstance(document, new FileStream(pdfFilePath, FileMode.Create));

                        document.Open();

                        ExportChartToPDF(document, chartDay, "Biểu đồ Doanh thu Dịch vụ", listDay);
                        ExportChartToPDF(document, ChartSDDV, "Thống kê sử dụng dịch vụ", listSD);
                        ExportChartToPDF(document, ChartCHDN, "So sánh doanh thu Cá nhân và Doanh nghiệp", listCNDN);

                        document.Close();

                        MessageBox.Show("Xuất PDF Thành công!");
                        log.ActionCode = "Exp";
                        log.Description = "Đã xuất báo cáo tổng hợp dịch vụ từ ngày " + DateStart.Value.ToString("dd/MM/yyyy") + " tới ngày " + DateEnd.Value.ToString("dd/MM/yyyy");
                        BLL_LOG.InsertLog(log);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất PDF: " + ex.Message);
                    }
                }
            }
        }

        private void ExportChartToPDF(Document document, Chart chart, string title, object data)
        {

            document.NewPage();
            using (MemoryStream ms = new MemoryStream())
            {
                chart.SaveImage(ms, ChartImageFormat.Png);

                ms.Seek(0, SeekOrigin.Begin);
                iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(ms);

                chartImage.ScaleToFit(500f, 300f);
                chartImage.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
                document.Add(chartImage);

            }

            AddDataTableToPDF(document, data);
        }

        private void AddDataTableToPDF(Document document, object data)
        {
            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;

            BaseFont baseFont = BaseFont.CreateFont("c:\\windows\\fonts\\times.ttf", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font cellFont = new iTextSharp.text.Font(baseFont, 12);

            table.AddCell(new PdfPCell(new Phrase("Thời gian", cellFont)) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Doanh thu", cellFont)) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY });

            if (data is List<Dictionary<DateTime, Tuple<decimal, decimal>>> listDayData)
            {
                foreach (var dict in listDayData)
                {
                    foreach (var item in dict)
                    {
                        table.AddCell(new PdfPCell(new Phrase(item.Key.ToString("dd/MM"), cellFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
                        table.AddCell(new PdfPCell(new Phrase(item.Value.Item1.ToString("N0"), cellFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                    }
                }
            }
            else if (data is Dictionary<string, int> listSDData)
            {
                foreach (var item in listSDData)
                {
                    table.AddCell(new PdfPCell(new Phrase(item.Key, cellFont)) { HorizontalAlignment = Element.ALIGN_LEFT });
                    table.AddCell(new PdfPCell(new Phrase(item.Value.ToString(), cellFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                }
            }
            else if (data is Dictionary<string, Tuple<decimal, decimal>> listCNDNData)
            {
                foreach (var item in listCNDNData)
                {
                    table.AddCell(new PdfPCell(new Phrase(item.Key, cellFont)) { HorizontalAlignment = Element.ALIGN_LEFT });
                    table.AddCell(new PdfPCell(new Phrase(item.Value.Item1.ToString("N0"), cellFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                }
            }

            document.Add(table);
        }





    }
}
