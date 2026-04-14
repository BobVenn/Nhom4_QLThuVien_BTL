using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyMuonTraSach_Nhom4.DTO; // Gọi lớp DTO để dùng

namespace QuanLyMuonTraSach_Nhom4.DAL
{
    public class SachDAL
    {
        DataConnection dc = new DataConnection();

        // 1. Lấy toàn bộ danh sách sách (Dùng SqlDataReader)
        public List<SachDTO> GetAllSach()
        {
            List<SachDTO> list = new List<SachDTO>();
            SqlConnection con = dc.getConnect();
            string sql = "SELECT * FROM Sach";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SachDTO s = new SachDTO();
                    s.MaSach = reader.GetString(reader.GetOrdinal("MaSach"));
                    s.TenSach = reader.GetString(reader.GetOrdinal("TenSach"));
                    if (!reader.IsDBNull(reader.GetOrdinal("TacGia")))
                        s.TacGia = reader.GetString(reader.GetOrdinal("TacGia"));
                    s.SoLuongTon = reader.GetInt32(reader.GetOrdinal("SoLuongTon"));
                    s.DonGia = reader.GetDecimal(reader.GetOrdinal("DonGia"));
                    list.Add(s);
                }
                con.Close();
            }
            catch (Exception) { return null; }
            return list;
        }

        // 2. Thêm sách mới (Dùng ExecuteNonQuery)
        public bool InsertSach(SachDTO s)
        {
            SqlConnection con = dc.getConnect();
            string sql = "INSERT INTO Sach VALUES(@ma, @ten, @tg, @sl, @gia)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", s.MaSach);
            cmd.Parameters.AddWithValue("@ten", s.TenSach);
            cmd.Parameters.AddWithValue("@tg", s.TacGia);
            cmd.Parameters.AddWithValue("@sl", s.SoLuongTon);
            cmd.Parameters.AddWithValue("@gia", s.DonGia);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (Exception) { return false; }
        }

        // 3. Tìm kiếm sách (Sử dụng Stored Procedure sp_TimKiemSach bạn đã tạo)
        public List<SachDTO> SearchSach(string keyword)
        {
            List<SachDTO> list = new List<SachDTO>();
            SqlConnection con = dc.getConnect();
            SqlCommand cmd = new SqlCommand("sp_TimKiemSach", con);
            cmd.CommandType = CommandType.StoredProcedure; // Khai báo dùng SP
            cmd.Parameters.AddWithValue("@Keyword", keyword);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SachDTO s = new SachDTO();
                    s.MaSach = reader.GetString(reader.GetOrdinal("MaSach"));
                    s.TenSach = reader.GetString(reader.GetOrdinal("TenSach"));
                    s.SoLuongTon = reader.GetInt32(reader.GetOrdinal("SoLuongTon"));
                    list.Add(s);
                }
                con.Close();
            }
            catch (Exception) { return null; }
            return list;
        }
        // 4. Sửa thông tin sách
        public bool UpdateSach(SachDTO s)
        {
            SqlConnection con = dc.getConnect();
            string sql = "UPDATE Sach SET TenSach=@ten, TacGia=@tg, SoLuongTon=@sl, DonGia=@gia WHERE MaSach=@ma";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", s.MaSach);
            cmd.Parameters.AddWithValue("@ten", s.TenSach);
            cmd.Parameters.AddWithValue("@tg", s.TacGia);
            cmd.Parameters.AddWithValue("@sl", s.SoLuongTon);
            cmd.Parameters.AddWithValue("@gia", s.DonGia);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch { return false; }
        }

        // 5. Xóa sách
        public bool DeleteSach(string maSach)
        {
            SqlConnection con = dc.getConnect();
            string sql = "DELETE FROM Sach WHERE MaSach=@ma";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", maSach);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch { return false; }
        }
    }
}