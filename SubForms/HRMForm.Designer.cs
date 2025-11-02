using _15NgayCuoiCung.Custom;
namespace _15NgayCuoiCung.SubForms
{
    partial class HRMForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HRMForm));
            this.navPanel = new System.Windows.Forms.Panel();
            this.Nav_Work = new System.Windows.Forms.Panel();
            this.NameTab_Work = new System.Windows.Forms.Label();
            this.Pic_Work = new System.Windows.Forms.PictureBox();
            this.Nav_Health = new System.Windows.Forms.Panel();
            this.Pic_Health = new System.Windows.Forms.PictureBox();
            this.NameTab_Health = new System.Windows.Forms.Label();
            this.Nav_Infor = new System.Windows.Forms.Panel();
            this.Pic_Infor = new System.Windows.Forms.PictureBox();
            this.NameTab_Infor = new System.Windows.Forms.Label();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.Nav_Room = new System.Windows.Forms.Panel();
            this.NameTab_Room = new System.Windows.Forms.Label();
            this.Pic_Room = new System.Windows.Forms.PictureBox();
            this.Tri_Work = new TrianglePanel();
            this.Tri_Room = new TrianglePanel();
            this.Tri_Health = new TrianglePanel();
            this.Tri_Infor = new TrianglePanel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.signOut_Button = new System.Windows.Forms.ToolStripMenuItem();
            this.navPanel.SuspendLayout();
            this.Nav_Work.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Work)).BeginInit();
            this.Nav_Health.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Health)).BeginInit();
            this.Nav_Infor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Infor)).BeginInit();
            this.Nav_Room.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Room)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // navPanel
            // 
            this.navPanel.BackColor = System.Drawing.Color.White;
            this.navPanel.Controls.Add(this.Nav_Work);
            this.navPanel.Controls.Add(this.Nav_Health);
            this.navPanel.Controls.Add(this.Nav_Infor);
            this.navPanel.ForeColor = System.Drawing.Color.Black;
            this.navPanel.Location = new System.Drawing.Point(26, 87);
            this.navPanel.Name = "navPanel";
            this.navPanel.Size = new System.Drawing.Size(187, 630);
            this.navPanel.TabIndex = 0;
            // 
            // Nav_Work
            // 
            this.Nav_Work.BackColor = System.Drawing.Color.White;
            this.Nav_Work.Controls.Add(this.NameTab_Work);
            this.Nav_Work.Controls.Add(this.Pic_Work);
            this.Nav_Work.Location = new System.Drawing.Point(0, 184);
            this.Nav_Work.Name = "Nav_Work";
            this.Nav_Work.Size = new System.Drawing.Size(187, 30);
            this.Nav_Work.TabIndex = 5;
            // 
            // NameTab_Work
            // 
            this.NameTab_Work.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Work.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTab_Work.ForeColor = System.Drawing.Color.Black;
            this.NameTab_Work.Location = new System.Drawing.Point(40, 4);
            this.NameTab_Work.Name = "NameTab_Work";
            this.NameTab_Work.Size = new System.Drawing.Size(158, 22);
            this.NameTab_Work.TabIndex = 3;
            this.NameTab_Work.Text = "Lịch làm việc           >";
            this.NameTab_Work.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_Work.Click += new System.EventHandler(this.NameTab_Work_Click);
            // 
            // Pic_Work
            // 
            this.Pic_Work.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Work.BackgroundImage")));
            this.Pic_Work.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_Work.Image = ((System.Drawing.Image)(resources.GetObject("Pic_Work.Image")));
            this.Pic_Work.ImageLocation = "";
            this.Pic_Work.Location = new System.Drawing.Point(15, 3);
            this.Pic_Work.Name = "Pic_Work";
            this.Pic_Work.Size = new System.Drawing.Size(23, 24);
            this.Pic_Work.TabIndex = 2;
            this.Pic_Work.TabStop = false;
            // 
            // Nav_Health
            // 
            this.Nav_Health.BackColor = System.Drawing.Color.White;
            this.Nav_Health.Controls.Add(this.Pic_Health);
            this.Nav_Health.Controls.Add(this.NameTab_Health);
            this.Nav_Health.Location = new System.Drawing.Point(0, 75);
            this.Nav_Health.Name = "Nav_Health";
            this.Nav_Health.Size = new System.Drawing.Size(211, 30);
            this.Nav_Health.TabIndex = 3;
            // 
            // Pic_Health
            // 
            this.Pic_Health.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Health.BackgroundImage")));
            this.Pic_Health.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_Health.Image = ((System.Drawing.Image)(resources.GetObject("Pic_Health.Image")));
            this.Pic_Health.ImageLocation = "";
            this.Pic_Health.Location = new System.Drawing.Point(15, 3);
            this.Pic_Health.Name = "Pic_Health";
            this.Pic_Health.Size = new System.Drawing.Size(23, 24);
            this.Pic_Health.TabIndex = 2;
            this.Pic_Health.TabStop = false;
            // 
            // NameTab_Health
            // 
            this.NameTab_Health.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Health.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTab_Health.ForeColor = System.Drawing.Color.Black;
            this.NameTab_Health.Location = new System.Drawing.Point(38, 3);
            this.NameTab_Health.Name = "NameTab_Health";
            this.NameTab_Health.Size = new System.Drawing.Size(147, 22);
            this.NameTab_Health.TabIndex = 1;
            this.NameTab_Health.Text = "Thông tin sức khỏe  >";
            this.NameTab_Health.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_Health.Click += new System.EventHandler(this.NameTab_Health_Click);
            // 
            // Nav_Infor
            // 
            this.Nav_Infor.BackColor = System.Drawing.Color.White;
            this.Nav_Infor.Controls.Add(this.Pic_Infor);
            this.Nav_Infor.Controls.Add(this.NameTab_Infor);
            this.Nav_Infor.Location = new System.Drawing.Point(0, 24);
            this.Nav_Infor.Name = "Nav_Infor";
            this.Nav_Infor.Size = new System.Drawing.Size(211, 30);
            this.Nav_Infor.TabIndex = 0;
            // 
            // Pic_Infor
            // 
            this.Pic_Infor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Infor.BackgroundImage")));
            this.Pic_Infor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_Infor.Image = ((System.Drawing.Image)(resources.GetObject("Pic_Infor.Image")));
            this.Pic_Infor.ImageLocation = "";
            this.Pic_Infor.Location = new System.Drawing.Point(15, 3);
            this.Pic_Infor.Name = "Pic_Infor";
            this.Pic_Infor.Size = new System.Drawing.Size(23, 24);
            this.Pic_Infor.TabIndex = 2;
            this.Pic_Infor.TabStop = false;
            // 
            // NameTab_Infor
            // 
            this.NameTab_Infor.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Infor.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTab_Infor.ForeColor = System.Drawing.Color.Black;
            this.NameTab_Infor.Location = new System.Drawing.Point(37, 3);
            this.NameTab_Infor.Name = "NameTab_Infor";
            this.NameTab_Infor.Size = new System.Drawing.Size(147, 22);
            this.NameTab_Infor.TabIndex = 1;
            this.NameTab_Infor.Text = "Thông tin nhân viên >";
            this.NameTab_Infor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_Infor.Click += new System.EventHandler(this.NameTab_Infor_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Location = new System.Drawing.Point(228, 87);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(912, 630);
            this.mainPanel.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(123)))), ((int)(((byte)(21)))));
            this.label1.Location = new System.Drawing.Point(438, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(362, 54);
            this.label1.TabIndex = 57;
            this.label1.Text = "QUẢN LÝ NHÂN SỰ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Nav_Room
            // 
            this.Nav_Room.BackColor = System.Drawing.Color.White;
            this.Nav_Room.Controls.Add(this.NameTab_Room);
            this.Nav_Room.Controls.Add(this.Pic_Room);
            this.Nav_Room.Location = new System.Drawing.Point(26, 216);
            this.Nav_Room.Name = "Nav_Room";
            this.Nav_Room.Size = new System.Drawing.Size(187, 30);
            this.Nav_Room.TabIndex = 4;
            // 
            // NameTab_Room
            // 
            this.NameTab_Room.BackColor = System.Drawing.Color.Transparent;
            this.NameTab_Room.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTab_Room.ForeColor = System.Drawing.Color.Black;
            this.NameTab_Room.Location = new System.Drawing.Point(39, 4);
            this.NameTab_Room.Name = "NameTab_Room";
            this.NameTab_Room.Size = new System.Drawing.Size(158, 22);
            this.NameTab_Room.TabIndex = 3;
            this.NameTab_Room.Text = "Chi tiết phòng ban  >";
            this.NameTab_Room.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.NameTab_Room.Click += new System.EventHandler(this.NameTab_Room_Click);
            // 
            // Pic_Room
            // 
            this.Pic_Room.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Pic_Room.BackgroundImage")));
            this.Pic_Room.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Pic_Room.Image = ((System.Drawing.Image)(resources.GetObject("Pic_Room.Image")));
            this.Pic_Room.ImageLocation = "";
            this.Pic_Room.Location = new System.Drawing.Point(15, 3);
            this.Pic_Room.Name = "Pic_Room";
            this.Pic_Room.Size = new System.Drawing.Size(23, 24);
            this.Pic_Room.TabIndex = 2;
            this.Pic_Room.TabStop = false;
            // 
            // Tri_Work
            // 
            this.Tri_Work.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.Tri_Work.Location = new System.Drawing.Point(213, 271);
            this.Tri_Work.Name = "Tri_Work";
            this.Tri_Work.Size = new System.Drawing.Size(24, 30);
            this.Tri_Work.TabIndex = 3;
            // 
            // Tri_Room
            // 
            this.Tri_Room.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.Tri_Room.Location = new System.Drawing.Point(213, 216);
            this.Tri_Room.Name = "Tri_Room";
            this.Tri_Room.Size = new System.Drawing.Size(24, 30);
            this.Tri_Room.TabIndex = 2;
            // 
            // Tri_Health
            // 
            this.Tri_Health.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.Tri_Health.Location = new System.Drawing.Point(213, 162);
            this.Tri_Health.Name = "Tri_Health";
            this.Tri_Health.Size = new System.Drawing.Size(24, 30);
            this.Tri_Health.TabIndex = 1;
            // 
            // Tri_Infor
            // 
            this.Tri_Infor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(201)))), ((int)(((byte)(117)))));
            this.Tri_Infor.Location = new System.Drawing.Point(213, 111);
            this.Tri_Infor.Name = "Tri_Infor";
            this.Tri_Infor.Size = new System.Drawing.Size(24, 30);
            this.Tri_Infor.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.signOut_Button});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1184, 24);
            this.menuStrip1.TabIndex = 58;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // signOut_Button
            // 
            this.signOut_Button.Name = "signOut_Button";
            this.signOut_Button.Size = new System.Drawing.Size(65, 20);
            this.signOut_Button.Text = "Sign Out";
            this.signOut_Button.Click += new System.EventHandler(this.signOut_Button_Click);
            // 
            // HRMForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Tri_Work);
            this.Controls.Add(this.Tri_Room);
            this.Controls.Add(this.Nav_Room);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Tri_Health);
            this.Controls.Add(this.Tri_Infor);
            this.Controls.Add(this.navPanel);
            this.Controls.Add(this.mainPanel);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "HRMForm";
            this.Text = "HRMForm";
            this.Load += new System.EventHandler(this.HRMForm_Load);
            this.navPanel.ResumeLayout(false);
            this.Nav_Work.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Work)).EndInit();
            this.Nav_Health.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Health)).EndInit();
            this.Nav_Infor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Infor)).EndInit();
            this.Nav_Room.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Room)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel navPanel;
        private System.Windows.Forms.Panel Nav_Infor;
        private System.Windows.Forms.Label NameTab_Infor;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.PictureBox Pic_Infor;
        private TrianglePanel Tri_Infor;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Panel Nav_Health;
        private System.Windows.Forms.PictureBox Pic_Health;
        private System.Windows.Forms.Label NameTab_Health;
        private TrianglePanel Tri_Health;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel Nav_Room;
        private System.Windows.Forms.PictureBox Pic_Room;
        private System.Windows.Forms.Label NameTab_Room;
        private TrianglePanel Tri_Room;
        private System.Windows.Forms.Panel Nav_Work;
        private System.Windows.Forms.Label NameTab_Work;
        private System.Windows.Forms.PictureBox Pic_Work;
        private TrianglePanel Tri_Work;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem signOut_Button;
    }
}