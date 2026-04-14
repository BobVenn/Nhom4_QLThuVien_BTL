using QuanLyMuonTraSach_Nhom4.BUS;
using QuanLyMuonTraSach_Nhom4.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMuonTraSach_Nhom4
{
    public partial class frmSach : Form
    {
        // Gọi lớp BUS ra để dùng
        SachBUS sBus = new SachBUS();
        public frmSach()
        {
            InitializeComponent();
        }
        // Tạo một biến để nhận quyền từ Form Main truyền sang
        public string QuyenCuaToi = "";
        private void frmSach_Load(object sender, EventArgs e)
        {
            // Luôn load dữ liệu cho tất cả mọi người xem
            dgvSach.DataSource = sBus.LayTatCaSach();

            // Bắt đầu phân quyền nè
            if (QuyenCuaToi == "Thủ thư" || QuyenCuaToi == "staff")
            {
                // Chỉ khi là Thủ thư thì mới chạy vào đây để KHÓA
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;

                lblThongBao.Text = "Bạn chỉ có quyền xem danh mục sách.";
                lblThongBao.Visible = true; // Hiện thông báo
                lblThongBao.ForeColor = Color.Red;
            }
            else
            {
                // Nếu không phải Thủ thư (tức là Admin) thì MỞ
                btnThem.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;

                lblThongBao.Visible = false; // Ẩn thông báo
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Gọi hàm Tìm kiếm từ BUS và truyền vào chữ bạn gõ trong TextBox
            dgvSach.DataSource = sBus.TimKiem(txtSearch.Text);
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu người dùng nhấn vào một dòng thực sự (không phải tiêu đề cột)
            if (e.RowIndex >= 0)
            {
                // Lấy dòng hiện tại đang được nhấn
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];

                // Đổ dữ liệu từ các cột của bảng vào các ô TextBox bên trái
                // Lưu ý: "MaSach", "TenSach"... phải viết y hệt tên cột trong Database
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtTacGia.Text = row.Cells["TacGia"].Value?.ToString(); // Dấu ? để tránh lỗi nếu tác giả để trống
                txtSoLuong.Text = row.Cells["SoLuongTon"].Value.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Khởi tạo đối tượng DTO và lấy dữ liệu từ các ô TextBox
            SachDTO s = new SachDTO();
            s.MaSach = txtMaSach.Text;
            s.TenSach = txtTenSach.Text;
            s.TacGia = txtTacGia.Text;
            s.SoLuongTon = int.Parse(txtSoLuong.Text); // Đổi từ chữ sang số nguyên
            s.DonGia = decimal.Parse(txtDonGia.Text);     // Đổi từ chữ sang số thập phân

            // 2. Gọi lớp BUS để thêm vào Database
            if (sBus.ThemSach(s))
            {
                MessageBox.Show("Thêm sách mới thành công!");

             // 3. Quan trọng: Thêm xong thì phải load lại bảng để thấy sách mới hiện lên
                dgvSach.DataSource = sBus.LayTatCaSach();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Kiểm tra lại mã sách hoặc kết nối.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SachDTO s = new SachDTO();
            s.MaSach = txtMaSach.Text;
            s.TenSach = txtTenSach.Text;
            s.TacGia = txtTacGia.Text;
            s.SoLuongTon = int.Parse(txtSoLuong.Text);
            s.DonGia = decimal.Parse(txtDonGia.Text);

            if (sBus.SuaSach(s))
            {
                MessageBox.Show("Cập nhật thành công!");
                dgvSach.DataSource = sBus.LayTatCaSach(); // Load lại bảng
            }
            else
            {
                MessageBox.Show("Sửa thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaSach.Text;
            if (MessageBox.Show("Bạn có chắc muốn xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (sBus.XoaSach(ma))
                {
                    MessageBox.Show("Xóa thành công!");
                    dgvSach.DataSource = sBus.LayTatCaSach();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa sạch chữ trong các ô
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTacGia.Clear();
            txtSoLuong.Clear();
            txtDonGia.Clear();

            // Cho phép nhập lại mã sách (nếu trước đó bạn có cho ReadOnly)
            txtMaSach.ReadOnly = false;

            // Đưa con trỏ chuột về ô đầu tiên để sẵn sàng gõ
            txtMaSach.Focus();
        }
        

        
    }
}
