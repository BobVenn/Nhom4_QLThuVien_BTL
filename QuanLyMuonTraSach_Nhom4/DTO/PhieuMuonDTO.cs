using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMuonTraSach_Nhom4.DTO
{
    public class PhieuMuonDTO
    {
        public string MaPhieu { get; set; }
        public string MaDocGia { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime HanTra { get; set; }
        public string TrangThai { get; set; }

        public PhieuMuonDTO() { }
    }
}
