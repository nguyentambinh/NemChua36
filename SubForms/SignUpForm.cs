using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
namespace _15NgayCuoiCung.SubForms
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
            txtUser.Focus();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            txtUser.Focus();
        }

        private void controlSignIn_Click(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            this.Hide();
        }

        private void visiblePassTrue_Click(object sender, EventArgs e)
        {
            txtPass.PasswordChar = '\0';
            visiblePassFalse.Visible = true;
            visiblePassTrue.Visible = false;
            txtComfirmPass.PasswordChar = '\0';
        }

        private void visiblePassFalse_Click(object sender, EventArgs e)
        {
            txtPass.PasswordChar = '*';
            visiblePassTrue.Visible = true;
            visiblePassFalse.Visible = false;
            txtComfirmPass.PasswordChar = '*';
        }

        private void btnResister_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtUser.Text.Trim()) || String.IsNullOrWhiteSpace(txtPass.Text.Trim()) || String.IsNullOrWhiteSpace(txtComfirmPass.Text.Trim()) || String.IsNullOrWhiteSpace(txtCodeAuthor.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin các ô");
                return;
            }
            switch (BLL_SIGNUP.resisterCheck(txtUser.Text, txtPass.Text, txtComfirmPass.Text, txtCodeAuthor.Text))
            {
                case 0:
                    MessageBox.Show("Tên đăng nhập đã tồn tại");
                    break;
                case 1:
                    MessageBox.Show("Mật khẩu không khớp");
                    break;
                case 2:
                    MessageBox.Show("Mã phân quyền không tồn tại");
                    break;
                case 3:
                    USERS user = new USERS(txtUser.Text, txtPass.Text, null);
                    BLL_SIGNUP.resister(user, txtCodeAuthor.Text.Trim());
                    MessageBox.Show("Đăng ký thành công! Quay lại trang đăng nhập...");
                    SignInForm signInForm = new SignInForm();
                    signInForm.Show();
                    this.Hide();
                    break;
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
