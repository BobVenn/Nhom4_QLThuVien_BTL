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
        }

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
    }
}
