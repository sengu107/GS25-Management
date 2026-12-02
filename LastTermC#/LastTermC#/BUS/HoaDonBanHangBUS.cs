
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using GS25Management.DTO;
using GS25Management.DAL;

namespace GS25Management.BUS
{
    public class HoaDonBanHangBUS
    {
        public static bool LapHoaDon(
            HoaDonBanHangDTO hoaDon,
            List<ChiTietHoaDonDTO> chiTietList,
            List<string> danhSachMaGiamGia,
            out string loi)
        {
            loi = "";

            try
            {
                // 1. Kiem tra hoa don
                if (hoaDon == null)
                {
                    loi = "Thông tin hóa đơn không hợp lệ.";
                    return false;
                }

                // 2. Kiem tra chi tiet hoa don
                if (chiTietList == null || chiTietList.Count == 0)
                {
                    loi = "Hóa đơn phải có ít nhất một sản phẩm.";
                    return false;
                }

                if (chiTietList.Any(ct => ct.SoLuong <= 0))
                {
                    loi = "Số lượng sản phẩm phải lớn hơn 0.";
                    return false;
                }

                if (chiTietList.Any(ct =>
                    ct.DonGia < 0 ||
                    ct.GiamGiaSanPham < 0 ||
                    ct.GiamGiaSanPham > ct.DonGia))
                {
                    loi = "Thông tin giá hoặc giảm giá sản phẩm không hợp lệ.";
                    return false;
                }

                // 3. Tinh tong tien hang
                decimal tongTien = chiTietList.Sum(ct => ct.ThanhTien);

                if (tongTien < 0)
                {
                    loi = "Tổng tiền hóa đơn không hợp lệ.";
                    return false;
                }

                // 4. Kiem tra danh sach ma giam gia
                List<GiamGiaDTO> giamGiaList = new List<GiamGiaDTO>();
                decimal tongTienGiam = 0;

                if (danhSachMaGiamGia != null &&
                    danhSachMaGiamGia.Count > 0)
                {
                    // Chuan hoa ma: bo khoang trang, viet hoa
                    List<string> dsMa = danhSachMaGiamGia
                        .Where(ma => !string.IsNullOrWhiteSpace(ma))
                        .Select(ma => ma.Trim().ToUpperInvariant())
                        .ToList();

                    if (dsMa.Count != danhSachMaGiamGia.Count)
                    {
                        loi = "Mã giảm giá không hợp lệ.";
                        return false;
                    }

                    // Khong cho phep trung ma
                    if (dsMa.Distinct(StringComparer.OrdinalIgnoreCase).Count()
                        != dsMa.Count)
                    {
                        loi = "Không được sử dụng trùng mã giảm giá.";
                        return false;
                    }

                    DateTime hienTai = DateTime.Now;

                    foreach (string ma in dsMa)
                    {
                        // Lay thong tin ma giam gia
                        MaGiamGiaDTO? maGG =
                            MaGiamGiaDAL.LayMaGiamGia(ma);

                        if (maGG == null)
                        {
                            loi = $"Mã giảm giá '{ma}' không tồn tại.";
                            return false;
                        }

                        // Kiem tra trang thai
                        if (!maGG.TrangThai)
                        {
                            loi = $"Mã giảm giá '{ma}' hiện không hoạt động.";
                            return false;
                        }

                        // Kiem tra thoi han
                        if (hienTai < maGG.NgayBatDau ||
                            hienTai > maGG.NgayKetThuc)
                        {
                            loi = $"Mã giảm giá '{ma}' chưa có hiệu lực hoặc đã hết hạn.";
                            return false;
                        }

                        // Kiem tra so luot su dung
                        if (maGG.SoLuongDaSuDung >= maGG.SoLuong)
                        {
                            loi = $"Mã giảm giá '{ma}' đã hết lượt sử dụng.";
                            return false;
                        }

                        if (tongTien < maGG.DonToiThieu)
                        {
                            loi = $"Đơn hàng chưa đạt giá trị tối thiểu {maGG.DonToiThieu:N0} đ để dùng mã '{ma}'.";
                            return false;
                        }

                        decimal tienGiam = 0;

                        // Ma giam theo phan tram
                        if (maGG.LoaiGiamGia == "PhanTram")
                        {
                            if (maGG.GiaTriGiam <= 0 ||
                                maGG.GiaTriGiam > 100)
                            {
                                loi = $"Giá trị giảm của mã '{ma}' không hợp lệ.";
                                return false;
                            }

                            tienGiam =
                                tongTien * maGG.GiaTriGiam / 100;
                        }
                        // Ma giam tien mat
                        else if (maGG.LoaiGiamGia == "SoTien")
                        {
                            if (maGG.GiaTriGiam <= 0)
                            {
                                loi = $"Giá trị giảm của mã '{ma}' không hợp lệ.";
                                return false;
                            }

                            tienGiam = maGG.GiaTriGiam;
                        }
                        else
                        {
                            loi = $"Loại giảm giá của mã '{ma}' không hợp lệ.";
                            return false;
                        }

                        if (maGG.GiamToiDa.HasValue)
                        {
                            tienGiam = Math.Min(tienGiam, maGG.GiamToiDa.Value);
                        }

                        // Khong cho tong tien giam vuot qua tong tien hang
                        decimal tienConLai = tongTien - tongTienGiam;
                        tienGiam = Math.Min(tienGiam, tienConLai);

                        if (tienGiam <= 0)
                        {
                            loi = $"Không thể áp dụng mã giảm giá '{ma}' cho hóa đơn này.";
                            return false;
                        }

                        tongTienGiam += tienGiam;

                        // Luu thong tin ma giam gia ap dung
                        giamGiaList.Add(
                            new GiamGiaDTO(0, ma, tienGiam)
                        );
                    }
                }

                // 5. Gan thong tin tien vao hoa don
                hoaDon.TongTien = tongTien;
                hoaDon.TienGiam = tongTienGiam;
                hoaDon.ThanhTien = tongTien - tongTienGiam;

                if (hoaDon.NgayLap == default)
                    hoaDon.NgayLap = DateTime.Now;

                if (string.IsNullOrEmpty(hoaDon.TrangThai))
                    hoaDon.TrangThai = "Đã thanh toán";

                // 6. Goi DAL de luu hoa don
                HoaDonBanHangDAL.LapHoaDon(
                    hoaDon,
                    chiTietList,
                    giamGiaList,
                    out loi
                );

                return string.IsNullOrEmpty(loi);
            }
            catch (Exception ex)
            {
                loi = ex.Message;
                return false;
            }
        }

        // Tra cuu hoa don
        public static DataTable TraCuuHoaDon(string tuKhoa)
        {
            return HoaDonBanHangDAL.TraCuuHoaDon(tuKhoa);
        }

        // Xoa hoa don
        public static bool XoaHoaDon(int maHoaDon, out string loi)
        {
            if (maHoaDon <= 0)
            {
                loi = "Mã hóa đơn không hợp lệ.";
                return false;
            }

            return HoaDonBanHangDAL.XoaHoaDon(
                maHoaDon, out loi);
        }

        // Xoa hoa don va hoan lai hang
        public static bool XoaHoaDonHoanHang(
            int maHoaDon, out string loi)
        {
            if (maHoaDon <= 0)
            {
                loi = "Mã hóa đơn không hợp lệ.";
                return false;
            }

            return HoaDonBanHangDAL.XoaHoaDonHoanHang(
                maHoaDon, out loi);
        }
    }
}
