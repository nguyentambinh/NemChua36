using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.SubForms
{
    partial class PJMForm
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
            this.components = new System.ComponentModel.Container();
            this.timerDisplay = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.mainPanel = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.roundedPanel2 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.Pic_AddNV = new System.Windows.Forms.PictureBox();
            this.NameTab_AddNV = new System.Windows.Forms.Label();
            this.Pic_AddDuAn = new System.Windows.Forms.PictureBox();
            this.NameTab_AddDuAn = new System.Windows.Forms.Label();
            this.Pic_DuAn = new System.Windows.Forms.PictureBox();
            this.NameTab_DuAn = new System.Windows.Forms.Label();
            this.roundedPanel1 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.TimeDisplay = new System.Windows.Forms.Label();
            this.menuIcon = new System.Windows.Forms.PictureBox();
            this.findProject = new PlaceholderTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.roundedPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_AddNV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_AddDuAn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_DuAn)).BeginInit();
            this.roundedPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // timerDisplay
            // 
            this.timerDisplay.Tick += new System.EventHandler(this.timerDisplay_Tick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(16, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(34, 33);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.mainPanel.BorderColor = System.Drawing.Color.LightGray;
            this.mainPanel.BorderRadius = 1;
            this.mainPanel.BorderThickness = 3;
            this.mainPanel.Location = new System.Drawing.Point(195, 102);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(970, 640);
            this.mainPanel.TabIndex = 5;
            // 
            // roundedPanel2
            // 
            this.roundedPanel2.BackColor = System.Drawing.Color.White;
            this.roundedPanel2.BorderColor = System.Drawing.Color.LightGray;
            this.roundedPanel2.BorderRadius = 1;
            this.roundedPanel2.BorderThickness = 3;
            this.roundedPanel2.Controls.Add(this.Pic_AddNV);
            this.roundedPanel2.Controls.Add(this.NameTab_AddNV);
            this.roundedPanel2.Controls.Add(this.Pic_AddDuAn);
            this.roundedPanel2.Controls.Add(this.NameTab_AddDuAn);
            this.roundedPanel2.Controls.Add(this.Pic_DuAn);
            this.roundedPanel2.Controls.Add(this.NameTab_DuAn);
            this.roundedPanel2.Location = new System.Drawing.Point(1, 83);
            this.roundedPanel2.Name = "roundedPanel2";
            this.roundedPanel2.Size = new System.Drawing.Size(174, 679);
            this.roundedPanel2.TabIndex = 1;
            // 
            // Pic_AddNV
            // 
            this.Pic_AddNV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_AddNV.Location = new System.Drawing.Point(11, 155);
            this.Pic_AddNV.Name = "Pic_AddNV";
            this.Pic_AddNV.Size = new System.Drawing.Size(35, 35);
            this.Pic_AddNV.TabIndex = 7;
            this.Pic_AddNV.TabStop = false;
            // 
            // NameTab_AddNV
            // 
            this.NameTab_AddNV.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_AddNV.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.NameTab_AddNV.ForeColor = System.Drawing.Color.LightGray;
            this.NameTab_AddNV.Location = new System.Drawing.Point(45, 161);
            this.NameTab_AddNV.Name = "NameTab_AddNV";
            this.NameTab_AddNV.Size = new System.Drawing.Size(158, 22);
            this.NameTab_AddNV.TabIndex = 8;
            this.NameTab_AddNV.Text = "Thêm nhân sự";
            this.NameTab_AddNV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_AddNV.Click += new System.EventHandler(this.NameTab_AddNV_Click);
            // 
            // Pic_AddDuAn
            // 
            this.Pic_AddDuAn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_AddDuAn.Location = new System.Drawing.Point(11, 92);
            this.Pic_AddDuAn.Name = "Pic_AddDuAn";
            this.Pic_AddDuAn.Size = new System.Drawing.Size(35, 35);
            this.Pic_AddDuAn.TabIndex = 5;
            this.Pic_AddDuAn.TabStop = false;
            // 
            // NameTab_AddDuAn
            // 
            this.NameTab_AddDuAn.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_AddDuAn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.NameTab_AddDuAn.ForeColor = System.Drawing.Color.LightGray;
            this.NameTab_AddDuAn.Location = new System.Drawing.Point(45, 98);
            this.NameTab_AddDuAn.Name = "NameTab_AddDuAn";
            this.NameTab_AddDuAn.Size = new System.Drawing.Size(158, 22);
            this.NameTab_AddDuAn.TabIndex = 6;
            this.NameTab_AddDuAn.Text = "Thêm dự án";
            this.NameTab_AddDuAn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_AddDuAn.Click += new System.EventHandler(this.NameTab_AddDuAn_Click);
            // 
            // Pic_DuAn
            // 
            this.Pic_DuAn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_DuAn.Location = new System.Drawing.Point(11, 33);
            this.Pic_DuAn.Name = "Pic_DuAn";
            this.Pic_DuAn.Size = new System.Drawing.Size(35, 35);
            this.Pic_DuAn.TabIndex = 0;
            this.Pic_DuAn.TabStop = false;
            // 
            // NameTab_DuAn
            // 
            this.NameTab_DuAn.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_DuAn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.NameTab_DuAn.ForeColor = System.Drawing.Color.LightGray;
            this.NameTab_DuAn.Location = new System.Drawing.Point(45, 39);
            this.NameTab_DuAn.Name = "NameTab_DuAn";
            this.NameTab_DuAn.Size = new System.Drawing.Size(158, 22);
            this.NameTab_DuAn.TabIndex = 4;
            this.NameTab_DuAn.Text = "Tất cả dự án";
            this.NameTab_DuAn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_DuAn.Click += new System.EventHandler(this.NameTab_DuAn_Click);
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.Color.White;
            this.roundedPanel1.BorderColor = System.Drawing.Color.LightGray;
            this.roundedPanel1.BorderRadius = 1;
            this.roundedPanel1.BorderThickness = 3;
            this.roundedPanel1.Controls.Add(this.label1);
            this.roundedPanel1.Controls.Add(this.TimeDisplay);
            this.roundedPanel1.Controls.Add(this.menuIcon);
            this.roundedPanel1.Location = new System.Drawing.Point(1, 3);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(1182, 82);
            this.roundedPanel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(69)))), ((int)(((byte)(3)))));
            this.label1.Location = new System.Drawing.Point(187, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(376, 51);
            this.label1.TabIndex = 7;
            this.label1.Text = "QUẢN LÝ DỰ ÁN";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TimeDisplay
            // 
            this.TimeDisplay.BackColor = System.Drawing.Color.Transparent;
            this.TimeDisplay.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.TimeDisplay.ForeColor = System.Drawing.Color.LightGray;
            this.TimeDisplay.Location = new System.Drawing.Point(690, 28);
            this.TimeDisplay.Name = "TimeDisplay";
            this.TimeDisplay.Size = new System.Drawing.Size(386, 22);
            this.TimeDisplay.TabIndex = 5;
            this.TimeDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // menuIcon
            // 
            this.menuIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.menuIcon.Location = new System.Drawing.Point(37, 25);
            this.menuIcon.Name = "menuIcon";
            this.menuIcon.Size = new System.Drawing.Size(34, 33);
            this.menuIcon.TabIndex = 3;
            this.menuIcon.TabStop = false;
            this.menuIcon.Click += new System.EventHandler(this.menuIcon_Click);
            // 
            // findProject
            // 
            this.findProject.BackColor = System.Drawing.Color.White;
            this.findProject.Location = new System.Drawing.Point(55, 15);
            this.findProject.Name = "findProject";
            this.findProject.PlaceholderText = "Tìm dự án";
            this.findProject.ShowUnderline = false;
            this.findProject.Size = new System.Drawing.Size(200, 30);
            this.findProject.TabIndex = 5;
            this.findProject.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.findProject.TextValue = "";
            // 
            // PJMForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.roundedPanel2);
            this.Controls.Add(this.roundedPanel1);
            this.Name = "PJMForm";
            this.Text = "PJMForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.roundedPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_AddNV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_AddDuAn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_DuAn)).EndInit();
            this.roundedPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.menuIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Custom.RoundedPanel roundedPanel1;
        private System.Windows.Forms.PictureBox menuIcon;
        //private Custom.RoundedPanel roundedPanel3;
        private Custom.RoundedPanel roundedPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private PlaceholderTextBox findProject;
        public Custom.RoundedPanel mainPanel;
        private System.Windows.Forms.Label TimeDisplay;
        private System.Windows.Forms.Timer timerDisplay;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.PictureBox Pic_DuAn;
        public System.Windows.Forms.Label NameTab_DuAn;
        public System.Windows.Forms.PictureBox Pic_AddDuAn;
        public System.Windows.Forms.Label NameTab_AddDuAn;
        public System.Windows.Forms.PictureBox Pic_AddNV;
        public System.Windows.Forms.Label NameTab_AddNV;
    }
}