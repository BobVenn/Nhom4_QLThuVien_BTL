using QuanLyMuonTraSach_Nhom4.BUS;
using QuanLyMuonTraSach_Nhom4.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyMuonTraSach_Nhom4
{
   
    public partial class frmPhieuMuon : Form
    {
        DocGiaBUS dgBUS = new DocGiaBUS();
        SachBUS sBUS = new SachBUS();
        PhieuMuonBUS pmBUS = new PhieuMuonBUS();
        public frmPhieuMuon()
        {
            InitializeComponent();
        }
        private void LoadComboBoxData()
        {
            // 1. Đổ dữ liệu Độc Giả
            cboDocGia.DataSource = dgBUS.LayTatCaDocGia(); // Kiểm tra đúng tên hàm trong DocGiaBUS của bạn nhé
            cboDocGia.DisplayMember = "HoTen";   // Hiển thị cột Họ Tên
            cboDocGia.ValueMember = "MaDocGia";  // Giá trị thực tế là Mã

            // 2. Đổ dữ liệu Sách
            cboSach.DataSource = sBUS.LayTatCaSach(); // Kiểm tra đúng tên hàm trong SachBUS
            cboSach.DisplayMember = "TenSach";
            cboSach.ValueMember = "MaSach";

            // 3. Để mặc định không chọn dòng nào lúc mới mở
            cboDocGia.SelectedIndex = -1;
            cboSach.SelectedIndex = -1;
        }

        private void frmPhieuMuon_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();

            // Gọi BUS để lấy mã tự động và hiển thị lên TextBox
            txtMaPhieu.Text = pmBUS.TuDongTaoMa();

            dtpNgayMuon.Value = DateTime.Now;
            dtpHanTra.Value = DateTime.Now.AddDays(7);

            // Trạng thái mặc định
            cboTrangThai.Text = "Đang mượn";
        }

        private void btnThemSach_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn sách chưa
            if (cboSach.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn sách!");
                return;
            }

            string maSach = cboSach.SelectedValue.ToString();
            string tenSach = cboSach.Text;
            int soLuong = (int)nmSoLuong.Value;

            // Duyệt bảng tạm xem sách này đã có chưa
            foreach (DataGridViewRow row in dgvMuonTam.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == maSach)
                {
                    MessageBox.Show("Sách này đã có trong danh sách mượn!");
                    return;
                }
            }

            // Nếu chưa có thì thêm dòng mới
            dgvMuonTam.Rows.Add(maSach, tenSach, soLuong);
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvMuonTam.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvMuonTam.SelectedRows)
                {
                    if (!row.IsNewRow) dgvMuonTam.Rows.Remove(row);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào cơ bản
            if (string.IsNullOrEmpty(txtMaPhieu.Text) || cboDocGia.SelectedIndex == -1 || dgvMuonTam.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin và chọn ít nhất 1 cuốn sách!");
                return;
            }

            // 2. Đóng gói dữ liệu vào PhieuMuonDTO
            PhieuMuonDTO pm = new PhieuMuonDTO();
            pm.MaPhieu = txtMaPhieu.Text;
            pm.MaDocGia = cboDocGia.SelectedValue.ToString();
            pm.NgayMuon = dtpNgayMuon.Value;
            pm.HanTra = dtpHanTra.Value;
            pm.TrangThai = "Đang mượn";

            // 3. Gom danh sách chi tiết từ DataGridView
            List<ChiTietPhieuMuonDTO> dsChiTiet = new List<ChiTietPhieuMuonDTO>();
            foreach (DataGridViewRow row in dgvMuonTam.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    ChiTietPhieuMuonDTO ct = new ChiTietPhieuMuonDTO();
                    ct.MaPhieu = pm.MaPhieu;
                    ct.MaSach = row.Cells[0].Value.ToString();
                    ct.SoLuong = int.Parse(row.Cells[2].Value.ToString());
                    ct.GhiChu = ""; // Để trống hoặc lấy từ một ô textbox khác

                    dsChiTiet.Add(ct);
                }
            }

            // 4. Gọi BUS để thực thi (BUS sẽ gọi sang DAL có chứa Transaction)
            if (pmBUS.ThucHienMuonSach(pm, dsChiTiet))
            {
                MessageBox.Show("Lập phiếu mượn thành công! Số lượng sách trong kho đã được cập nhật.");
                // Xóa trắng form để làm phiếu mới
                txtMaPhieu.Clear();
                dgvMuonTam.Rows.Clear();
            }
            else
            {
                MessageBox.Show("Lỗi: Không thể lập phiếu. Có thể do trùng mã hoặc lỗi hệ thống!");
            }
            if (pmBUS.ThucHienMuonSach(pm, dsChiTiet))
            {
                MessageBox.Show("Thành công!");
                txtMaPhieu.Text = pmBUS.TuDongTaoMa(); // Tự nhảy mã mới cho phiếu tiếp theo
                dgvMuonTam.Rows.Clear();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMaPhieu.Clear();
            cboDocGia.SelectedIndex = -1;
            cboSach.SelectedIndex = -1;
            nmSoLuong.Value = 1;
            dgvMuonTam.Rows.Clear();
        }
    }
}
