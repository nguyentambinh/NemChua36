namespace _15NgayCuoiCung.SubForms
{
    partial class SignInForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignInForm));
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGoSignUp = new System.Windows.Forms.Label();
            this.controlSignUp = new System.Windows.Forms.Label();
            this.visiblePassTrue = new System.Windows.Forms.PictureBox();
            this.visiblePassFalse = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassTrue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassFalse)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUser
            // 
            this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUser.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUser.Location = new System.Drawing.Point(82, 224);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(276, 23);
            this.txtUser.TabIndex = 0;
            // 
            // txtPass
            // 
            this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPass.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.Location = new System.Drawing.Point(81, 326);
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '*';
            this.txtPass.Size = new System.Drawing.Size(247, 23);
            this.txtPass.TabIndex = 1;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnLogin.Font = new System.Drawing.Font("Leelawadee UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Image = ((System.Drawing.Image)(resources.GetObject("btnLogin.Image")));
            this.btnLogin.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnLogin.Location = new System.Drawing.Point(132, 398);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(181, 48);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnGoSignUp
            // 
            this.btnGoSignUp.AutoSize = true;
            this.btnGoSignUp.BackColor = System.Drawing.Color.Transparent;
            this.btnGoSignUp.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoSignUp.ForeColor = System.Drawing.Color.DarkGray;
            this.btnGoSignUp.Location = new System.Drawing.Point(227, 485);
            this.btnGoSignUp.Name = "btnGoSignUp";
            this.btnGoSignUp.Size = new System.Drawing.Size(176, 21);
            this.btnGoSignUp.TabIndex = 3;
            this.btnGoSignUp.Text = "Don\'t have an account?";
            // 
            // controlSignUp
            // 
            this.controlSignUp.AutoSize = true;
            this.controlSignUp.BackColor = System.Drawing.Color.Transparent;
            this.controlSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.controlSignUp.Font = new System.Drawing.Font("Leelawadee UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.controlSignUp.ForeColor = System.Drawing.Color.Red;
            this.controlSignUp.Location = new System.Drawing.Point(243, 507);
            this.controlSignUp.Name = "controlSignUp";
            this.controlSignUp.Size = new System.Drawing.Size(142, 25);
            this.controlSignUp.TabIndex = 4;
            this.controlSignUp.Text = "SIGN UP NOW";
            this.controlSignUp.Click += new System.EventHandler(this.controlSignUp_Click);
            // 
            // visiblePassTrue
            // 
            this.visiblePassTrue.Image = ((System.Drawing.Image)(resources.GetObject("visiblePassTrue.Image")));
            this.visiblePassTrue.Location = new System.Drawing.Point(334, 327);
            this.visiblePassTrue.Name = "visiblePassTrue";
            this.visiblePassTrue.Size = new System.Drawing.Size(35, 23);
            this.visiblePassTrue.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.visiblePassTrue.TabIndex = 6;
            this.visiblePassTrue.TabStop = false;
            this.visiblePassTrue.Click += new System.EventHandler(this.visiblePassTrue_Click);
            // 
            // visiblePassFalse
            // 
            this.visiblePassFalse.Image = ((System.Drawing.Image)(resources.GetObject("visiblePassFalse.Image")));
            this.visiblePassFalse.Location = new System.Drawing.Point(334, 327);
            this.visiblePassFalse.Name = "visiblePassFalse";
            this.visiblePassFalse.Size = new System.Drawing.Size(35, 23);
            this.visiblePassFalse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.visiblePassFalse.TabIndex = 7;
            this.visiblePassFalse.TabStop = false;
            this.visiblePassFalse.Click += new System.EventHandler(this.visiblePassFalse_Click);
            // 
            // SignInForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(450, 600);
            this.Controls.Add(this.visiblePassTrue);
            this.Controls.Add(this.controlSignUp);
            this.Controls.Add(this.btnGoSignUp);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.visiblePassFalse);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SignInForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống ERP";
            this.Load += new System.EventHandler(this.SignInForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassTrue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassFalse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label btnGoSignUp;
        private System.Windows.Forms.Label controlSignUp;
        private System.Windows.Forms.PictureBox visiblePassTrue;
        private System.Windows.Forms.PictureBox visiblePassFalse;
    }
}