using QuanLyMuonTraSach_Nhom4.DAL;
using QuanLyMuonTraSach_Nhom4.DTO;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyMuonTraSach_Nhom4.BUS
{
    public class PhieuMuonBUS
    {
        
        PhieuMuonDAL dal = new PhieuMuonDAL();

        public bool ThucHienMuonSach(PhieuMuonDTO pm, List<ChiTietPhieuMuonDTO> ds)
        {
            // Kiểm tra nếu không có sách nào được chọn thì không cho mượn
            if (ds.Count == 0) return false;

            return dal.LapPhieuMuon(pm, ds);
        }
        public string TuDongTaoMa()
        {
            string maCuoi = dal.LayMaPhieuCuoi(); // Gọi hàm ở lớp DAL
            if (string.IsNullOrEmpty(maCuoi))
            {
                return "PM001"; // Nếu chưa có phiếu nào, bắt đầu từ 001
            }

            // Giả sử mã là PM005 -> lấy số 5 ra
            int so = int.Parse(maCuoi.Substring(2));
            so++; // Tăng lên thành 6

            // Trả về định dạng PM + 3 số (ví dụ PM006)
            return "PM" + so.ToString("D3");
        }
        public DataTable GetThongTinPhieu(string maPM)
        {
            return dal.LayThongTinPhieu(maPM);
        }

        public DataTable GetChiTietPhieu(string maPM)
        {
            return dal.LayChiTietPhieu(maPM);
        }
        public bool XacNhanTra(string maPM, string maSach, int soLuong)
        {
            // Gọi sang hàm XacNhanTraSach mà ông vừa viết ở DAL
            return dal.XacNhanTraSach(maPM, maSach, soLuong);
        }
        // Hàm lấy danh sách sách đang mượn
        public DataTable ThongKeSachDangMuon()
        {
            return dal.ThongKeSachDangMuon(); // Gọi xuống DAL để lấy dữ liệu
        }

        // Hàm lấy danh sách sách quá hạn
        public DataTable ThongKeSachQuaHan()
        {
            return dal.ThongKeSachQuaHan(); // Gọi xuống DAL để lấy dữ liệu
        }
        public List<PhieuMuonDTO> LayPhieuMuonTheoDocGia(string maDG)
        {
            // Gọi sang DAL, không cần SqlConnection ở đây
            return dal.LayPhieuMuonTheoDocGia(maDG);
        }
    }
}