using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMuonTraSach_Nhom4.DTO
{
    public class ChiTietPhieuMuonDTO
    {
        public string MaPhieu { get; set; }
        public string MaSach { get; set; }
        public int SoLuong { get; set; }
        public string GhiChu { get; set; }

        public ChiTietPhieuMuonDTO() { }
        public ChiTietPhieuMuonDTO(string maphieu, string masach, int sl, string gc)
        {
            this.MaPhieu = maphieu;
            this.MaSach = masach;
            this.SoLuong = sl;
            this.GhiChu = gc;
        }
    }
}
