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
        }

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
