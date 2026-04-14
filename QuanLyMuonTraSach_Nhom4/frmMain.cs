using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QuanLyMuonTraSach_Nhom4
{
    public partial class frmMain : Form
    {
        // Biến tĩnh để Form Đăng nhập có thể ném dữ liệu vào đây
        public static string UserRole = "";
        public frmMain()
        {
            InitializeComponent();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit(); // Đóng toàn bộ ứng dụng
            }
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin f = new frmLogin();
            f.Show();

            // Đóng Form chính hiện tại
            this.Close();
        }

        private void sáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Xóa những gì đang hiển thị trong Panel (nếu có)
            pnContent.Controls.Clear();
            // Tạo Form Sách
            frmSach f = new frmSach();
            f.QuyenCuaToi = frmMain.UserRole;//phân quyền cho staff
            f.TopLevel = false; // Bắt buộc phải có dòng này để đưa Form vào Panel
            f.Dock = DockStyle.Fill; // Để Form con lấp đầy Panel
            f.FormBorderStyle = FormBorderStyle.None; // Bỏ khung viền Form con cho đẹp

            // Thêm vào Panel và hiển thị
            pnContent.Controls.Add(f);
            f.Show();
        }

        private void độcGiảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1.Xóa các Form hoặc giao diện cũ đang hiện trong Panel để tránh chồng chéo
    pnContent.Controls.Clear();

            // 2. Tạo mới Form Độc giả
            frmDocGia f = new frmDocGia();

            // 3. Cấu hình Quan Trọng để Form con chui vào Panel
            f.TopLevel = false;             
            f.FormBorderStyle = FormBorderStyle.None; // Bỏ khung viền để nó khít với Panel
            f.Dock = DockStyle.Fill;       

            // 4. Thêm Form Độc giả vào Panel và hiển thị
            pnContent.Controls.Add(f);
            f.Show();
        }

        private void pnContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lậpPhiếuMượnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnContent.Controls.Clear();
            frmPhieuMuon f = new frmPhieuMuon();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnContent.Controls.Add(f);
            f.Show();
        }

        private void trảSáchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            pnContent.Controls.Clear();
            frmTraSach f = new frmTraSach();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnContent.Controls.Add(f);
            f.Show();
        }

        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pnContent.Controls.Clear();
            frmThongKe f = new frmThongKe();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnContent.Controls.Add(f);
            f.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Quyền hiện tại: " + UserRole);
        }
    }
}
