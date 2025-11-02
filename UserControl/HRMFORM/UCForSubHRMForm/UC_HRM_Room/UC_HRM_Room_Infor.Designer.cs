using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.HRMFORM.UCForSubHRMForm.UC_HRM_Room
{
    partial class UC_HRM_Room_Infor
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.Chart_GioiTinh = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Chart_ViTriCongViec = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Infor_BtnEdit = new System.Windows.Forms.Button();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.CTPB_Infor_Display_MaPB = new System.Windows.Forms.Label();
            this.CTPB_Infor_Value_MaPB = new PlaceholderTextBox();
            this.CTPB_Infor_MaDiaDiem = new FlatComboBox();
            this.Infor_BtnEdit_OK = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Chart_GioiTinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Chart_ViTriCongViec)).BeginInit();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.Infor_BtnEdit_OK);
            this.mainPanel.Controls.Add(this.Chart_GioiTinh);
            this.mainPanel.Controls.Add(this.Chart_ViTriCongViec);
            this.mainPanel.Controls.Add(this.CTPB_Infor_Value_MaPB);
            this.mainPanel.Controls.Add(this.Infor_BtnEdit);
            this.mainPanel.Controls.Add(this.panel5);
            this.mainPanel.Controls.Add(this.panel1);
            this.mainPanel.Location = new System.Drawing.Point(3, 3);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(665, 370);
            this.mainPanel.TabIndex = 20;
            // 
            // Chart_GioiTinh
            // 
            chartArea3.Name = "ChartArea1";
            this.Chart_GioiTinh.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.Chart_GioiTinh.Legends.Add(legend3);
            this.Chart_GioiTinh.Location = new System.Drawing.Point(278, 189);
            this.Chart_GioiTinh.Name = "Chart_GioiTinh";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.Chart_GioiTinh.Series.Add(series3);
            this.Chart_GioiTinh.Size = new System.Drawing.Size(361, 155);
            this.Chart_GioiTinh.TabIndex = 32;
            this.Chart_GioiTinh.Text = "chart1";
            // 
            // Chart_ViTriCongViec
            // 
            chartArea4.Name = "ChartArea1";
            this.Chart_ViTriCongViec.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.Chart_ViTriCongViec.Legends.Add(legend4);
            this.Chart_ViTriCongViec.Location = new System.Drawing.Point(288, 13);
            this.Chart_ViTriCongViec.Name = "Chart_ViTriCongViec";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.Chart_ViTriCongViec.Series.Add(series4);
            this.Chart_ViTriCongViec.Size = new System.Drawing.Size(361, 155);
            this.Chart_ViTriCongViec.TabIndex = 31;
            this.Chart_ViTriCongViec.Text = "chart1";
            // 
            // Infor_BtnEdit
            // 
            this.Infor_BtnEdit.BackColor = System.Drawing.Color.IndianRed;
            this.Infor_BtnEdit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Infor_BtnEdit.ForeColor = System.Drawing.Color.White;
            this.Infor_BtnEdit.Location = new System.Drawing.Point(55, 262);
            this.Infor_BtnEdit.Name = "Infor_BtnEdit";
            this.Infor_BtnEdit.Size = new System.Drawing.Size(138, 50);
            this.Infor_BtnEdit.TabIndex = 29;
            this.Infor_BtnEdit.Text = "Sửa thông tin";
            this.Infor_BtnEdit.UseVisualStyleBackColor = false;
            this.Infor_BtnEdit.Click += new System.EventHandler(this.Infor_BtnEdit_Click);
            // 
            // panel5
            // 
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.CTPB_Infor_MaDiaDiem);
            this.panel5.Controls.Add(this.panel6);
            this.panel5.Location = new System.Drawing.Point(55, 158);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(193, 85);
            this.panel5.TabIndex = 22;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.IndianRed;
            this.panel6.Controls.Add(this.label3);
            this.panel6.ForeColor = System.Drawing.Color.White;
            this.panel6.Location = new System.Drawing.Point(10, 8);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(172, 32);
            this.panel6.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(40, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 25);
            this.label3.TabIndex = 17;
            this.label3.Text = "Địa điểm ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.CTPB_Infor_Display_MaPB);
            this.panel1.Location = new System.Drawing.Point(55, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(193, 76);
            this.panel1.TabIndex = 19;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.IndianRed;
            this.panel2.Controls.Add(this.label5);
            this.panel2.ForeColor = System.Drawing.Color.White;
            this.panel2.Location = new System.Drawing.Point(10, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(173, 32);
            this.panel2.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(13, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 25);
            this.label5.TabIndex = 17;
            this.label5.Text = "Mã phòng ban";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CTPB_Infor_Display_MaPB
            // 
            this.CTPB_Infor_Display_MaPB.AutoSize = true;
            this.CTPB_Infor_Display_MaPB.BackColor = System.Drawing.Color.Transparent;
            this.CTPB_Infor_Display_MaPB.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_Infor_Display_MaPB.ForeColor = System.Drawing.Color.Black;
            this.CTPB_Infor_Display_MaPB.Location = new System.Drawing.Point(56, 41);
            this.CTPB_Infor_Display_MaPB.Name = "CTPB_Infor_Display_MaPB";
            this.CTPB_Infor_Display_MaPB.Size = new System.Drawing.Size(52, 21);
            this.CTPB_Infor_Display_MaPB.TabIndex = 18;
            this.CTPB_Infor_Display_MaPB.Text = "ABCD";
            this.CTPB_Infor_Display_MaPB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CTPB_Infor_Value_MaPB
            // 
            this.CTPB_Infor_Value_MaPB.BackColor = System.Drawing.Color.White;
            this.CTPB_Infor_Value_MaPB.Location = new System.Drawing.Point(55, 126);
            this.CTPB_Infor_Value_MaPB.Name = "CTPB_Infor_Value_MaPB";
            this.CTPB_Infor_Value_MaPB.PlaceholderText = "Thay đổi mã";
            this.CTPB_Infor_Value_MaPB.ShowUnderline = false;
            this.CTPB_Infor_Value_MaPB.Size = new System.Drawing.Size(193, 30);
            this.CTPB_Infor_Value_MaPB.TabIndex = 30;
            this.CTPB_Infor_Value_MaPB.TextValue = "";
            // 
            // CTPB_Infor_MaDiaDiem
            // 
            this.CTPB_Infor_MaDiaDiem.BackColor = System.Drawing.Color.White;
            this.CTPB_Infor_MaDiaDiem.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CTPB_Infor_MaDiaDiem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CTPB_Infor_MaDiaDiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CTPB_Infor_MaDiaDiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CTPB_Infor_MaDiaDiem.ForeColor = System.Drawing.Color.Black;
            this.CTPB_Infor_MaDiaDiem.FormattingEnabled = true;
            this.CTPB_Infor_MaDiaDiem.Location = new System.Drawing.Point(10, 45);
            this.CTPB_Infor_MaDiaDiem.Name = "CTPB_Infor_MaDiaDiem";
            this.CTPB_Infor_MaDiaDiem.Size = new System.Drawing.Size(172, 26);
            this.CTPB_Infor_MaDiaDiem.TabIndex = 21;
            // 
            // Infor_BtnEdit_OK
            // 
            this.Infor_BtnEdit_OK.BackColor = System.Drawing.Color.Brown;
            this.Infor_BtnEdit_OK.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Infor_BtnEdit_OK.ForeColor = System.Drawing.Color.White;
            this.Infor_BtnEdit_OK.Location = new System.Drawing.Point(199, 262);
            this.Infor_BtnEdit_OK.Name = "Infor_BtnEdit_OK";
            this.Infor_BtnEdit_OK.Size = new System.Drawing.Size(49, 50);
            this.Infor_BtnEdit_OK.TabIndex = 33;
            this.Infor_BtnEdit_OK.Text = "OK";
            this.Infor_BtnEdit_OK.UseVisualStyleBackColor = false;
            this.Infor_BtnEdit_OK.Click += new System.EventHandler(this.Infor_BtnEdit_OK_Click);
            // 
            // UC_HRM_Room_Infor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.mainPanel);
            this.Name = "UC_HRM_Room_Infor";
            this.Size = new System.Drawing.Size(665, 370);
            this.Load += new System.EventHandler(this.UC_HRM_Room_Infor_Load);
            this.mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Chart_GioiTinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Chart_ViTriCongViec)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label CTPB_Infor_Display_MaPB;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel5;
        private FlatComboBox CTPB_Infor_MaDiaDiem;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label3;
        private PlaceholderTextBox CTPB_Infor_Value_MaPB;
        private System.Windows.Forms.Button Infor_BtnEdit;
        private System.Windows.Forms.DataVisualization.Charting.Chart Chart_ViTriCongViec;
        private System.Windows.Forms.DataVisualization.Charting.Chart Chart_GioiTinh;
        private System.Windows.Forms.Button Infor_BtnEdit_OK;
    }
}
