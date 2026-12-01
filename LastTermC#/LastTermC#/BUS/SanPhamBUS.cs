using System;
using System.Collections.Generic;
using GS25Management.DAL;
using GS25Management.DTO;

namespace GS25Management.BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public List<SanPhamDTO> LayDanhSach() => _dal.LayDanhSach();
        public List<SanPhamDTO> TimKiem(string tuKhoa, string maDM = "") => _dal.TimKiem(tuKhoa, maDM);
        public string SinhMaMoi() => _dal.SinhMaTuDong();

        public (bool ok, string thongBao) Them(SanPhamDTO sp)
        {
            string loi = KiemTraHopLe(sp, true);
            if (!string.IsNullOrEmpty(loi)) return (false, loi);

            sp.MaSP = _dal.SinhMaTuDong();
            return _dal.Them(sp)
                ? (true, $"Thêm sản phẩm {sp.MaSP} thành công!")
                : (false, "Thêm sản phẩm thất bại.");
        }

        public (bool ok, string thongBao) Sua(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.MaSP))
                return (false, "Vui lòng chọn sản phẩm cần sửa trên bảng.");

            string loi = KiemTraHopLe(sp, false);
            if (!string.IsNullOrEmpty(loi)) return (false, loi);

            return _dal.Sua(sp)
                ? (true, "Cập nhật thông tin sản phẩm thành công!")
                : (false, "Cập nhật thất bại.");
        }

        public (bool ok, string thongBao) Xoa(string maSP)
        {
            if (string.IsNullOrWhiteSpace(maSP))
                return (false, "Vui lòng chọn sản phẩm cần xóa.");

            try
            {
                return _dal.Xoa(maSP)
                    ? (true, "Đã xóa sản phẩm thành công!")
                    : (false, "Không thể xóa sản phẩm.");
            }
            catch (Exception)
            {
                return (false, "Không thể xóa sản phẩm này vì đã phát sinh dữ liệu hóa đơn / phiếu nhập!");
            }
        }

        private string KiemTraHopLe(SanPhamDTO sp, bool laThemMoi)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP))
                return "Tên sản phẩm không được để trống.";
            if (string.IsNullOrWhiteSpace(sp.MaDM))
                return "Vui lòng chọn danh mục sản phẩm.";
            if (string.IsNullOrWhiteSpace(sp.DonViTinh))
                return "Đơn vị tính không được để trống.";
            if (sp.GiaNhap < 0 || sp.GiaBan < 0)
                return "Giá nhập và giá bán không được âm.";
            if (sp.GiaBan < sp.GiaNhap)
                return "Giá bán không nên nhỏ hơn giá nhập.";
            if (sp.SoLuongTon < 0)
                return "Số lượng tồn kho không được âm.";

            string maBoQua = laThemMoi ? "" : sp.MaSP;
            if (_dal.KiemTraTrungMaVach(sp.MaVach, maBoQua))
                return "Mã vạch này đã tồn tại ở một sản phẩm khác.";

            return string.Empty;
        }
    }
}