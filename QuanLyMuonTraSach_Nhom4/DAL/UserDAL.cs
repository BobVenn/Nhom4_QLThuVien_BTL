using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyMuonTraSach_Nhom4.DTO;

namespace QuanLyMuonTraSach_Nhom4.DAL
{
    public class UserDAL
    {
        DataConnection dc = new DataConnection();

        public UserDTO Login(string user, string pass)
        {
            UserDTO u = null;
            SqlConnection con = dc.getConnect();
            string sql = "SELECT * FROM Users WHERE Username = @user AND Password = @pass";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@pass", pass);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    u = new UserDTO();

                    // Lấy chỉ số cột trước cho sạch code
                    int iUser = reader.GetOrdinal("Username");
                    int iName = reader.GetOrdinal("FullName");
                    int iRole = reader.GetOrdinal("Role");

                    // Đọc dữ liệu có kiểm tra NULL 
                    u.Username = reader.IsDBNull(iUser) ? "" : reader.GetString(iUser);
                    u.FullName = reader.IsDBNull(iName) ? "" : reader.GetString(iName);
                    u.Role = reader.IsDBNull(iRole) ? "" : reader.GetString(iRole);
                }
                con.Close();
            }
            catch (Exception) { return null; }
            return u;
        }
    }
}