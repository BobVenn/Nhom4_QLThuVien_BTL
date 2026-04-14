using QuanLyMuonTraSach_Nhom4.BUS;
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
    public partial class frmTraSach : Form
    {
        PhieuMuonBUS pmBUS = new PhieuMuonBUS();

        public frmTraSach()
        {
            InitializeComponent();
            dgvChiTietTra.AutoGenerateColumns = false;

            // GỌI HÀM LÀM ĐẸP GIAO DIỆN NGAY KHI MỞ FORM
            CaiDatGiaoDien();
        }

        // =========================================================
        // HÀM LÀM ĐẸP GIAO DIỆN CHO FORM TRẢ SÁCH
        // =========================================================
        private void CaiDatGiaoDien()
        {
            // 1. Chỉnh Form nền trắng xám hiện đại, font chữ Segoe UI
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // 2. Làm phẳng và tô màu các Nút bấm (Button)
            Button[] buttons = { btnTimKiem, btnTinhPhat, btnXacNhanTra };
            foreach (Button btn in buttons)
            {
                if (btn == null) continue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btn.ForeColor = Color.White;
            }

            // Phân loại màu nút
            if (btnTimKiem != null)
            {
                btnTimKiem.BackColor = Color.LightGray;
                btnTimKiem.ForeColor = Color.Black;
            }
            if (btnTinhPhat != null) btnTinhPhat.BackColor = Color.Goldenrod; // Vàng cam cho tính toán
            if (btnXacNhanTra != null) btnXacNhanTra.BackColor = Color.MediumSeaGreen; // Xanh lá mượt mà cho Xác nhận

            // 3. Phù phép cho DataGridView (Bảng sách trả)
            if (dgvChiTietTra != null)
            {
                dgvChiTietTra.BackgroundColor = Color.White;
                dgvChiTietTra.BorderStyle = BorderStyle.None;
                dgvChiTietTra.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvChiTietTra.GridColor = Color.LightGray;

                dgvChiTietTra.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
                dgvChiTietTra.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvChiTietTra.EnableHeadersVisualStyles = false;
                dgvChiTietTra.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvChiTietTra.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 57, 85); // Xanh đen navy
                dgvChiTietTra.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvChiTietTra.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dgvChiTietTra.ColumnHeadersHeight = 40;

                dgvChiTietTra.RowTemplate.Height = 35; // Nới rộng dòng
                dgvChiTietTra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvChiTietTra.RowHeadersVisible = false; // Ẩn cột mũi tên
            }

            // 4. Nhấn mạnh nhãn tính tiền phạt (nếu có)
            if (lblTienPhat != null)
            {
                lblTienPhat.ForeColor = Color.IndianRed; // Chữ đỏ báo lỗi/phạt
                lblTienPhat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }
        }
        // =========================================================

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maPM = txtTimMaPhieu.Text.Trim();
            if (string.IsNullOrEmpty(maPM))
            {
                MessageBox.Show("Vui lòng nhập mã phiếu mượn!");
                return;
            }

            // 1. Lấy thông tin chung
            DataTable dtPhieu = pmBUS.GetThongTinPhieu(maPM);
            if (dtPhieu.Rows.Count > 0)
            {
                // SỬA CHỖ NÀY: Thay "TenDG" bằng "HoTen" cho khớp với SQL của ông
                txtTenDocGia.Text = dtPhieu.Rows[0]["HoTen"].ToString();

                txtNgayMuon.Text = DateTime.Parse(dtPhieu.Rows[0]["NgayMuon"].ToString()).ToShortDateString();
                txtHanTra.Text = DateTime.Parse(dtPhieu.Rows[0]["HanTra"].ToString()).ToShortDateString();

                // 2. Lấy danh sách sách đổ vào DataGridView
                DataTable dtChiTiet = pmBUS.GetChiTietPhieu(maPM);
                dgvChiTietTra.DataSource = dtChiTiet;

                // Mở khóa nút Xác nhận trả sách
                btnXacNhanTra.Enabled = true;
            }
            else
            {
                MessageBox.Show("Không tìm thấy phiếu mượn này!");
                btnXacNhanTra.Enabled = false;
            }
        }

        private void btnTinhPhat_Click(object sender, EventArgs e)
        {
            DateTime hanTra = DateTime.Parse(txtHanTra.Text);
            DateTime ngayTraThucTe = dtpNgayTraThucTe.Value;

            if (ngayTraThucTe > hanTra)
            {
                TimeSpan diff = ngayTraThucTe - hanTra;
                int soNgayTre = diff.Days;
                long tienPhat = soNgayTre * 5000; // Ví dụ 5k một ngày
                lblTienPhat.Text = "Tiền phạt: " + tienPhat.ToString("N0") + " VNĐ (Trễ " + soNgayTre + " ngày)";
            }
            else
            {
                lblTienPhat.Text = "Tiền phạt: 0 VNĐ (Đúng hạn)";
            }
        }

        private void btnXacNhanTra_Click(object sender, EventArgs e)
        {
            try
            {
                string maPM = txtTimMaPhieu.Text.Trim();

                // 1. Duyệt qua bảng để trả lại sách vào kho
                foreach (DataGridViewRow row in dgvChiTietTra.Rows)
                {
                    if (row.Cells[0].Value != null) // Hoặc dùng chỉ số cột nếu sợ sai tên
                    {
                        string maS = row.Cells["colMaSach"].Value.ToString();
                        int sl = Convert.ToInt32(row.Cells["colSoLuong"].Value);

                        // Gọi BUS cập nhật kho (Cần viết thêm hàm UpdateKho riêng hoặc dùng hàm cũ)
                        pmBUS.XacNhanTra(maPM, maS, sl);
                    }
                }

                MessageBox.Show("Xác nhận trả sách thành công!", "Thông báo");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void frmTraSach_Load(object sender, EventArgs e)
        {

        }
    }
}