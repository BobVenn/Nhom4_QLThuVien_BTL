using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyMuonTraSach_Nhom4.DTO;

namespace QuanLyMuonTraSach_Nhom4.DAL
{
    public class DocGiaDAL
    {
        DataConnection dc = new DataConnection();

        // 1. Lấy danh sách độc giả
        public List<DocGiaDTO> GetAllDocGia()
        {
            List<DocGiaDTO> list = new List<DocGiaDTO>();
            SqlConnection con = dc.getConnect();
            string sql = "SELECT MaDocGia, HoTen, DiaChi, SDT FROM DocGia";
            SqlCommand cmd = new SqlCommand(sql, con);
            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DocGiaDTO dg = new DocGiaDTO();
                    dg.MaDocGia = reader["MaDocGia"].ToString();
                    dg.HoTen = reader["HoTen"].ToString();
                    dg.DiaChi = reader["DiaChi"].ToString();
                    dg.SDT = reader["SDT"].ToString();
                    list.Add(dg);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi tại DAL (GetAll): " + ex.Message);
                return null;
            }
            return list;
        }

        // 2. Thêm độc giả
        public bool InsertDocGia(DocGiaDTO dg)
        {
            SqlConnection con = dc.getConnect();
            string sql = "INSERT INTO DocGia(MaDocGia, HoTen, DiaChi, SDT) VALUES(@ma, @ten, @dc, @sdt)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", dg.MaDocGia);
            cmd.Parameters.AddWithValue("@ten", dg.HoTen);
            cmd.Parameters.AddWithValue("@dc", dg.DiaChi);
            cmd.Parameters.AddWithValue("@sdt", dg.SDT);
            try { con.Open(); cmd.ExecuteNonQuery(); con.Close(); return true; }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi tại DAL (Insert): " + ex.Message);
                return false;
            }
        }

        // 3. Sửa độc giả
        public bool UpdateDocGia(DocGiaDTO dg)
        {
            SqlConnection con = dc.getConnect();
            string sql = "UPDATE DocGia SET HoTen=@ten, DiaChi=@dc, SDT=@sdt WHERE MaDocGia=@ma";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", dg.MaDocGia);
            cmd.Parameters.AddWithValue("@ten", dg.HoTen);
            cmd.Parameters.AddWithValue("@dc", dg.DiaChi);
            cmd.Parameters.AddWithValue("@sdt", dg.SDT);
            try { con.Open(); cmd.ExecuteNonQuery(); con.Close(); return true; }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi tại DAL (Update): " + ex.Message);
                return false;
            }
        }

        // 4. Xóa độc giả (Hàm này giúp hết lỗi gạch đỏ ở BUS)
        public bool DeleteDocGia(string ma)
        {
            SqlConnection con = dc.getConnect();
            string sql = "DELETE FROM DocGia WHERE MaDocGia=@ma";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@ma", ma);
            try { con.Open(); cmd.ExecuteNonQuery(); con.Close(); return true; }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi tại DAL (Delete): " + ex.Message);
                return false;
            }
        }

        // 5. Tìm kiếm độc giả (Hàm này giúp hết lỗi gạch đỏ ở BUS)
        public List<DocGiaDTO> SearchDocGia(string keyword)
        {
            List<DocGiaDTO> list = new List<DocGiaDTO>();
            SqlConnection con = dc.getConnect();
            string sql = "SELECT * FROM DocGia WHERE MaDocGia LIKE @key OR HoTen LIKE @key";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");
            try
            {
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DocGiaDTO dg = new DocGiaDTO();
                    dg.MaDocGia = dr["MaDocGia"].ToString();
                    dg.HoTen = dr["HoTen"].ToString();
                    dg.DiaChi = dr["DiaChi"].ToString();
                    dg.SDT = dr["SDT"].ToString();
                    list.Add(dg);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi tại DAL (Search): " + ex.Message);
                return null;
            }
            return list;
        }
    }
}