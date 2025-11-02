using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using _15NgayCuoiCung.HRMForm;
using _15NgayCuoiCung.Custom;
using DTO;

namespace _15NgayCuoiCung.SubForms
{
    public partial class HRMForm : Form
    {
        USERS users;
        ACTIVITILOG acLog = new ACTIVITILOG();
        public HRMForm(USERS users)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.users = users;
            acLog.PerformedBy = users.USERNAME;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
        private void HideTri()
        {
            Tri_Infor.Visible = false;
            Tri_Health.Visible = false;
            Tri_Room.Visible = false;
            Tri_Work.Visible = false;
        }
        private void HRMForm_Load(object sender, EventArgs e)
        {
            HideTri();
            
        }
        private void setDefaultTab(String nameTab)
        {
            if(nameTab != "infor")
            {
                Pic_Infor.BackgroundImage = Image.FromFile("picture/Infor0.png");
                NameTab_Infor.ForeColor = Color.Black;
                Nav_Infor.BackColor = Color.White;
                Tri_Infor.Visible = false;
            }
            if(nameTab != "health")
            {
                Pic_Health.BackgroundImage = Image.FromFile("picture/Health0.png");
                NameTab_Health.ForeColor = Color.Black;
                Nav_Health.BackColor = Color.White;
                Tri_Health.Visible = false;
            }
            if(nameTab != "room")
            {
                Pic_Room.BackgroundImage = Image.FromFile("picture/Room0.png");
                NameTab_Room.ForeColor = Color.Black;
                Nav_Room.BackColor = Color.White;
                Tri_Room.Visible = false;
            }
            
            if (nameTab != "work")
            {
                Pic_Work.BackgroundImage = Image.FromFile("picture/Work0.png");
                NameTab_Work.ForeColor = Color.Black;
                Nav_Work.BackColor = Color.White;
                Tri_Work.Visible = false;
            }
        }
        public void visibleTab_Health(String manv)
        {
            Pic_Health.BackgroundImage = Image.FromFile("picture/Health1.png");
            NameTab_Health.ForeColor = Color.White;
            Nav_Health.BackColor = Color.FromArgb(0, 201, 117);
            Tri_Health.Visible = true;
            mainPanel.Controls.Clear();
            HRM_Health health = new HRM_Health(manv, acLog);
            health.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(health);
            setDefaultTab("health");
        }
        private void NameTab_Infor_Click(object sender, EventArgs e)
        {

            Pic_Infor.BackgroundImage = Image.FromFile("picture/Infor1.png");
            NameTab_Infor.ForeColor = Color.White;
            Nav_Infor.BackColor = Color.FromArgb(0, 201, 117);
            Tri_Infor.Visible = true;
            mainPanel.Controls.Clear();
            HRM_Infor infor = new HRM_Infor(this, acLog);
            infor.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(infor);
            setDefaultTab("infor");
        }
        
        public void NameTab_Health_Click(object sender, EventArgs e)
        {
            visibleTab_Health("");
        }
        private void NameTab_Room_Click(object sender, EventArgs e)
        {
            Pic_Room.BackgroundImage = Image.FromFile("picture/Room1.png");
            NameTab_Room.ForeColor = Color.White;
            Nav_Room.BackColor = Color.FromArgb(0, 201, 117);
            Tri_Room.Visible = true;
            mainPanel.Controls.Clear();
            HRM_Room room = new HRM_Room(acLog);
            room.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(room);
            setDefaultTab("room");
        }
        private void NameTab_Work_Click(object sender, EventArgs e)
        {
            Pic_Work.BackgroundImage = Image.FromFile("picture/Work1.png");
            NameTab_Work.ForeColor = Color.White;
            Nav_Work.BackColor = Color.FromArgb(0, 201, 117);
            Tri_Work.Visible = true;
            mainPanel.Controls.Clear();
            HRM_Work work = new HRM_Work(acLog);
            work.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(work);
            setDefaultTab("work");
        }

        private void signOut_Button_Click(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            this.Hide();
        }
    }
}
