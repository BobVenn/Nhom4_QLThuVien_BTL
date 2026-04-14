using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMuonTraSach_Nhom4.DTO
{
    public class UserDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; } // Thủ thư hoặc Quản lý

        public UserDTO() { }
        public UserDTO(string user, string pass, string name, string role)
        {
            this.Username = user;
            this.Password = pass;
            this.FullName = name;
            this.Role = role;
        }
    }
}
