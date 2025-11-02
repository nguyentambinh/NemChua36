using System;
using System.Drawing;
using System.Windows.Forms;
using _15NgayCuoiCung.PJMFORM;
using _15NgayCuoiCung.Custom;
using DTO;

namespace _15NgayCuoiCung.SubForms
{
    public partial class PJMForm : Form
    {
        DuAnModel duAnModel = new DuAnModel();
        ACTIVITILOG log = new ACTIVITILOG();
        public PJMForm(USERS uSERS)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            timerDisplay.Interval = 1000;
            timerDisplay.Tick += timerDisplay_Tick;
            timerDisplay.Start();
            log.PerformedBy = uSERS.USERNAME;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
        public void setUnChoose(string unChoose)
        {
            if (unChoose != "DuAn")
            {
                NameTab_DuAn.ForeColor = Color.LightGray;
                Pic_DuAn.BackgroundImage = Image.FromFile("picture/Pic_DuAn0.png");
            }
            if (unChoose != "AddDuAn")
            {
                NameTab_AddDuAn.ForeColor = Color.LightGray;
                Pic_AddDuAn.BackgroundImage = Image.FromFile("picture/AddDuAn0.png");
            }
            if (unChoose != "AddNV")
            {
                NameTab_AddNV.ForeColor = Color.LightGray;
                Pic_AddNV.BackgroundImage = Image.FromFile("picture/Pic_NV0.png");
            }
        }
        private void NameTab_DuAn_Click(object sender, EventArgs e)
        {
            NameTab_DuAn.ForeColor = Color.FromArgb(170, 69, 3);
            Pic_DuAn.BackgroundImage = Image.FromFile("picture/Pic_DuAn1.png");
            UC_PJM_Proj ucPJM_Proj = new UC_PJM_Proj(this, log);
            ucPJM_Proj.Dock = DockStyle.Fill;
            setUnChoose("DuAn");
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(ucPJM_Proj);
        }

        private void timerDisplay_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string timeString = $"Xin chào Sếp! Bây giờ là {now:HH:mm:ss} - {now:dd/MM/yyyy}";
            TimeDisplay.Text = timeString;
        }

        private void NameTab_AddDuAn_Click(object sender, EventArgs e)
        {
            NameTab_AddDuAn.ForeColor = Color.FromArgb(170, 69, 3);
            Pic_AddDuAn.BackgroundImage = Image.FromFile("picture/AddDuAn1.png");
            setUnChoose("AddDuAn");
            UC_PJM_Add uC_PJM_Add = new UC_PJM_Add(this, log);
            uC_PJM_Add.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(uC_PJM_Add);
        }
        public void addNV()
        {
            NameTab_AddNV.ForeColor = Color.FromArgb(170, 69, 3);
            Pic_AddNV.BackgroundImage = Image.FromFile("picture/Pic_NV1.png");
            setUnChoose("AddNV");
            UC_PJM_EMP uC_PJM_EMP = new UC_PJM_EMP(this, duAnModel, log);
            uC_PJM_EMP.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(uC_PJM_EMP);
        }
        private void NameTab_AddNV_Click(object sender, EventArgs e)
        {
            addNV();
        }

        private void menuIcon_Click(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            this.Hide();
        }
    }
}
