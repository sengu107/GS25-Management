using System;

namespace GS25Management.DTO
{
    public class MaGiamGiaDTO
    {
        public string MaGiamGia { get; set; } = string.Empty;
        public string TenMaGiamGia { get; set; } = string.Empty;
        public string LoaiGiamGia { get; set; } = string.Empty;
        public decimal GiaTriGiam { get; set; }
        public decimal DonToiThieu { get; set; }
        public decimal? GiamToiDa { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int SoLuong { get; set; }
        public int SoLuongDaSuDung { get; set; }
        public bool TrangThai { get; set; }
        public string? MoTa { get; set; }

        public MaGiamGiaDTO() { }

        public MaGiamGiaDTO(
            string maGiamGia,
            string tenMaGiamGia,
            string loaiGiamGia,
            decimal giaTriGiam,
            decimal donToiThieu,
            decimal? giamToiDa,
            DateTime ngayBatDau,
            DateTime ngayKetThuc,
            int soLuong,
            int soLuongDaSuDung,
            bool trangThai,
            string? moTa)
        {
            MaGiamGia = maGiamGia;
            TenMaGiamGia = tenMaGiamGia;
            LoaiGiamGia = loaiGiamGia;
            GiaTriGiam = giaTriGiam;
            DonToiThieu = donToiThieu;
            GiamToiDa = giamToiDa;
            NgayBatDau = ngayBatDau;
            NgayKetThuc = ngayKetThuc;
            SoLuong = soLuong;
            SoLuongDaSuDung = soLuongDaSuDung;
            TrangThai = trangThai;
            MoTa = moTa;
        }
    }
}