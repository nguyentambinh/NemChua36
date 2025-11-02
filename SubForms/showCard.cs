using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _15NgayCuoiCung.AuthorCard;
using DTO;

namespace _15NgayCuoiCung.SubForms
{
    public partial class showCard : Form
    {
        public showCard(USERS user)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;    
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;                             
            this.BackColor = Color.White;
            this.Size = new Size(800, 500);
            showCard_Control(user);
            GraphicsPath path = new GraphicsPath();
            int radius = 60; // Độ bo góc

            path.AddArc(0, 0, radius, radius, 180, 90); // Top-Left
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90); // Top-Right
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90); // Bottom-Right
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90); // Bottom-Left
            path.CloseAllFigures();

            this.Region = new Region(path);

        }
        private void showCard_Control(USERS users)
        {
            String formName = "";
            if (users.AUTHOR == "AD")
            {
                this.Controls.Clear();
                AD aD = new AD();
                aD.Dock = DockStyle.Fill;
                this.Controls.Add(aD);
                formName = "AD";
            }
            else if (users.AUTHOR == "HR")
            {
                this.Controls.Clear();
                HR hr = new HR();
                hr.Dock = DockStyle.Fill;
                this.Controls.Add(hr);
                formName = "HRM";
            }
            else if (users.AUTHOR == "RM")
            {
                this.Controls.Clear();
                RM rm = new RM();
                rm.Dock = DockStyle.Fill;
                this.Controls.Add(rm);
                formName = "RM";
            }
            else if (users.AUTHOR == "PM")
            {
                this.Controls.Clear();
                PM pm = new PM();
                pm.Dock = DockStyle.Fill;
                this.Controls.Add(pm);
                formName = "PM";
            }
            else this.BackColor = Color.White;
            Timer timer = new Timer();
            timer.Interval = 2000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                this.Hide();
                if(formName == "AD")
                {
                    new MainForm(users).Show();
                }
                else if(formName == "HRM")
                {
                    new HRMForm(users).Show();
                }
                else if (formName == "RM")
                {
                    new RVMForm(users).Show();
                }
                else if (formName == "PM")
                {
                    new PJMForm(users).Show();
                }
            };
            timer.Start();
        }
        private void showCard_Load(object sender, EventArgs e)
        {
            
        }
    }
}
