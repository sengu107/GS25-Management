using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using GS25Management.DAL;
using GS25Management.DTO;

namespace GS25Management.BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        public List<NhaCungCapDTO> LayDanhSach() => _dal.LayDanhSach();
        public List<NhaCungCapDTO> TimKiem(string tuKhoa) => _dal.TimKiem(tuKhoa);
        public string SinhMaMoi() => _dal.SinhMaTuDong();

        public (bool ok, string thongBao) Them(NhaCungCapDTO ncc)
        {
            try
            {
                string loi = KiemTraHopLe(ncc, true);
                if (!string.IsNullOrEmpty(loi)) return (false, loi);

                ncc.MaNCC = _dal.SinhMaTuDong();
                return _dal.Them(ncc)
                    ? (true, $"Thêm nhà cung cấp {ncc.MaNCC} thành công!")
                    : (false, "Thêm nhà cung cấp thất bại.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi CSDL: " + ex.Message);
            }
        }

        public (bool ok, string thongBao) Sua(NhaCungCapDTO ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.MaNCC))
                return (false, "Vui lòng chọn nhà cung cấp cần sửa trên bảng.");

            try
            {
                string loi = KiemTraHopLe(ncc, false);
                if (!string.IsNullOrEmpty(loi)) return (false, loi);

                return _dal.Sua(ncc)
                    ? (true, "Cập nhật thông tin nhà cung cấp thành công!")
                    : (false, "Cập nhật thất bại.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi CSDL: " + ex.Message);
            }
        }

        public (bool ok, string thongBao) Xoa(string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
                return (false, "Vui lòng chọn nhà cung cấp cần xóa.");

            try
            {
                return _dal.Xoa(maNCC)
                    ? (true, "Đã xóa nhà cung cấp thành công!")
                    : (false, "Không thể xóa nhà cung cấp.");
            }
            catch (MySqlException ex) when (ex.Number == 1451)  // con phieu nhap tham chieu
            {
                return (false, "Không thể xóa nhà cung cấp này vì đã có phiếu nhập hàng liên quan!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi CSDL: " + ex.Message);
            }
        }

        private string KiemTraHopLe(NhaCungCapDTO ncc, bool laThemMoi)
        {
            if (string.IsNullOrWhiteSpace(ncc.TenNCC))
                return "Tên nhà cung cấp không được để trống.";
            if (string.IsNullOrWhiteSpace(ncc.SoDienThoai))
                return "Số điện thoại không được để trống.";
            if (!Regex.IsMatch(ncc.SoDienThoai.Trim(), @"^0\d{8,10}$"))
                return "Số điện thoại không hợp lệ (phải bắt đầu bằng 0 và dài 9-11 số).";
            if (!string.IsNullOrWhiteSpace(ncc.Email) && !ncc.Email.Contains("@"))
                return "Địa chỉ Email không hợp lệ.";

            string maBoQua = laThemMoi ? "" : ncc.MaNCC;
            if (_dal.KiemTraTrungSDT(ncc.SoDienThoai, maBoQua))
                return "Số điện thoại này đã thuộc về một nhà cung cấp khác.";

            return string.Empty;
        }
    }
}