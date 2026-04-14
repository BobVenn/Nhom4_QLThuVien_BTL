using System.Collections.Generic;
using QuanLyMuonTraSach_Nhom4.DAL;
using QuanLyMuonTraSach_Nhom4.DTO;

namespace QuanLyMuonTraSach_Nhom4.BUS
{
    public class DocGiaBUS
    {
        DocGiaDAL dal = new DocGiaDAL();

        // 1. Lấy toàn bộ danh sách độc giả
        public List<DocGiaDTO> LayTatCaDocGia()
        {
            return dal.GetAllDocGia();
        }

        // 2. Thêm độc giả mới
        public bool ThemDocGia(DocGiaDTO dg)
        {
            // Kiểm tra nghiệp vụ: Mã không được để trống
            if (string.IsNullOrEmpty(dg.MaDocGia)) return false;

            // Gọi hàm InsertDocGia trong DAL
            return dal.InsertDocGia(dg);
        }

        // 3. Sửa thông tin độc giả
        public bool SuaDocGia(DocGiaDTO dg)
        {
            // Mã độc giả là khóa chính, không được để trống khi sửa
            if (string.IsNullOrEmpty(dg.MaDocGia)) return false;

            // Gọi hàm UpdateDocGia trong DAL
            return dal.UpdateDocGia(dg);
        }

        // 4. Xóa độc giả
        public bool XoaDocGia(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return false;

            // Gọi hàm DeleteDocGia trong DAL
            return dal.DeleteDocGia(ma);
        }

        // 5. Tìm kiếm độc giả theo tên hoặc mã
        public List<DocGiaDTO> TimKiemDocGia(string keyword)
        {
            // Gọi hàm SearchDocGia trong DAL
            return dal.SearchDocGia(keyword);
        }
    }
}