using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnSignOut = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.roundedPanel1 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.LabelChiTiet = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.mainPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.FilterCode = new _15NgayCuoiCung.Custom.FlatComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.DateStart = new System.Windows.Forms.DateTimePicker();
            this.DateEnd = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.expExcel = new System.Windows.Forms.Button();
            this.flatComboBox1 = new _15NgayCuoiCung.Custom.FlatComboBox();
            this.flatComboBox2 = new _15NgayCuoiCung.Custom.FlatComboBox();
            this.roundedPanel1.SuspendLayout();
            this.panelContainer.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSignOut
            // 
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnSignOut.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSignOut.Font = new System.Drawing.Font("Leelawadee UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.White;
            this.btnSignOut.Location = new System.Drawing.Point(12, 12);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(141, 47);
            this.btnSignOut.TabIndex = 12;
            this.btnSignOut.Text = "SIGN OUT";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label5.Location = new System.Drawing.Point(155, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(761, 28);
            this.label5.TabIndex = 22;
            this.label5.Text = "ĐÂY LÀ TRANG XEM LẠI LỊCH SỬ LÀM VIỆC CỦA CÁC QUẢN LÝ";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.Color.Transparent;
            this.roundedPanel1.BorderColor = System.Drawing.Color.Black;
            this.roundedPanel1.BorderRadius = 1;
            this.roundedPanel1.BorderThickness = 0;
            this.roundedPanel1.Controls.Add(this.LabelChiTiet);
            this.roundedPanel1.Controls.Add(this.label1);
            this.roundedPanel1.Location = new System.Drawing.Point(16, 630);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(1077, 100);
            this.roundedPanel1.TabIndex = 24;
            // 
            // LabelChiTiet
            // 
            this.LabelChiTiet.AutoSize = true;
            this.LabelChiTiet.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelChiTiet.ForeColor = System.Drawing.Color.White;
            this.LabelChiTiet.Location = new System.Drawing.Point(117, 14);
            this.LabelChiTiet.MaximumSize = new System.Drawing.Size(500, 500);
            this.LabelChiTiet.Name = "LabelChiTiet";
            this.LabelChiTiet.Size = new System.Drawing.Size(201, 32);
            this.LabelChiTiet.TabIndex = 1;
            this.LabelChiTiet.Text = "Thông tin chi tiết";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(16, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chi tiết:";
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.Transparent;
            this.panelContainer.Controls.Add(this.mainPanel);
            this.panelContainer.Controls.Add(this.panelHeader);
            this.panelContainer.Location = new System.Drawing.Point(16, 77);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(900, 530);
            this.panelContainer.TabIndex = 25;
            // 
            // mainPanel
            // 
            this.mainPanel.AutoScroll = true;
            this.mainPanel.Controls.Add(this.flatComboBox1);
            this.mainPanel.Controls.Add(this.flatComboBox2);
            this.mainPanel.Location = new System.Drawing.Point(3, 49);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(894, 478);
            this.mainPanel.TabIndex = 27;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.Transparent;
            this.panelHeader.Location = new System.Drawing.Point(3, 3);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(894, 40);
            this.panelHeader.TabIndex = 26;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label2.Location = new System.Drawing.Point(918, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 28);
            this.label2.TabIndex = 27;
            this.label2.Text = "Hành động";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FilterCode
            // 
            this.FilterCode.BackColor = System.Drawing.Color.White;
            this.FilterCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.FilterCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.FilterCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FilterCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FilterCode.ForeColor = System.Drawing.Color.Black;
            this.FilterCode.FormattingEnabled = true;
            this.FilterCode.Location = new System.Drawing.Point(927, 149);
            this.FilterCode.Name = "FilterCode";
            this.FilterCode.Size = new System.Drawing.Size(166, 26);
            this.FilterCode.TabIndex = 28;
            this.FilterCode.SelectedIndexChanged += new System.EventHandler(this.FilterCode_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label3.Location = new System.Drawing.Point(922, 188);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 28);
            this.label3.TabIndex = 29;
            this.label3.Text = "Bắt đầu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DateStart
            // 
            this.DateStart.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.DateStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateStart.Location = new System.Drawing.Point(927, 219);
            this.DateStart.Name = "DateStart";
            this.DateStart.Size = new System.Drawing.Size(166, 20);
            this.DateStart.TabIndex = 30;
            this.DateStart.Value = new System.DateTime(2024, 4, 25, 1, 2, 0, 0);
            this.DateStart.ValueChanged += new System.EventHandler(this.DateStart_ValueChanged);
            // 
            // DateEnd
            // 
            this.DateEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateEnd.Location = new System.Drawing.Point(927, 294);
            this.DateEnd.Name = "DateEnd";
            this.DateEnd.Size = new System.Drawing.Size(166, 20);
            this.DateEnd.TabIndex = 32;
            this.DateEnd.Value = new System.DateTime(2026, 4, 25, 1, 2, 0, 0);
            this.DateEnd.ValueChanged += new System.EventHandler(this.DateEnd_ValueChanged);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label4.Location = new System.Drawing.Point(922, 263);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(121, 28);
            this.label4.TabIndex = 31;
            this.label4.Text = "Kết thúc";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // expExcel
            // 
            this.expExcel.BackColor = System.Drawing.Color.Black;
            this.expExcel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.expExcel.Font = new System.Drawing.Font("Leelawadee UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expExcel.ForeColor = System.Drawing.Color.White;
            this.expExcel.Location = new System.Drawing.Point(927, 334);
            this.expExcel.Name = "expExcel";
            this.expExcel.Size = new System.Drawing.Size(166, 47);
            this.expExcel.TabIndex = 33;
            this.expExcel.Text = "Xuất Excel";
            this.expExcel.UseVisualStyleBackColor = false;
            this.expExcel.Click += new System.EventHandler(this.expExcel_Click);
            // 
            // flatComboBox1
            // 
            this.flatComboBox1.BackColor = System.Drawing.Color.White;
            this.flatComboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.flatComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.flatComboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.flatComboBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.flatComboBox1.ForeColor = System.Drawing.Color.Black;
            this.flatComboBox1.FormattingEnabled = true;
            this.flatComboBox1.Location = new System.Drawing.Point(3, 3);
            this.flatComboBox1.Name = "flatComboBox1";
            this.flatComboBox1.Size = new System.Drawing.Size(166, 26);
            this.flatComboBox1.TabIndex = 35;
            // 
            // flatComboBox2
            // 
            this.flatComboBox2.BackColor = System.Drawing.Color.White;
            this.flatComboBox2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.flatComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.flatComboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.flatComboBox2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.flatComboBox2.ForeColor = System.Drawing.Color.Black;
            this.flatComboBox2.FormattingEnabled = true;
            this.flatComboBox2.Location = new System.Drawing.Point(175, 3);
            this.flatComboBox2.Name = "flatComboBox2";
            this.flatComboBox2.Size = new System.Drawing.Size(166, 26);
            this.flatComboBox2.TabIndex = 36;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.CancelButton = this.btnSignOut;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.expExcel);
            this.Controls.Add(this.DateEnd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DateStart);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.FilterCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.roundedPanel1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnSignOut);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống ERP";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.roundedPanel1.ResumeLayout(false);
            this.roundedPanel1.PerformLayout();
            this.panelContainer.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Label label5;
        private Custom.RoundedPanel roundedPanel1;
        private System.Windows.Forms.Label LabelChiTiet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.FlowLayoutPanel mainPanel;
        private System.Windows.Forms.Label label2;
        private FlatComboBox FilterCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker DateStart;
        private System.Windows.Forms.DateTimePicker DateEnd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button expExcel;
        private FlatComboBox flatComboBox1;
        private FlatComboBox flatComboBox2;
    }
}

