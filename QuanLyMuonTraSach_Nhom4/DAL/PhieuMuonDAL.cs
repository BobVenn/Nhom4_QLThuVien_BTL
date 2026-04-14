using QuanLyMuonTraSach_Nhom4.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyMuonTraSach_Nhom4.DAL
{
    public class PhieuMuonDAL
    {
        DataConnection dc = new DataConnection();
        
        public bool LapPhieuMuon(PhieuMuonDTO pm, List<ChiTietPhieuMuonDTO> dsChiTiet)
        {
            SqlConnection con = dc.getConnect();
            con.Open();
            // Khởi tạo Transaction
            SqlTransaction trans = con.BeginTransaction();

            try
            {
                // 1. Thêm vào bảng PhieuMuon
                string sqlPM = "INSERT INTO PhieuMuon(MaPhieu, MaDocGia, NgayMuon, HanTra, TrangThai) VALUES(@ma, @dg, @nm, @ht, @tt)";
                SqlCommand cmdPM = new SqlCommand(sqlPM, con, trans);
                cmdPM.Parameters.AddWithValue("@ma", pm.MaPhieu);
                cmdPM.Parameters.AddWithValue("@dg", pm.MaDocGia);
                cmdPM.Parameters.AddWithValue("@nm", pm.NgayMuon);
                cmdPM.Parameters.AddWithValue("@ht", pm.HanTra);
                cmdPM.Parameters.AddWithValue("@tt", pm.TrangThai);
                cmdPM.ExecuteNonQuery();

                // 2. Duyệt danh sách sách mượn để thêm vào CT_PhieuMuon và trừ kho
                foreach (var ct in dsChiTiet)
                {
                    // Thêm chi tiết
                    string sqlCT = "INSERT INTO CT_PhieuMuon VALUES(@mp, @ms, @sl, @gc)";
                    SqlCommand cmdCT = new SqlCommand(sqlCT, con, trans);
                    cmdCT.Parameters.AddWithValue("@mp", ct.MaPhieu);
                    cmdCT.Parameters.AddWithValue("@ms", ct.MaSach);
                    cmdCT.Parameters.AddWithValue("@sl", ct.SoLuong);
                    cmdCT.Parameters.AddWithValue("@gc", ct.GhiChu);
                    cmdCT.ExecuteNonQuery();

                    // Cập nhật giảm số lượng tồn trong bảng Sach
                    string sqlUpdateSach = "UPDATE Sach SET SoLuongTon = SoLuongTon - @sl WHERE MaSach = @ms";
                    SqlCommand cmdUp = new SqlCommand(sqlUpdateSach, con, trans);
                    cmdUp.Parameters.AddWithValue("@sl", ct.SoLuong);
                    cmdUp.Parameters.AddWithValue("@ms", ct.MaSach);
                    cmdUp.ExecuteNonQuery();
                }

                trans.Commit(); // Xác nhận thành công toàn bộ
                con.Close();
                return true;
            }
            catch (Exception)
            {
                trans.Rollback(); // Nếu có lỗi thì hủy bỏ toàn bộ thao tác trên
                con.Close();
                return false;
            }
        }
        public List<PhieuMuonDTO> LayPhieuMuonTheoDocGia(string maDG)
        {
            List<PhieuMuonDTO> ds = new List<PhieuMuonDTO>();
            string sql = "SELECT * FROM PhieuMuon WHERE MaDocGia = @ma";
            SqlConnection con = dc.getConnect();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", maDG);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    PhieuMuonDTO pm = new PhieuMuonDTO();
                    // Đọc mã phiếu
                    pm.MaPhieu = reader.GetString(reader.GetOrdinal("MaPhieu"));

                    // Đọc mã độc giả (Cột này đang bị trống trong ảnh của ông nè)
                    pm.MaDocGia = reader.GetString(reader.GetOrdinal("MaDocGia"));

                    // Đọc ngày mượn
                    pm.NgayMuon = reader.GetDateTime(reader.GetOrdinal("NgayMuon"));

                    // Đọc hạn trả (Nhớ kiểm tra kiểu dữ liệu trong DTO là string hay DateTime)
                    pm.HanTra = reader.GetDateTime(reader.GetOrdinal("HanTra"));

                    // Đọc trạng thái
                    pm.TrangThai = reader.GetString(reader.GetOrdinal("TrangThai"));

                    ds.Add(pm);
                }
                reader.Close();
            }
            catch { return null; }
            finally { con.Close(); }
            return ds;
        }
        public string LayMaPhieuCuoi()
        {
            SqlConnection con = dc.getConnect();
            string sql = "SELECT TOP 1 MaPhieu FROM PhieuMuon ORDER BY MaPhieu DESC";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                return dt.Rows[0][0].ToString(); // Trả về mã dạng "PM005"
            return ""; // Nếu bảng trống thì trả về chuỗi rỗng
        }
        // Hàm 1: Lấy thông tin chung của phiếu mượn
        public DataTable LayThongTinPhieu(string maPM)
        {
            string sql = "SELECT DocGia.HoTen, PhieuMuon.NgayMuon, PhieuMuon.HanTra " +
                             "FROM PhieuMuon JOIN DocGia ON PhieuMuon.MaDocGia = DocGia.MaDocGia " +
                             "WHERE MaPhieu = '" + maPM + "'";
            return dc.GetDataTable(sql);
        }

        // Hàm 2: Lấy danh sách sách trong chi tiết phiếu mượn
        public DataTable LayChiTietPhieu(string maPM)
        {
            // Sửa ChiTietPM -> CT_PhieuMuon
            string sql = "SELECT Sach.MaSach, Sach.TenSach, CT_PhieuMuon.SoLuong " +
                         "FROM CT_PhieuMuon JOIN Sach ON CT_PhieuMuon.MaSach = Sach.MaSach " +
                         "WHERE MaPhieu = '" + maPM + "'";
            return dc.GetDataTable(sql);
        }
        public bool XacNhanTraSach(string maPM, string maSach, int soLuong)
        {
            // 1. Cập nhật trạng thái phiếu mượn thành 'Đã trả'
            string sqlPhieu = "UPDATE PhieuMuon SET TrangThai = N'Đã trả' WHERE MaPhieu = '" + maPM + "'";

            // 2. Cộng lại số lượng sách vào bảng Sach
            string sqlSach = "UPDATE Sach SET SoLuongTon = SoLuongTon + " + soLuong + " WHERE MaSach = '" + maSach + "'";

            // Thực thi (Ông dùng hàm ExecuteNonQuery trong DataConnection mà mình viết lúc nãy)
            return dc.ExecuteNonQuery(sqlPhieu) && dc.ExecuteNonQuery(sqlSach);
        }
        //Thống kê sách đang mượn
        public DataTable ThongKeSachDangMuon()
        {
            string sql = @"SELECT Sach.MaSach, Sach.TenSach, DocGia.HoTen, PhieuMuon.NgayMuon 
                   FROM CT_PhieuMuon 
                   JOIN PhieuMuon ON CT_PhieuMuon.MaPhieu = PhieuMuon.MaPhieu
                   JOIN Sach ON CT_PhieuMuon.MaSach = Sach.MaSach
                   JOIN DocGia ON PhieuMuon.MaDocGia = DocGia.MaDocGia
                   WHERE PhieuMuon.TrangThai = N'Đang mượn'";
            return dc.GetDataTable(sql);
        }
        //Thống kê sách quá hạn
        public DataTable ThongKeSachQuaHan()
        {
            string sql = @"SELECT Sach.MaSach, Sach.TenSach, DocGia.HoTen, PhieuMuon.HanTra
                   FROM CT_PhieuMuon 
                   JOIN PhieuMuon ON CT_PhieuMuon.MaPhieu = PhieuMuon.MaPhieu
                   JOIN Sach ON CT_PhieuMuon.MaSach = Sach.MaSach
                   JOIN DocGia ON PhieuMuon.MaDocGia = DocGia.MaDocGia
                   WHERE PhieuMuon.TrangThai = N'Đang mượn' AND PhieuMuon.HanTra < GETDATE()";
            return dc.GetDataTable(sql);
        }
    }
    
    }