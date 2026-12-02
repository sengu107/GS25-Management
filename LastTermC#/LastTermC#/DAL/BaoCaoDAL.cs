
using System;
using System.Data;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace GS25Management.DAL
{
    public class BaoCaoDAL
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["GS25DB"].ConnectionString;

        // =====================================================
        // 1. THONG KE DOANH THU THEO NGAY
        // =====================================================
        public static DataTable ThongKeDoanhThu(
            DateTime tuNgay,
            DateTime denNgay)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        DATE(NgayLap) AS Ngay,
                        COUNT(*) AS SoHoaDon,
                        SUM(TongTien) AS TongTien,
                        SUM(TienGiam) AS TienGiam,
                        SUM(ThanhTien) AS DoanhThu
                    FROM HoaDonBanHang
                    WHERE NgayLap >= @tuNgay
                      AND NgayLap < @denNgay
                      AND TrangThai = 'Đã thanh toán'
                    GROUP BY DATE(NgayLap)
                    ORDER BY Ngay";

                using (MySqlCommand cmd =
                    new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@tuNgay", tuNgay.Date);

                    cmd.Parameters.AddWithValue(
                        "@denNgay", denNgay.Date.AddDays(1));

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // =====================================================
        // 2. TOP SAN PHAM BAN CHAY
        // =====================================================
        public static DataTable TopSanPhamBanChay(
            DateTime tuNgay,
            DateTime denNgay,
            int topN = 10)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        sp.MaSP,
                        sp.TenSP,
                        SUM(ct.SoLuong) AS TongSoLuong,
                        SUM(ct.ThanhTien) AS TongDoanhThu
                    FROM ChiTietHoaDon ct
                    INNER JOIN SanPham sp
                        ON ct.MaSP = sp.MaSP
                    INNER JOIN HoaDonBanHang hd
                        ON ct.MaHoaDon = hd.MaHoaDon
                    WHERE hd.NgayLap >= @tuNgay
                      AND hd.NgayLap < @denNgay
                      AND hd.TrangThai = 'Đã thanh toán'
                    GROUP BY sp.MaSP, sp.TenSP
                    ORDER BY TongSoLuong DESC
                    LIMIT @topN";

                using (MySqlCommand cmd =
                    new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@tuNgay", tuNgay.Date);

                    cmd.Parameters.AddWithValue(
                        "@denNgay", denNgay.Date.AddDays(1));

                    cmd.Parameters.AddWithValue(
                        "@topN", Math.Max(1, topN));

                    using (MySqlDataAdapter da =
                        new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}
