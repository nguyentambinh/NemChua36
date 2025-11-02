using System;
using System.Windows.Forms;
using BLL;
using DTO;
namespace _15NgayCuoiCung.SubForms
{
    public partial class SignInForm : Form
    {
        public SignInForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;


        }

        private void controlSignUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
            this.Hide();
        }

        private void visiblePassFalse_Click(object sender, EventArgs e)
        {
            txtPass.PasswordChar = '*';
            visiblePassTrue.Visible = true; visiblePassFalse.Visible = false;
        }

        private void visiblePassTrue_Click(object sender, EventArgs e)
        {
            txtPass.PasswordChar = '\0';
            visiblePassFalse.Visible = true;
            visiblePassTrue.Visible = false;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            USERS user = new USERS(txtUser.Text, txtPass.Text, null);
            if (String.IsNullOrWhiteSpace(txtUser.Text.Trim()) || String.IsNullOrWhiteSpace(txtPass.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu");
                return;
            }
            switch (BLL_SIGNIN.loginCheck(user))
            {
                case 0:
                    MessageBox.Show("Tên đăng nhập không tồn tại");
                    break;
                case 1:
                    MessageBox.Show("Mật khẩu không đúng");
                    break;
                case 2:
                    this.Hide();
                    showCard showCard = new showCard(user);
                    showCard.Show();
                    break;
            }
        }
    }
}
