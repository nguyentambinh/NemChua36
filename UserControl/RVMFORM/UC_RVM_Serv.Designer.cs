using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.RVMFORM
{
    partial class UC_RVM_Serv
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.DateEnd = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.DateStart = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.roundedPanel3 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.ChartCHDN = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.roundedPanel2 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.ChartSDDV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.roundedPanel1 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.chartDay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.ExpExcel_Panel = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.ExpPDF = new System.Windows.Forms.Label();
            this.roundedPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ChartCHDN)).BeginInit();
            this.roundedPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ChartSDDV)).BeginInit();
            this.roundedPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDay)).BeginInit();
            this.ExpExcel_Panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // DateEnd
            // 
            this.DateEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateEnd.Location = new System.Drawing.Point(909, 15);
            this.DateEnd.Name = "DateEnd";
            this.DateEnd.Size = new System.Drawing.Size(101, 20);
            this.DateEnd.TabIndex = 28;
            this.DateEnd.Value = new System.DateTime(2025, 5, 22, 0, 0, 0, 0);
            this.DateEnd.ValueChanged += new System.EventHandler(this.DateEnd_ValueChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(829, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 25);
            this.label2.TabIndex = 27;
            this.label2.Text = "Kết thúc";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DateStart
            // 
            this.DateStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateStart.Location = new System.Drawing.Point(712, 17);
            this.DateStart.Name = "DateStart";
            this.DateStart.Size = new System.Drawing.Size(101, 20);
            this.DateStart.TabIndex = 26;
            this.DateStart.Value = new System.DateTime(2023, 4, 25, 2, 27, 0, 0);
            this.DateStart.ValueChanged += new System.EventHandler(this.DateStart_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(635, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 25);
            this.label1.TabIndex = 22;
            this.label1.Text = "Bắt đầu";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // roundedPanel3
            // 
            this.roundedPanel3.BackColor = System.Drawing.Color.White;
            this.roundedPanel3.BorderColor = System.Drawing.Color.LightGray;
            this.roundedPanel3.BorderRadius = 5;
            this.roundedPanel3.BorderThickness = 2;
            this.roundedPanel3.Controls.Add(this.ChartCHDN);
            this.roundedPanel3.Location = new System.Drawing.Point(26, 17);
            this.roundedPanel3.Name = "roundedPanel3";
            this.roundedPanel3.Size = new System.Drawing.Size(572, 559);
            this.roundedPanel3.TabIndex = 29;
            // 
            // ChartCHDN
            // 
            chartArea1.Name = "ChartArea1";
            this.ChartCHDN.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.ChartCHDN.Legends.Add(legend1);
            this.ChartCHDN.Location = new System.Drawing.Point(5, 8);
            this.ChartCHDN.Name = "ChartCHDN";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.ChartCHDN.Series.Add(series1);
            this.ChartCHDN.Size = new System.Drawing.Size(560, 544);
            this.ChartCHDN.TabIndex = 0;
            this.ChartCHDN.Text = "chart1";
            // 
            // roundedPanel2
            // 
            this.roundedPanel2.BackColor = System.Drawing.Color.White;
            this.roundedPanel2.BorderColor = System.Drawing.Color.LightGray;
            this.roundedPanel2.BorderRadius = 5;
            this.roundedPanel2.BorderThickness = 2;
            this.roundedPanel2.Controls.Add(this.ChartSDDV);
            this.roundedPanel2.Location = new System.Drawing.Point(630, 50);
            this.roundedPanel2.Name = "roundedPanel2";
            this.roundedPanel2.Size = new System.Drawing.Size(505, 260);
            this.roundedPanel2.TabIndex = 5;
            // 
            // ChartSDDV
            // 
            this.ChartSDDV.BackColor = System.Drawing.Color.WhiteSmoke;
            chartArea2.Name = "ChartArea1";
            this.ChartSDDV.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.ChartSDDV.Legends.Add(legend2);
            this.ChartSDDV.Location = new System.Drawing.Point(3, 3);
            this.ChartSDDV.Name = "ChartSDDV";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.ChartSDDV.Series.Add(series2);
            this.ChartSDDV.Size = new System.Drawing.Size(499, 254);
            this.ChartSDDV.TabIndex = 1;
            this.ChartSDDV.Text = "chart1";
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.Color.White;
            this.roundedPanel1.BorderColor = System.Drawing.Color.LightGray;
            this.roundedPanel1.BorderRadius = 5;
            this.roundedPanel1.BorderThickness = 2;
            this.roundedPanel1.Controls.Add(this.chartDay);
            this.roundedPanel1.Location = new System.Drawing.Point(630, 333);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(505, 243);
            this.roundedPanel1.TabIndex = 4;
            // 
            // chartDay
            // 
            chartArea3.Name = "ChartArea1";
            this.chartDay.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartDay.Legends.Add(legend3);
            this.chartDay.Location = new System.Drawing.Point(9, 11);
            this.chartDay.Name = "chartDay";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartDay.Series.Add(series3);
            this.chartDay.Size = new System.Drawing.Size(493, 229);
            this.chartDay.TabIndex = 0;
            this.chartDay.Text = "chart1";
            // 
            // ExpExcel_Panel
            // 
            this.ExpExcel_Panel.BackColor = System.Drawing.Color.LightGray;
            this.ExpExcel_Panel.BorderColor = System.Drawing.Color.LightGray;
            this.ExpExcel_Panel.BorderRadius = 5;
            this.ExpExcel_Panel.BorderThickness = 2;
            this.ExpExcel_Panel.Controls.Add(this.ExpPDF);
            this.ExpExcel_Panel.Location = new System.Drawing.Point(1030, 7);
            this.ExpExcel_Panel.Name = "ExpExcel_Panel";
            this.ExpExcel_Panel.Size = new System.Drawing.Size(105, 32);
            this.ExpExcel_Panel.TabIndex = 25;
            // 
            // ExpPDF
            // 
            this.ExpPDF.BackColor = System.Drawing.Color.Transparent;
            this.ExpPDF.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExpPDF.ForeColor = System.Drawing.Color.White;
            this.ExpPDF.Location = new System.Drawing.Point(5, -10);
            this.ExpPDF.Name = "ExpPDF";
            this.ExpPDF.Size = new System.Drawing.Size(110, 49);
            this.ExpPDF.TabIndex = 21;
            this.ExpPDF.Text = "Xuất PDF";
            this.ExpPDF.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ExpPDF.Click += new System.EventHandler(this.ExpPDF_Click);
            // 
            // UC_RVM_Serv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.ExpExcel_Panel);
            this.Controls.Add(this.roundedPanel3);
            this.Controls.Add(this.roundedPanel2);
            this.Controls.Add(this.roundedPanel1);
            this.Controls.Add(this.DateEnd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DateStart);
            this.Name = "UC_RVM_Serv";
            this.Size = new System.Drawing.Size(1160, 600);
            this.Load += new System.EventHandler(this.UC_RVM_Serv_Load);
            this.roundedPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ChartCHDN)).EndInit();
            this.roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ChartSDDV)).EndInit();
            this.roundedPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDay)).EndInit();
            this.ExpExcel_Panel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Custom.RoundedPanel roundedPanel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDay;
        private System.Windows.Forms.DateTimePicker DateEnd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker DateStart;
        private System.Windows.Forms.Label label1;
        private Custom.RoundedPanel roundedPanel2;
        private System.Windows.Forms.DataVisualization.Charting.Chart ChartSDDV;
        private Custom.RoundedPanel roundedPanel3;
        private System.Windows.Forms.DataVisualization.Charting.Chart ChartCHDN;
        private Custom.RoundedPanel ExpExcel_Panel;
        private System.Windows.Forms.Label ExpPDF;
    }
}
