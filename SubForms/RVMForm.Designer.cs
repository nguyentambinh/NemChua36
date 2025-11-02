using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.SubForms
{
    partial class RVMForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.mainPanel = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.roundedPanel1 = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.Nav_Dtdv = new System.Windows.Forms.Panel();
            this.Pic_Dtdv = new System.Windows.Forms.PictureBox();
            this.NameTab_Dtdv = new System.Windows.Forms.Label();
            this.Nav_Dtda = new System.Windows.Forms.Panel();
            this.Pic_Dtda = new System.Windows.Forms.PictureBox();
            this.NameTab_Dtda = new System.Windows.Forms.Label();
            this.TienTrinh_DangKy_Line = new _15NgayCuoiCung.Custom.RoundedPanel();
            this.BtnExit = new System.Windows.Forms.Label();
            this.roundedPanel1.SuspendLayout();
            this.Nav_Dtdv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Dtdv)).BeginInit();
            this.Nav_Dtda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Dtda)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(68)))), ((int)(((byte)(103)))));
            this.label1.Location = new System.Drawing.Point(21, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(376, 51);
            this.label1.TabIndex = 7;
            this.label1.Text = "QUẢN LÝ DOANH THU";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(8)))), ((int)(((byte)(58)))));
            this.mainPanel.BorderRadius = 5;
            this.mainPanel.BorderThickness = 4;
            this.mainPanel.Location = new System.Drawing.Point(12, 139);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1160, 600);
            this.mainPanel.TabIndex = 8;
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(8)))), ((int)(((byte)(58)))));
            this.roundedPanel1.BorderColor = System.Drawing.Color.White;
            this.roundedPanel1.BorderRadius = 1;
            this.roundedPanel1.BorderThickness = 3;
            this.roundedPanel1.Controls.Add(this.BtnExit);
            this.roundedPanel1.Controls.Add(this.Nav_Dtdv);
            this.roundedPanel1.Controls.Add(this.Nav_Dtda);
            this.roundedPanel1.Controls.Add(this.TienTrinh_DangKy_Line);
            this.roundedPanel1.Location = new System.Drawing.Point(0, 76);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(1186, 57);
            this.roundedPanel1.TabIndex = 1;
            // 
            // Nav_Dtdv
            // 
            this.Nav_Dtdv.Controls.Add(this.Pic_Dtdv);
            this.Nav_Dtdv.Controls.Add(this.NameTab_Dtdv);
            this.Nav_Dtdv.Location = new System.Drawing.Point(228, 2);
            this.Nav_Dtdv.Name = "Nav_Dtdv";
            this.Nav_Dtdv.Size = new System.Drawing.Size(198, 52);
            this.Nav_Dtdv.TabIndex = 25;
            // 
            // Pic_Dtdv
            // 
            this.Pic_Dtdv.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_Dtdv.Location = new System.Drawing.Point(8, 7);
            this.Pic_Dtdv.Name = "Pic_Dtdv";
            this.Pic_Dtdv.Size = new System.Drawing.Size(35, 35);
            this.Pic_Dtdv.TabIndex = 5;
            this.Pic_Dtdv.TabStop = false;
            // 
            // NameTab_Dtdv
            // 
            this.NameTab_Dtdv.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Dtdv.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.NameTab_Dtdv.ForeColor = System.Drawing.Color.White;
            this.NameTab_Dtdv.Location = new System.Drawing.Point(44, 14);
            this.NameTab_Dtdv.Name = "NameTab_Dtdv";
            this.NameTab_Dtdv.Size = new System.Drawing.Size(158, 22);
            this.NameTab_Dtdv.TabIndex = 6;
            this.NameTab_Dtdv.Text = "Doanh thu dịch vụ";
            this.NameTab_Dtdv.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_Dtdv.Click += new System.EventHandler(this.NameTab_Dtdv_Click);
            // 
            // Nav_Dtda
            // 
            this.Nav_Dtda.Controls.Add(this.Pic_Dtda);
            this.Nav_Dtda.Controls.Add(this.NameTab_Dtda);
            this.Nav_Dtda.Location = new System.Drawing.Point(28, 2);
            this.Nav_Dtda.Name = "Nav_Dtda";
            this.Nav_Dtda.Size = new System.Drawing.Size(198, 52);
            this.Nav_Dtda.TabIndex = 8;
            // 
            // Pic_Dtda
            // 
            this.Pic_Dtda.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_Dtda.Location = new System.Drawing.Point(8, 7);
            this.Pic_Dtda.Name = "Pic_Dtda";
            this.Pic_Dtda.Size = new System.Drawing.Size(35, 35);
            this.Pic_Dtda.TabIndex = 5;
            this.Pic_Dtda.TabStop = false;
            // 
            // NameTab_Dtda
            // 
            this.NameTab_Dtda.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Dtda.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.NameTab_Dtda.ForeColor = System.Drawing.Color.White;
            this.NameTab_Dtda.Location = new System.Drawing.Point(44, 14);
            this.NameTab_Dtda.Name = "NameTab_Dtda";
            this.NameTab_Dtda.Size = new System.Drawing.Size(158, 22);
            this.NameTab_Dtda.TabIndex = 6;
            this.NameTab_Dtda.Text = "Doanh thu dự án";
            this.NameTab_Dtda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_Dtda.Click += new System.EventHandler(this.NameTab_Dtda_Click);
            // 
            // TienTrinh_DangKy_Line
            // 
            this.TienTrinh_DangKy_Line.BackColor = System.Drawing.Color.White;
            this.TienTrinh_DangKy_Line.BorderColor = System.Drawing.Color.LightGray;
            this.TienTrinh_DangKy_Line.BorderRadius = 1;
            this.TienTrinh_DangKy_Line.BorderThickness = 2;
            this.TienTrinh_DangKy_Line.Location = new System.Drawing.Point(226, 2);
            this.TienTrinh_DangKy_Line.Name = "TienTrinh_DangKy_Line";
            this.TienTrinh_DangKy_Line.Size = new System.Drawing.Size(3, 54);
            this.TienTrinh_DangKy_Line.TabIndex = 24;
            // 
            // BtnExit
            // 
            this.BtnExit.BackColor = System.Drawing.Color.Transparent;
            this.BtnExit.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.BtnExit.ForeColor = System.Drawing.Color.White;
            this.BtnExit.Location = new System.Drawing.Point(1085, 11);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(87, 32);
            this.BtnExit.TabIndex = 7;
            this.BtnExit.Text = "Đăng xuất";
            this.BtnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // RVMForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.roundedPanel1);
            this.DoubleBuffered = true;
            this.Name = "RVMForm";
            this.Text = "RVMForm";
            this.roundedPanel1.ResumeLayout(false);
            this.Nav_Dtdv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Dtdv)).EndInit();
            this.Nav_Dtda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Dtda)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Custom.RoundedPanel roundedPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox Pic_Dtda;
        private System.Windows.Forms.Label NameTab_Dtda;
        private Custom.RoundedPanel TienTrinh_DangKy_Line;
        private System.Windows.Forms.Panel Nav_Dtdv;
        private System.Windows.Forms.PictureBox Pic_Dtdv;
        private System.Windows.Forms.Label NameTab_Dtdv;
        private System.Windows.Forms.Panel Nav_Dtda;
        private Custom.RoundedPanel mainPanel;
        private System.Windows.Forms.Label BtnExit;
    }
}