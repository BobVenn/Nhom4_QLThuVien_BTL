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
    public partial class frmThongKe : Form
    {
        PhieuMuonBUS pmBUS = new PhieuMuonBUS();

        public frmThongKe()
        {
            InitializeComponent();

            // GỌI HÀM LÀM ĐẸP GIAO DIỆN NGAY KHI MỞ FORM
            CaiDatGiaoDien();
        }

        // =========================================================
        // HÀM LÀM ĐẸP GIAO DIỆN CHO FORM THỐNG KÊ
        // =========================================================
        private void CaiDatGiaoDien()
        {
            // 1. Chỉnh Form nền trắng xám hiện đại, font chữ Segoe UI
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            // 2. Làm phẳng và tô màu Nút Thống Kê
            if (btnThongKe != null)
            {
                btnThongKe.FlatStyle = FlatStyle.Flat;
                btnThongKe.FlatAppearance.BorderSize = 0;
                btnThongKe.Cursor = Cursors.Hand;
                btnThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                btnThongKe.ForeColor = Color.White;
                btnThongKe.BackColor = Color.SteelBlue; // Xanh dương cho nút báo cáo/thống kê
            }

            // 3. Phù phép cho DataGridView (Bảng kết quả thống kê)
            if (dgvThongKe != null)
            {
                dgvThongKe.BackgroundColor = Color.White;
                dgvThongKe.BorderStyle = BorderStyle.None;
                dgvThongKe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvThongKe.GridColor = Color.LightGray;

                dgvThongKe.DefaultCellStyle.SelectionBackColor = Color.SeaGreen;
                dgvThongKe.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvThongKe.EnableHeadersVisualStyles = false;
                dgvThongKe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                dgvThongKe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 57, 85); // Xanh đen navy
                dgvThongKe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvThongKe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dgvThongKe.ColumnHeadersHeight = 40;

                dgvThongKe.RowTemplate.Height = 35; // Nới rộng dòng
                dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvThongKe.RowHeadersVisible = false; // Ẩn cột mũi tên
            }

            // 4. Định dạng lại RadioButton (nếu có)
            if (rdbDangMuon != null)
            {
                rdbDangMuon.Cursor = Cursors.Hand;
                rdbDangMuon.ForeColor = Color.FromArgb(41, 57, 85);
                rdbDangMuon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            }
            if (rdbQuaHan != null)
            {
                rdbQuaHan.Cursor = Cursors.Hand;
                rdbQuaHan.ForeColor = Color.IndianRed; // Cho màu đỏ nhẹ để nhấn mạnh "Quá hạn"
                rdbQuaHan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            }
        }
        // =========================================================

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (rdbDangMuon.Checked)
            {
                dgvThongKe.DataSource = pmBUS.ThongKeSachDangMuon();
            }
            else if (rdbQuaHan.Checked)
            {
                dgvThongKe.DataSource = pmBUS.ThongKeSachQuaHan();
            }
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            // Tùy chọn: Tự động chạy thống kê mục đầu tiên ngay khi mở form
            if (rdbDangMuon != null && rdbDangMuon.Checked)
            {
                btnThongKe.PerformClick();
            }
        }
    }
}