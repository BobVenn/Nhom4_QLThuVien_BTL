using System;
using System.Collections.Generic;
using System.Data.SqlClient; // Bắt buộc phải có thư viện này
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QuanLyMuonTraSach_Nhom4.DAL
{
    public class DataConnection
    {
        string strCon = @"Data Source=DESKTOP-3G92M40\SQLEXPRESS;Initial Catalog=QuanLyMuonTraSach_Nhom4;Integrated Security=True";

        public SqlConnection getConnect()
        {
            return new SqlConnection(strCon);
        }

        // --- BỔ SUNG HÀM NÀY VÀO DƯỚI ĐÂY ---
        public DataTable GetDataTable(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = getConnect())
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.Fill(dt);
            }
            return dt;
        }

        // Hàm thực thi lệnh Insert, Update, Delete (Dùng cho nút Xác nhận trả sau này)
        public bool ExecuteNonQuery(string sql)
        {
            try
            {
                using (SqlConnection con = getConnect())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}