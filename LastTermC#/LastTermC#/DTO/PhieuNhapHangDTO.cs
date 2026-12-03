using System;
using System.Collections.Generic;

namespace GS25Management.DTO
{
    public class PhieuNhapHangDTO
    {
        public string MaPN { get; set; } = "";
        public DateTime NgayNhap { get; set; } = DateTime.Now;
        public string MaNCC { get; set; } = "";
        public string TenNCC { get; set; } = "";
        public string MaNhanVien { get; set; } = "";
        public decimal TongTien { get; set; }
        public string? GhiChu { get; set; }
        public List<ChiTietPhieuNhapDTO> DanhSachChiTiet { get; set; } = new List<ChiTietPhieuNhapDTO>();
    }

    public class ChiTietPhieuNhapDTO
    {
        public string MaPN { get; set; } = "";
        public string MaSP { get; set; } = "";
        public string TenSP { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaNhap;
    }
}