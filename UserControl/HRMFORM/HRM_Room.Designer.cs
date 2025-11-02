using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.HRMForm
{
    partial class HRM_Room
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
            this.flowLayoutPanelPhongBan = new System.Windows.Forms.FlowLayoutPanel();
            this.label = new System.Windows.Forms.Label();
            this.CTPB_ThemPB = new System.Windows.Forms.Button();
            this.PanelAddPB = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.ThemPB_OK = new System.Windows.Forms.Button();
            this.ThemPB_DiaDiem = new LabeledComboBox();
            this.ThemPB_TenPB = new UpPlaceHolderTextBox();
            this.ThemPB_MaPB = new UpPlaceHolderTextBox();
            this.Panel_ChiTietPhongBan = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.CTPB_XoaPB = new System.Windows.Forms.Button();
            this.CTPB_SuaPB_OK = new System.Windows.Forms.Button();
            this.CTPB_SuaPB = new System.Windows.Forms.Button();
            this.CTPB_ThemNV = new System.Windows.Forms.Button();
            this.CTPB_ChuyenDoi = new System.Windows.Forms.PictureBox();
            this.CTPB_NameControl = new System.Windows.Forms.Label();
            this.CTPB_MainPanel = new System.Windows.Forms.Panel();
            this.CTPB_txtName = new UpPlaceHolderTextBox();
            this.CTPB_TRGPHG = new LabeledComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CTPB_Name = new System.Windows.Forms.Label();
            this.More_Name = new System.Windows.Forms.Label();
            this.BtnGoBack = new System.Windows.Forms.PictureBox();
            this.PanelAddPB.SuspendLayout();
            this.Panel_ChiTietPhongBan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CTPB_ChuyenDoi)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnGoBack)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanelPhongBan
            // 
            this.flowLayoutPanelPhongBan.AutoScroll = true;
            this.flowLayoutPanelPhongBan.Location = new System.Drawing.Point(23, 91);
            this.flowLayoutPanelPhongBan.Name = "flowLayoutPanelPhongBan";
            this.flowLayoutPanelPhongBan.Size = new System.Drawing.Size(880, 515);
            this.flowLayoutPanelPhongBan.TabIndex = 0;
            // 
            // label
            // 
            this.label.BackColor = System.Drawing.Color.Transparent;
            this.label.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(152)))), ((int)(((byte)(89)))));
            this.label.Location = new System.Drawing.Point(15, 17);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(365, 54);
            this.label.TabIndex = 3;
            this.label.Text = "Danh sách phòng ban";
            this.label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CTPB_ThemPB
            // 
            this.CTPB_ThemPB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.CTPB_ThemPB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_ThemPB.ForeColor = System.Drawing.Color.White;
            this.CTPB_ThemPB.Location = new System.Drawing.Point(741, 17);
            this.CTPB_ThemPB.Name = "CTPB_ThemPB";
            this.CTPB_ThemPB.Size = new System.Drawing.Size(162, 50);
            this.CTPB_ThemPB.TabIndex = 30;
            this.CTPB_ThemPB.Text = "Thêm Phòng ban";
            this.CTPB_ThemPB.UseVisualStyleBackColor = false;
            this.CTPB_ThemPB.Click += new System.EventHandler(this.CTPB_ThemPB_Click);
            // 
            // PanelAddPB
            // 
            this.PanelAddPB.BackColor = System.Drawing.Color.White;
            this.PanelAddPB.BorderColor = System.Drawing.Color.Black;
            this.PanelAddPB.BorderRadius = 5;
            this.PanelAddPB.BorderThickness = 2;
            this.PanelAddPB.Controls.Add(this.ThemPB_OK);
            this.PanelAddPB.Controls.Add(this.ThemPB_DiaDiem);
            this.PanelAddPB.Controls.Add(this.ThemPB_TenPB);
            this.PanelAddPB.Controls.Add(this.ThemPB_MaPB);
            this.PanelAddPB.Location = new System.Drawing.Point(643, 63);
            this.PanelAddPB.Name = "PanelAddPB";
            this.PanelAddPB.Size = new System.Drawing.Size(259, 248);
            this.PanelAddPB.TabIndex = 0;
            // 
            // ThemPB_OK
            // 
            this.ThemPB_OK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ThemPB_OK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThemPB_OK.ForeColor = System.Drawing.Color.White;
            this.ThemPB_OK.Location = new System.Drawing.Point(31, 205);
            this.ThemPB_OK.Name = "ThemPB_OK";
            this.ThemPB_OK.Size = new System.Drawing.Size(200, 29);
            this.ThemPB_OK.TabIndex = 31;
            this.ThemPB_OK.Text = "Xác nhận thêm";
            this.ThemPB_OK.UseVisualStyleBackColor = false;
            this.ThemPB_OK.Click += new System.EventHandler(this.ThemPB_OK_Click);
            // 
            // ThemPB_DiaDiem
            // 
            this.ThemPB_DiaDiem.DataSource = null;
            this.ThemPB_DiaDiem.DisplayMember = "";
            this.ThemPB_DiaDiem.ForeColor = System.Drawing.Color.Silver;
            this.ThemPB_DiaDiem.LabelText = "Địa điểm";
            this.ThemPB_DiaDiem.Location = new System.Drawing.Point(31, 147);
            this.ThemPB_DiaDiem.Name = "ThemPB_DiaDiem";
            this.ThemPB_DiaDiem.SelectedValue = null;
            this.ThemPB_DiaDiem.Size = new System.Drawing.Size(200, 45);
            this.ThemPB_DiaDiem.TabIndex = 34;
            this.ThemPB_DiaDiem.TextValue = "";
            this.ThemPB_DiaDiem.ValueMember = "";
            // 
            // ThemPB_TenPB
            // 
            this.ThemPB_TenPB.BackColor = System.Drawing.Color.White;
            this.ThemPB_TenPB.Location = new System.Drawing.Point(31, 81);
            this.ThemPB_TenPB.Name = "ThemPB_TenPB";
            this.ThemPB_TenPB.PlaceholderText = "Tên Phòng ban";
            this.ThemPB_TenPB.Size = new System.Drawing.Size(200, 45);
            this.ThemPB_TenPB.TabIndex = 1;
            this.ThemPB_TenPB.TextValue = "";
            // 
            // ThemPB_MaPB
            // 
            this.ThemPB_MaPB.BackColor = System.Drawing.Color.White;
            this.ThemPB_MaPB.Location = new System.Drawing.Point(31, 18);
            this.ThemPB_MaPB.Name = "ThemPB_MaPB";
            this.ThemPB_MaPB.PlaceholderText = "Mã phòng ban";
            this.ThemPB_MaPB.Size = new System.Drawing.Size(200, 45);
            this.ThemPB_MaPB.TabIndex = 0;
            this.ThemPB_MaPB.TextValue = "";
            // 
            // Panel_ChiTietPhongBan
            // 
            this.Panel_ChiTietPhongBan.BackColor = System.Drawing.Color.White;
            this.Panel_ChiTietPhongBan.BorderColor = System.Drawing.Color.Black;
            this.Panel_ChiTietPhongBan.BorderRadius = 8;
            this.Panel_ChiTietPhongBan.BorderThickness = 3;
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_XoaPB);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_SuaPB_OK);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_SuaPB);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_ThemNV);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_ChuyenDoi);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_NameControl);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_MainPanel);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_txtName);
            this.Panel_ChiTietPhongBan.Controls.Add(this.CTPB_TRGPHG);
            this.Panel_ChiTietPhongBan.Controls.Add(this.panel1);
            this.Panel_ChiTietPhongBan.Controls.Add(this.BtnGoBack);
            this.Panel_ChiTietPhongBan.Location = new System.Drawing.Point(23, 78);
            this.Panel_ChiTietPhongBan.Name = "Panel_ChiTietPhongBan";
            this.Panel_ChiTietPhongBan.Size = new System.Drawing.Size(880, 528);
            this.Panel_ChiTietPhongBan.TabIndex = 0;
            // 
            // CTPB_XoaPB
            // 
            this.CTPB_XoaPB.BackColor = System.Drawing.Color.IndianRed;
            this.CTPB_XoaPB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_XoaPB.ForeColor = System.Drawing.Color.White;
            this.CTPB_XoaPB.Location = new System.Drawing.Point(699, 437);
            this.CTPB_XoaPB.Name = "CTPB_XoaPB";
            this.CTPB_XoaPB.Size = new System.Drawing.Size(162, 50);
            this.CTPB_XoaPB.TabIndex = 33;
            this.CTPB_XoaPB.Text = "Xóa Phòng ban";
            this.CTPB_XoaPB.UseVisualStyleBackColor = false;
            this.CTPB_XoaPB.Click += new System.EventHandler(this.CTPB_XoaPB_Click);
            // 
            // CTPB_SuaPB_OK
            // 
            this.CTPB_SuaPB_OK.BackColor = System.Drawing.Color.Green;
            this.CTPB_SuaPB_OK.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_SuaPB_OK.ForeColor = System.Drawing.Color.White;
            this.CTPB_SuaPB_OK.Location = new System.Drawing.Point(747, 15);
            this.CTPB_SuaPB_OK.Name = "CTPB_SuaPB_OK";
            this.CTPB_SuaPB_OK.Size = new System.Drawing.Size(50, 50);
            this.CTPB_SuaPB_OK.TabIndex = 32;
            this.CTPB_SuaPB_OK.Text = "OK";
            this.CTPB_SuaPB_OK.UseVisualStyleBackColor = false;
            this.CTPB_SuaPB_OK.Click += new System.EventHandler(this.CTPB_SuaPB_OK_Click);
            // 
            // CTPB_SuaPB
            // 
            this.CTPB_SuaPB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.CTPB_SuaPB.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_SuaPB.ForeColor = System.Drawing.Color.White;
            this.CTPB_SuaPB.Location = new System.Drawing.Point(699, 381);
            this.CTPB_SuaPB.Name = "CTPB_SuaPB";
            this.CTPB_SuaPB.Size = new System.Drawing.Size(162, 50);
            this.CTPB_SuaPB.TabIndex = 31;
            this.CTPB_SuaPB.Text = "Sửa Phòng ban";
            this.CTPB_SuaPB.UseVisualStyleBackColor = false;
            this.CTPB_SuaPB.Click += new System.EventHandler(this.CTPB_SuaPB_Click);
            // 
            // CTPB_ThemNV
            // 
            this.CTPB_ThemNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(192)))), ((int)(((byte)(190)))));
            this.CTPB_ThemNV.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_ThemNV.ForeColor = System.Drawing.Color.White;
            this.CTPB_ThemNV.Location = new System.Drawing.Point(699, 325);
            this.CTPB_ThemNV.Name = "CTPB_ThemNV";
            this.CTPB_ThemNV.Size = new System.Drawing.Size(162, 50);
            this.CTPB_ThemNV.TabIndex = 28;
            this.CTPB_ThemNV.Text = "Thêm Nhân viên";
            this.CTPB_ThemNV.UseVisualStyleBackColor = false;
            this.CTPB_ThemNV.Click += new System.EventHandler(this.CTPB_ThemNV_Click);
            // 
            // CTPB_ChuyenDoi
            // 
            this.CTPB_ChuyenDoi.BackgroundImage = global::_15NgayCuoiCung.Properties.Resources.ChuyenDoi;
            this.CTPB_ChuyenDoi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CTPB_ChuyenDoi.Location = new System.Drawing.Point(718, 117);
            this.CTPB_ChuyenDoi.Name = "CTPB_ChuyenDoi";
            this.CTPB_ChuyenDoi.Size = new System.Drawing.Size(118, 123);
            this.CTPB_ChuyenDoi.TabIndex = 29;
            this.CTPB_ChuyenDoi.TabStop = false;
            this.CTPB_ChuyenDoi.Click += new System.EventHandler(this.CTPB_ChuyenDoi_Click);
            // 
            // CTPB_NameControl
            // 
            this.CTPB_NameControl.AutoSize = true;
            this.CTPB_NameControl.BackColor = System.Drawing.Color.Transparent;
            this.CTPB_NameControl.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_NameControl.ForeColor = System.Drawing.Color.Black;
            this.CTPB_NameControl.Location = new System.Drawing.Point(13, 83);
            this.CTPB_NameControl.Name = "CTPB_NameControl";
            this.CTPB_NameControl.Size = new System.Drawing.Size(143, 21);
            this.CTPB_NameControl.TabIndex = 16;
            this.CTPB_NameControl.Text = "Danh sách nhân sự";
            this.CTPB_NameControl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CTPB_MainPanel
            // 
            this.CTPB_MainPanel.AutoScroll = true;
            this.CTPB_MainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CTPB_MainPanel.Location = new System.Drawing.Point(17, 117);
            this.CTPB_MainPanel.Name = "CTPB_MainPanel";
            this.CTPB_MainPanel.Size = new System.Drawing.Size(665, 370);
            this.CTPB_MainPanel.TabIndex = 27;
            // 
            // CTPB_txtName
            // 
            this.CTPB_txtName.BackColor = System.Drawing.Color.White;
            this.CTPB_txtName.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.CTPB_txtName.Location = new System.Drawing.Point(546, 15);
            this.CTPB_txtName.Name = "CTPB_txtName";
            this.CTPB_txtName.PlaceholderText = "Sửa tên phòng ban";
            this.CTPB_txtName.Size = new System.Drawing.Size(183, 48);
            this.CTPB_txtName.TabIndex = 26;
            this.CTPB_txtName.TextValue = "";
            // 
            // CTPB_TRGPHG
            // 
            this.CTPB_TRGPHG.DataSource = null;
            this.CTPB_TRGPHG.DisplayMember = "";
            this.CTPB_TRGPHG.ForeColor = System.Drawing.Color.Silver;
            this.CTPB_TRGPHG.LabelText = "Trưởng phòng";
            this.CTPB_TRGPHG.Location = new System.Drawing.Point(340, 18);
            this.CTPB_TRGPHG.Name = "CTPB_TRGPHG";
            this.CTPB_TRGPHG.SelectedValue = null;
            this.CTPB_TRGPHG.Size = new System.Drawing.Size(200, 45);
            this.CTPB_TRGPHG.TabIndex = 5;
            this.CTPB_TRGPHG.TextValue = "";
            this.CTPB_TRGPHG.ValueMember = "";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.panel1.Controls.Add(this.CTPB_Name);
            this.panel1.Controls.Add(this.More_Name);
            this.panel1.Location = new System.Drawing.Point(17, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(317, 51);
            this.panel1.TabIndex = 4;
            // 
            // CTPB_Name
            // 
            this.CTPB_Name.AutoSize = true;
            this.CTPB_Name.BackColor = System.Drawing.Color.Transparent;
            this.CTPB_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CTPB_Name.ForeColor = System.Drawing.Color.Black;
            this.CTPB_Name.Location = new System.Drawing.Point(93, 15);
            this.CTPB_Name.Name = "CTPB_Name";
            this.CTPB_Name.Size = new System.Drawing.Size(142, 21);
            this.CTPB_Name.TabIndex = 15;
            this.CTPB_Name.Text = "An Toàn Lao Động";
            this.CTPB_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // More_Name
            // 
            this.More_Name.AutoSize = true;
            this.More_Name.BackColor = System.Drawing.Color.Transparent;
            this.More_Name.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.More_Name.ForeColor = System.Drawing.Color.Black;
            this.More_Name.Location = new System.Drawing.Point(4, 15);
            this.More_Name.Name = "More_Name";
            this.More_Name.Size = new System.Drawing.Size(92, 21);
            this.More_Name.TabIndex = 13;
            this.More_Name.Text = "Phòng ban:";
            this.More_Name.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnGoBack
            // 
            this.BtnGoBack.BackgroundImage = global::_15NgayCuoiCung.Properties.Resources.MuiTenQuayDau1;
            this.BtnGoBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnGoBack.Location = new System.Drawing.Point(820, 11);
            this.BtnGoBack.Name = "BtnGoBack";
            this.BtnGoBack.Size = new System.Drawing.Size(45, 45);
            this.BtnGoBack.TabIndex = 0;
            this.BtnGoBack.TabStop = false;
            this.BtnGoBack.Click += new System.EventHandler(this.BtnGoBack_Click);
            // 
            // HRM_Room
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.CTPB_ThemPB);
            this.Controls.Add(this.PanelAddPB);
            this.Controls.Add(this.Panel_ChiTietPhongBan);
            this.Controls.Add(this.label);
            this.Controls.Add(this.flowLayoutPanelPhongBan);
            this.Name = "HRM_Room";
            this.Size = new System.Drawing.Size(930, 630);
            this.Load += new System.EventHandler(this.HRM_Room_Load);
            this.PanelAddPB.ResumeLayout(false);
            this.Panel_ChiTietPhongBan.ResumeLayout(false);
            this.Panel_ChiTietPhongBan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CTPB_ChuyenDoi)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BtnGoBack)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelPhongBan;
        private System.Windows.Forms.Label label;
        private Custom.RoundedPanel Panel_ChiTietPhongBan;
        private System.Windows.Forms.PictureBox BtnGoBack;
        private LabeledComboBox CTPB_TRGPHG;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label CTPB_Name;
        private System.Windows.Forms.Label More_Name;
        private UpPlaceHolderTextBox CTPB_txtName;
        private System.Windows.Forms.Panel CTPB_MainPanel;
        private System.Windows.Forms.Label CTPB_NameControl;
        private System.Windows.Forms.PictureBox CTPB_ChuyenDoi;
        private System.Windows.Forms.Button CTPB_ThemNV;
        private System.Windows.Forms.Button CTPB_ThemPB;
        private System.Windows.Forms.Button CTPB_SuaPB;
        private System.Windows.Forms.Button CTPB_SuaPB_OK;
        private System.Windows.Forms.Button CTPB_XoaPB;
        private Custom.RoundedPanel PanelAddPB;
        private LabeledComboBox ThemPB_DiaDiem;
        private UpPlaceHolderTextBox ThemPB_TenPB;
        private UpPlaceHolderTextBox ThemPB_MaPB;
        private System.Windows.Forms.Button ThemPB_OK;
    }
}
