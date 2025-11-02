using System;
using System.Drawing;
using System.Windows.Forms;
using _15NgayCuoiCung.RVMFORM;
using _15NgayCuoiCung.Custom;
using DTO;

namespace _15NgayCuoiCung.SubForms
{
    public partial class RVMForm : Form
    {
        ACTIVITILOG log = new ACTIVITILOG();
        public RVMForm(USERS uSERS)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            log.PerformedBy = uSERS.USERNAME;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
        private void setUnchooseTab(String nameTab)
        {
            if (nameTab != "dtda")
            {
                Pic_Dtda.BackgroundImage = Image.FromFile("picture/dtda0.png");
                Nav_Dtda.BackColor = Color.FromArgb(148, 8, 58);
                NameTab_Dtda.ForeColor = Color.White;
            }
            if (nameTab != "dtdv")
            {
                Pic_Dtdv.BackgroundImage = Image.FromFile("picture/dtdv0.png");
                Nav_Dtdv.BackColor = Color.FromArgb(148, 8, 58);
                NameTab_Dtdv.ForeColor = Color.White;
            }
        }
        private void NameTab_Dtda_Click(object sender, EventArgs e)
        {
            Pic_Dtda.BackgroundImage = Image.FromFile("picture/dtda1.png");
            Nav_Dtda.BackColor = Color.White;
            NameTab_Dtda.ForeColor = Color.FromArgb(148, 8, 58);
            setUnchooseTab("dtda");
            UC_RVM_Proj uC_RVM_Proj = new UC_RVM_Proj(log);
            uC_RVM_Proj.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(uC_RVM_Proj);
        }

        private void NameTab_Dtdv_Click(object sender, EventArgs e)
        {
            Pic_Dtdv.BackgroundImage = Image.FromFile("picture/dtdv1.png");
            Nav_Dtdv.BackColor = Color.White;
            NameTab_Dtdv.ForeColor = Color.FromArgb(148, 8, 58);
            setUnchooseTab("dtdv");
            UC_RVM_Serv uC_RVM_Serv = new UC_RVM_Serv(log);
            uC_RVM_Serv.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(uC_RVM_Serv);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            this.Close();
        }
    }
}
