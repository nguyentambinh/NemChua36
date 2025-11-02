namespace _15NgayCuoiCung.SubForms
{
    partial class SignUpForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUpForm));
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.txtComfirmPass = new System.Windows.Forms.TextBox();
            this.txtCodeAuthor = new System.Windows.Forms.TextBox();
            this.btnResister = new System.Windows.Forms.Button();
            this.visiblePassTrue = new System.Windows.Forms.PictureBox();
            this.visiblePassFalse = new System.Windows.Forms.PictureBox();
            this.btnGoSignUp = new System.Windows.Forms.Label();
            this.controlSignIn = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassTrue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassFalse)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUser
            // 
            this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUser.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUser.Location = new System.Drawing.Point(82, 203);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(269, 23);
            this.txtUser.TabIndex = 8;
            this.txtUser.TextChanged += new System.EventHandler(this.txtUser_TextChanged);
            // 
            // txtPass
            // 
            this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPass.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.Location = new System.Drawing.Point(81, 280);
            this.txtPass.Name = "txtPass";
            this.txtPass.PasswordChar = '*';
            this.txtPass.Size = new System.Drawing.Size(235, 23);
            this.txtPass.TabIndex = 9;
            // 
            // txtComfirmPass
            // 
            this.txtComfirmPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtComfirmPass.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComfirmPass.Location = new System.Drawing.Point(81, 359);
            this.txtComfirmPass.Name = "txtComfirmPass";
            this.txtComfirmPass.PasswordChar = '*';
            this.txtComfirmPass.Size = new System.Drawing.Size(269, 23);
            this.txtComfirmPass.TabIndex = 10;
            // 
            // txtCodeAuthor
            // 
            this.txtCodeAuthor.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCodeAuthor.Font = new System.Drawing.Font("Cascadia Code", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodeAuthor.Location = new System.Drawing.Point(212, 409);
            this.txtCodeAuthor.Name = "txtCodeAuthor";
            this.txtCodeAuthor.PasswordChar = '*';
            this.txtCodeAuthor.Size = new System.Drawing.Size(153, 23);
            this.txtCodeAuthor.TabIndex = 11;
            // 
            // btnResister
            // 
            this.btnResister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnResister.Font = new System.Drawing.Font("Leelawadee UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResister.ForeColor = System.Drawing.Color.White;
            this.btnResister.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnResister.Location = new System.Drawing.Point(135, 464);
            this.btnResister.Name = "btnResister";
            this.btnResister.Size = new System.Drawing.Size(181, 48);
            this.btnResister.TabIndex = 8;
            this.btnResister.Text = "RESISTER";
            this.btnResister.UseVisualStyleBackColor = false;
            this.btnResister.Click += new System.EventHandler(this.btnResister_Click);
            // 
            // visiblePassTrue
            // 
            this.visiblePassTrue.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("visiblePassTrue.BackgroundImage")));
            this.visiblePassTrue.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.visiblePassTrue.Location = new System.Drawing.Point(336, 280);
            this.visiblePassTrue.Name = "visiblePassTrue";
            this.visiblePassTrue.Size = new System.Drawing.Size(35, 23);
            this.visiblePassTrue.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.visiblePassTrue.TabIndex = 8;
            this.visiblePassTrue.TabStop = false;
            this.visiblePassTrue.Click += new System.EventHandler(this.visiblePassTrue_Click);
            // 
            // visiblePassFalse
            // 
            this.visiblePassFalse.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("visiblePassFalse.BackgroundImage")));
            this.visiblePassFalse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.visiblePassFalse.Location = new System.Drawing.Point(336, 280);
            this.visiblePassFalse.Name = "visiblePassFalse";
            this.visiblePassFalse.Size = new System.Drawing.Size(35, 23);
            this.visiblePassFalse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.visiblePassFalse.TabIndex = 11;
            this.visiblePassFalse.TabStop = false;
            this.visiblePassFalse.Click += new System.EventHandler(this.visiblePassFalse_Click);
            // 
            // btnGoSignUp
            // 
            this.btnGoSignUp.AutoSize = true;
            this.btnGoSignUp.BackColor = System.Drawing.Color.Transparent;
            this.btnGoSignUp.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoSignUp.ForeColor = System.Drawing.Color.DarkGray;
            this.btnGoSignUp.Location = new System.Drawing.Point(289, 527);
            this.btnGoSignUp.Name = "btnGoSignUp";
            this.btnGoSignUp.Size = new System.Drawing.Size(136, 21);
            this.btnGoSignUp.TabIndex = 12;
            this.btnGoSignUp.Text = "Have an account?";
            // 
            // controlSignIn
            // 
            this.controlSignIn.AutoSize = true;
            this.controlSignIn.BackColor = System.Drawing.Color.Transparent;
            this.controlSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.controlSignIn.Font = new System.Drawing.Font("Leelawadee UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.controlSignIn.ForeColor = System.Drawing.Color.DodgerBlue;
            this.controlSignIn.Location = new System.Drawing.Point(298, 549);
            this.controlSignIn.Name = "controlSignIn";
            this.controlSignIn.Size = new System.Drawing.Size(116, 20);
            this.controlSignIn.TabIndex = 8;
            this.controlSignIn.Text = "GO TO SIGN IN";
            this.controlSignIn.Click += new System.EventHandler(this.controlSignIn_Click);
            // 
            // SignUpForm
            // 
            this.AcceptButton = this.btnResister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(450, 600);
            this.Controls.Add(this.controlSignIn);
            this.Controls.Add(this.btnGoSignUp);
            this.Controls.Add(this.visiblePassFalse);
            this.Controls.Add(this.visiblePassTrue);
            this.Controls.Add(this.btnResister);
            this.Controls.Add(this.txtCodeAuthor);
            this.Controls.Add(this.txtComfirmPass);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.txtUser);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SignUpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SignUpForm";
            this.Load += new System.EventHandler(this.SignUpForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassTrue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.visiblePassFalse)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.TextBox txtComfirmPass;
        private System.Windows.Forms.TextBox txtCodeAuthor;
        private System.Windows.Forms.Button btnResister;
        private System.Windows.Forms.PictureBox visiblePassTrue;
        private System.Windows.Forms.PictureBox visiblePassFalse;
        private System.Windows.Forms.Label btnGoSignUp;
        private System.Windows.Forms.Label controlSignIn;
    }
}