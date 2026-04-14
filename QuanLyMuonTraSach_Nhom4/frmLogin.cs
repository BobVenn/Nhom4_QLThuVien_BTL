using System;
using System.Windows.Forms;
using QuanLyMuonTraSach_Nhom4.BUS; 
using QuanLyMuonTraSach_Nhom4.DTO;
namespace QuanLyMuonTraSach_Nhom4
{
    public partial class frmLogin : Form
    {
        UserBUS userBus = new UserBUS();
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ giao diện
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            // 2. Gọi lớp BUS kiểm tra (Nó sẽ tự gọi xuống DAL và Database)
            UserDTO account = userBus.CheckLogin(user, pass);

            if (account != null)
            {
                frmMain.UserRole = account.Role;
                MessageBox.Show("Đăng nhập thành công! Chào " + account.FullName, "Thông báo");
                frmMain f = new frmMain();
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes) Application.Exit();
        }

        private void lnkQuenMatKhau_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Vui lòng liên hệ Quản trị viên (Admin) hoặc Thủ thư để được cấp lại mật khẩu hệ thống!", "Hỗ trợ tài khoản");
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }
    } 
    
}
