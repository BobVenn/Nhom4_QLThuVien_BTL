using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMuonTraSach_Nhom4.DTO
{
    public class SachDTO
    {
        public string MaSach { get; set; }
        public string TenSach { get; set; }
        public string TacGia { get; set; }
        public int SoLuongTon { get; set; }
        public decimal DonGia { get; set; }

        public SachDTO() { }
        public SachDTO(string ma, string ten, string tg, int sl, decimal gia)
        {
            this.MaSach = ma;
            this.TenSach = ten;
            this.TacGia = tg;
            this.SoLuongTon = sl;
            this.DonGia = gia;
        }
    }
}
