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

        // Tạo một biến để nhận quyền từ Form Main truyền sang
        public string QuyenCuaToi = "";

        public frmSach()
        {
            InitializeComponent();

            // GỌI HÀM LÀM ĐẸP GIAO DIỆN NGAY KHI MỞ FORM
            CaiDatGiaoDien();
        }

        // =========================================================
        // HÀM LÀM ĐẸP GIAO DIỆN CHO FORM SÁCH
        // =========================================================
        private void CaiDatGiaoDien()
        {
            // 1. Chỉnh Form nền trắng xám hiện đại, font chữ Segoe UI
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // 2. Làm phẳng và tô màu các Nút bấm (Button)
            Button[] buttons = { btnThem, btnSua, btnXoa, btnLamMoi, btnSearch };
            foreach (Button btn in buttons)
            {
                if (btn == null) continue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.ForeColor = Color.White;
            }

            // Set màu riêng cho từng nút
            if (btnThem != null) btnThem.BackColor = Color.MediumSeaGreen; // Xanh lá
            if (btnSua != null) btnSua.BackColor = Color.SteelBlue; // Xanh dương
            if (btnXoa != null) btnXoa.BackColor = Color.IndianRed; // Đỏ

            if (btnLamMoi != null)
            {
                btnLamMoi.BackColor = Color.LightGray;
                btnLamMoi.ForeColor = Color.Black;
            }
            if (btnSearch != null)
            {
                btnSearch.BackColor = Color.LightGray;
                btnSearch.ForeColor = Color.Black;
            }

            // 3. Phù phép cho DataGridView (Bảng danh sách sách)
            if (dgvSach != null)
            {
                dgvSach.BackgroundColor = Color.White;
                dgvSach.BorderStyle = BorderStyle.None;
                dgvSach.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvSach.GridColor = Color.LightGray;

                dgvSach.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
                dgvSach.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvSach.EnableHeadersVisualStyles = false;
                dgvSach.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvSach.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 57, 85); // Xanh đen navy
                dgvSach.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvSach.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dgvSach.ColumnHeadersHeight = 40;

                dgvSach.RowTemplate.Height = 35; // Nới rộng dòng cho dễ nhìn
                dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSach.RowHeadersVisible = false; // Ẩn cột mũi tên ngoài cùng
            }
        }
        // =========================================================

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

                // Tút tát lại cái Label thông báo cho hiện đại hơn
                lblThongBao.Text = "Bạn chỉ có quyền xem danh mục sách.";
                lblThongBao.Visible = true;
                lblThongBao.ForeColor = Color.IndianRed; // Dùng màu đỏ IndianRed cho đỡ chói
                lblThongBao.Font = new Font("Segoe UI", 10F, FontStyle.Italic | FontStyle.Bold);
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
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtTacGia.Text = row.Cells["TacGia"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuongTon"].Value.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Khởi tạo đối tượng DTO và lấy dữ liệu từ các ô TextBox
                SachDTO s = new SachDTO();
                s.MaSach = txtMaSach.Text;
                s.TenSach = txtTenSach.Text;
                s.TacGia = txtTacGia.Text;
                s.SoLuongTon = int.Parse(txtSoLuong.Text);
                s.DonGia = decimal.Parse(txtDonGia.Text);

                // 2. Gọi lớp BUS để thêm vào Database
                if (sBus.ThemSach(s))
                {
                    MessageBox.Show("Thêm sách mới thành công!");
                    dgvSach.DataSource = sBus.LayTatCaSach();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại! Kiểm tra lại mã sách hoặc kết nối.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho Số lượng và Đơn giá!\nLỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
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
                    dgvSach.DataSource = sBus.LayTatCaSach();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho Số lượng và Đơn giá!\nLỗi: " + ex.Message);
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