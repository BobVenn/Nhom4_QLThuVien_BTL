using QuanLyMuonTraSach_Nhom4.DAL;
using QuanLyMuonTraSach_Nhom4.DTO;

namespace QuanLyMuonTraSach_Nhom4.BUS
{
    public class UserBUS
    {
        UserDAL dal = new UserDAL();

        public UserDTO CheckLogin(string user, string pass)
        {
            // Logic: Nếu để trống user hoặc pass thì không cần gọi xuống SQL làm gì cho tốn tài nguyên
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                return null;

            return dal.Login(user, pass);
        }
    }
}