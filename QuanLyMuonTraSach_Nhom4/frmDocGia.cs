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
    public partial class frmDocGia : Form
    {
        DocGiaBUS dgBus = new DocGiaBUS();
        public frmDocGia()
        {
            InitializeComponent();

            // GỌI HÀM LÀM ĐẸP GIAO DIỆN NGAY KHI KHỞI TẠO FORM
            CaiDatGiaoDien();
        }

        // =========================================================
        // HÀM MỚI THÊM: CHUYÊN DÙNG ĐỂ TRANG TRÍ GIAO DIỆN BẰNG CODE
        // =========================================================
        private void CaiDatGiaoDien()
        {
            // 1. Chỉnh Form nền trắng xám hiện đại, font chữ Segoe UI
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // 2. Làm phẳng và tô màu các Nút bấm (Button)
            Button[] buttons = { btnThem, btnSua, btnXoa, btnLamMoi, btnTimKiem };
            foreach (Button btn in buttons)
            {
                if (btn == null) continue; // Tránh lỗi nếu nút chưa được kéo vào
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0; // Bỏ viền
                btn.Cursor = Cursors.Hand; // Hiện bàn tay khi di chuột
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold); // Chữ in đậm
                btn.ForeColor = Color.White; // Chữ màu trắng
            }

            // Set màu riêng cho từng nút cho giống phong cách hiện đại
            if (btnThem != null) btnThem.BackColor = Color.MediumSeaGreen; // Xanh lá
            if (btnSua != null) btnSua.BackColor = Color.SteelBlue; // Xanh dương
            if (btnXoa != null) btnXoa.BackColor = Color.IndianRed; // Đỏ
            if (btnLamMoi != null)
            {
                btnLamMoi.BackColor = Color.LightGray; // Xám nhạt
                btnLamMoi.ForeColor = Color.Black; // Chữ đen
            }
            if (btnTimKiem != null)
            {
                btnTimKiem.BackColor = Color.LightGray;
                btnTimKiem.ForeColor = Color.Black;
            }

            // 3. Phù phép cho DataGridView (Bảng dữ liệu)
            DataGridView[] dgvs = { dgvDocGia, dgvPhieuMuon };
            foreach (DataGridView dgv in dgvs)
            {
                if (dgv == null) continue;

                dgv.BackgroundColor = Color.White;
                dgv.BorderStyle = BorderStyle.None;

                // Chỉ kẻ đường ngang mỏng giữa các hàng
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgv.GridColor = Color.LightGray;

                // Màu khi bôi đen 1 dòng
                dgv.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;

                // Căn chỉnh hàng Tiêu đề (Header)
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 57, 85); // Xanh đen
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dgv.ColumnHeadersHeight = 40;

                // Căn chỉnh các Dòng (Rows)
                dgv.RowTemplate.Height = 35; // Nới rộng chiều cao dòng cho thoáng
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Click 1 ô là chọn cả dòng
                dgv.RowHeadersVisible = false; // Ẩn cái cột mũi tên thừa thãi bên trái
            }
        }
        // =========================================================

        private void frmDocGia_Load(object sender, EventArgs e)
        {
            dgvDocGia.DataSource = dgBus.LayTatCaDocGia();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Gom dữ liệu từ các TextBox vào DTO
            DocGiaDTO dg = new DocGiaDTO();
            dg.MaDocGia = txtMaDG.Text;
            dg.HoTen = txtHoTen.Text;
            dg.DiaChi = txtDiaChi.Text;
            dg.SDT = txtSDT.Text;

            // Gọi BUS để xử lý
            if (dgBus.ThemDocGia(dg))
            {
                MessageBox.Show("Thêm độc giả thành công!");
                dgvDocGia.DataSource = dgBus.LayTatCaDocGia(); // Load lại bảng
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Vui lòng kiểm tra lại mã.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DocGiaDTO dg = new DocGiaDTO();
            dg.MaDocGia = txtMaDG.Text;
            dg.HoTen = txtHoTen.Text;
            dg.DiaChi = txtDiaChi.Text;
            dg.SDT = txtSDT.Text;

            if (dgBus.SuaDocGia(dg))
            {
                MessageBox.Show("Cập nhật thông tin thành công!");
                dgvDocGia.DataSource = dgBus.LayTatCaDocGia();
            }
            else
            {
                MessageBox.Show("Sửa thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaDG.Text;
            if (MessageBox.Show("Bạn có chắc muốn xóa độc giả này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (dgBus.XoaDocGia(ma))
                {
                    MessageBox.Show("Xóa thành công!");
                    dgvDocGia.DataSource = dgBus.LayTatCaDocGia();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text;
            dgvDocGia.DataSource = dgBus.TimKiemDocGia(keyword);
        }

        private void dgvDocGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDocGia.Rows[e.RowIndex];
                txtMaDG.Text = row.Cells["MaDocGia"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtSDT.Text = row.Cells["SDT"].Value.ToString();

                string maDG = txtMaDG.Text; // Lấy mã độc giả vừa chọn
                PhieuMuonBUS pmBUS = new PhieuMuonBUS();

                // Kiểm tra xem dgvPhieuMuon có tồn tại trên form không trước khi gán
                if (dgvPhieuMuon != null)
                {
                    dgvPhieuMuon.DataSource = pmBUS.LayPhieuMuonTheoDocGia(maDG);
                }
            }
        }

        private void XoaForm()
        {
            txtMaDG.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtTimKiem.Clear();
            txtMaDG.Focus(); // Đưa con trỏ chuột về ô Mã độc giả
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaForm();

            try
            {
                dgvDocGia.DataSource = dgBus.LayTatCaDocGia();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới: " + ex.Message);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}