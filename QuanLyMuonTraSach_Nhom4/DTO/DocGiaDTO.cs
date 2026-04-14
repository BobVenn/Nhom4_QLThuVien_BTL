using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyMuonTraSach_Nhom4.DTO
{
    public class DocGiaDTO
    {
        public string MaDocGia { get; set; }
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }

        public DocGiaDTO() { }
        public DocGiaDTO(string ma, string ten, string sdt, string dc)
        {
            this.MaDocGia = ma;
            this.HoTen = ten;
            this.SDT = sdt;
            this.DiaChi = dc;
        }
    }
}
