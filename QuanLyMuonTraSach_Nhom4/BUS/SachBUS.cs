using System.Collections.Generic;
using QuanLyMuonTraSach_Nhom4.DAL;
using QuanLyMuonTraSach_Nhom4.DTO;

namespace QuanLyMuonTraSach_Nhom4.BUS
{
    public class SachBUS
    {
        SachDAL dal = new SachDAL();

        public List<SachDTO> LayTatCaSach()
        {
            return dal.GetAllSach();
        }

        public bool ThemSach(SachDTO s)
        {
            // Kiểm tra mã sách không được để trống trước khi thêm
            if (string.IsNullOrEmpty(s.MaSach)) return false;
            return dal.InsertSach(s);
        }
        //sửa sách
        public bool SuaSach(SachDTO s)
        {
            return dal.UpdateSach(s);
        }
        //xóa sách
        public bool XoaSach(string ma)
        {
            return dal.DeleteSach(ma);
        }

        public List<SachDTO> TimKiem(string keyword)
        {
            return dal.SearchSach(keyword);
        }
    }
}