using System;

namespace GS25Management.DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; } = string.Empty;
        public string MaVach { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string MaDM { get; set; } = string.Empty;
        public string TenDM { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = "Cái";
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public DateTime? HanSuDung { get; set; }
        public bool TrangThai { get; set; } = true;
    }
}