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
        }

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

            // Ở đây bạn cần đảm bảo trong DocGiaBUS đã có hàm SuadocGia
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
            // Gọi hàm tìm kiếm từ BUS (đảm bảo BUS đã viết hàm này)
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
                dgvPhieuMuon.DataSource = pmBUS.LayPhieuMuonTheoDocGia(maDG);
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
            // 1. Xóa trắng các ô nhập liệu
            XoaForm();

            // 2. Tải lại dữ liệu mới nhất từ Database lên bảng
            try
            {
                dgvDocGia.DataSource = dgBus.LayTatCaDocGia();

                // Thông báo nhẹ để người dùng biết đã làm mới xong (tùy chọn)
                // MessageBox.Show("Đã làm mới danh sách!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới: " + ex.Message);
            }
        }
    }
}
