using System.Data;
using GS25Management.DAL;
using GS25Management.DTO;

namespace GS25Management.BUS
{
    public class DanhMucSanPhamBUS
    {
        public static DataTable TraCuuDanhMuc(string tuKhoa)
        {
            return DanhMucSanPhamDAL.TraCuuDanhMuc(tuKhoa);
        }

        public static string TaoMaMoi()
        {
            return DanhMucSanPhamDAL.TaoMaMoi();
        }

        public static bool ThemDanhMuc(DanhMucSanPhamDTO dm, out string loi)
        {
            if (string.IsNullOrWhiteSpace(dm.TenDM))
            {
                loi = "Tên danh mục không được để trống.";
                return false;
            }
            try
            {
                dm.MaDM = DanhMucSanPhamDAL.TaoMaMoi();
            }
            catch (Exception ex)
            {
                loi = "Lỗi CSDL: " + ex.Message;
                return false;
            }
            return DanhMucSanPhamDAL.ThemDanhMuc(dm, out loi);
        }

        public static bool CapNhatDanhMuc(DanhMucSanPhamDTO dm, out string loi)
        {
            if (string.IsNullOrWhiteSpace(dm.MaDM))
            {
                loi = "Chưa chọn danh mục cần sửa.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dm.TenDM))
            {
                loi = "Tên danh mục không được để trống.";
                return false;
            }
            return DanhMucSanPhamDAL.CapNhatDanhMuc(dm, out loi);
        }

        public static bool XoaDanhMuc(string maDM, out string loi)
        {
            if (string.IsNullOrWhiteSpace(maDM))
            {
                loi = "Chưa chọn danh mục cần xóa.";
                return false;
            }
            return DanhMucSanPhamDAL.XoaDanhMuc(maDM, out loi);
        }
    }
}