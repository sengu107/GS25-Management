
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Configuration;
using MySql.Data.MySqlClient;
using GS25Management.DTO;

namespace GS25Management.DAL
{
    public class HoaDonBanHangDAL
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["GS25DB"].ConnectionString;

        // =====================================================
        // 1. LAP HOA DON
        // =====================================================
        public static void LapHoaDon(
            HoaDonBanHangDTO hoaDon,
            List<ChiTietHoaDonDTO> chiTietList,
            List<GiamGiaDTO> giamGiaList,
            out string loi)
        {
            loi = "";

            if (hoaDon == null)
            {
                loi = "Thông tin hóa đơn không hợp lệ.";
                return;
            }

            if (chiTietList == null || chiTietList.Count == 0)
            {
                loi = "Giỏ hàng không có sản phẩm.";
                return;
            }

            if (chiTietList.Any(x => x.SoLuong <= 0))
            {
                loi = "Số lượng sản phẩm phải lớn hơn 0.";
                return;
            }

            if (chiTietList.Any(x =>
                x.DonGia < 0 ||
                x.GiamGiaSanPham < 0 ||
                x.ThanhTien < 0))
            {
                loi = "Thông tin giá sản phẩm không hợp lệ.";
                return;
            }

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. KIEM TRA TON KHO
                            foreach (var nhom in chiTietList.GroupBy(x => x.MaSP))
                            {
                                int soLuongCanBan = nhom.Sum(x => x.SoLuong);

                                string sqlCheck = @"
                                    SELECT SoLuongTon
                                    FROM SanPham
                                    WHERE MaSP = @maSP
                                    FOR UPDATE";

                                using (MySqlCommand cmd =
                                    new MySqlCommand(sqlCheck, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@maSP", nhom.Key);

                                    object result = cmd.ExecuteScalar();

                                    if (result == null || result == DBNull.Value)
                                    {
                                        throw new Exception(
                                            $"Không tìm thấy sản phẩm {nhom.Key}.");
                                    }

                                    int tonKho = Convert.ToInt32(result);

                                    if (tonKho < soLuongCanBan)
                                    {
                                        throw new Exception(
                                            $"Sản phẩm {nhom.First().TenSP} " +
                                            $"chỉ còn {tonKho} sản phẩm.");
                                    }
                                }
                            }

                            // 2. THEM HOA DON
                            string sqlHoaDon = @"
                                INSERT INTO HoaDonBanHang
                                (
                                    NgayLap,
                                    MaNhanVien,
                                    SoDienThoaiKhachHang,
                                    TongTien,
                                    TienGiam,
                                    ThanhTien,
                                    TrangThai,
                                    GhiChu
                                )
                                VALUES
                                (
                                    @ngayLap,
                                    @maNV,
                                    @soDienThoai,
                                    @tongTien,
                                    @tienGiam,
                                    @thanhTien,
                                    @trangThai,
                                    @ghiChu
                                );

                                SELECT LAST_INSERT_ID();";

                            int maHoaDon;

                            using (MySqlCommand cmd =
                                new MySqlCommand(sqlHoaDon, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@ngayLap",
                                    hoaDon.NgayLap == default
                                        ? DateTime.Now
                                        : hoaDon.NgayLap);

                                cmd.Parameters.AddWithValue(
                                    "@maNV", hoaDon.MaNhanVien);

                                cmd.Parameters.AddWithValue(
                                    "@soDienThoai",
                                    (object)hoaDon.SoDienThoaiKhachHang
                                    ?? DBNull.Value);

                                cmd.Parameters.AddWithValue(
                                    "@tongTien", hoaDon.TongTien);

                                cmd.Parameters.AddWithValue(
                                    "@tienGiam", hoaDon.TienGiam);

                                cmd.Parameters.AddWithValue(
                                    "@thanhTien", hoaDon.ThanhTien);

                                cmd.Parameters.AddWithValue(
                                    "@trangThai",
                                    string.IsNullOrEmpty(hoaDon.TrangThai)
                                        ? "Đã thanh toán"
                                        : hoaDon.TrangThai);

                                cmd.Parameters.AddWithValue(
                                    "@ghiChu",
                                    (object)hoaDon.GhiChu ?? DBNull.Value);

                                maHoaDon = Convert.ToInt32(
                                    cmd.ExecuteScalar());
                            }

                            // 3. THEM CHI TIET HOA DON
                            string sqlChiTiet = @"
                                INSERT INTO ChiTietHoaDon
                                (
                                    MaHoaDon,
                                    MaSP,
                                    SoLuong,
                                    DonGia,
                                    GiamGiaSanPham,
                                    ThanhTien
                                )
                                VALUES
                                (
                                    @maHD,
                                    @maSP,
                                    @soLuong,
                                    @donGia,
                                    @giamGia,
                                    @thanhTien
                                )";

                            // 4. TRU TON KHO
                            string sqlTruKho = @"
                                UPDATE SanPham
                                SET SoLuongTon = SoLuongTon - @soLuong
                                WHERE MaSP = @maSP
                                  AND SoLuongTon >= @soLuong";

                            foreach (var ct in chiTietList)
                            {
                                using (MySqlCommand cmd =
                                    new MySqlCommand(sqlChiTiet, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@maHD", maHoaDon);

                                    cmd.Parameters.AddWithValue(
                                        "@maSP", ct.MaSP);

                                    cmd.Parameters.AddWithValue(
                                        "@soLuong", ct.SoLuong);

                                    cmd.Parameters.AddWithValue(
                                        "@donGia", ct.DonGia);

                                    cmd.Parameters.AddWithValue(
                                        "@giamGia", ct.GiamGiaSanPham);

                                    cmd.Parameters.AddWithValue(
                                        "@thanhTien", ct.ThanhTien);

                                    cmd.ExecuteNonQuery();
                                }

                                using (MySqlCommand cmd =
                                    new MySqlCommand(sqlTruKho, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@maSP", ct.MaSP);

                                    cmd.Parameters.AddWithValue(
                                        "@soLuong", ct.SoLuong);

                                    if (cmd.ExecuteNonQuery() == 0)
                                    {
                                        throw new Exception(
                                            $"Không thể trừ tồn kho sản phẩm {ct.MaSP}.");
                                    }
                                }
                            }

                            // 5. LUU MA GIAM GIA VA TRU LUOT
                            if (giamGiaList != null && giamGiaList.Count > 0)
                            {
                                string sqlTruLuot = @"
                                    UPDATE MaGiamGia
                                    SET SoLuongDaSuDung = SoLuongDaSuDung + 1
                                    WHERE MaGiamGia = @maGG
                                      AND SoLuongDaSuDung < SoLuong
                                      AND TrangThai = 1
                                      AND NgayBatDau <= NOW()
                                      AND NgayKetThuc >= NOW()";

                                string sqlLuuGG = @"
                                    INSERT INTO ChiTietGiamGiaHoaDon
                                    (MaHoaDon, MaGiamGia, TienGiam)
                                    VALUES
                                    (@maHD, @maGG, @tienGiam)";

                                foreach (var gg in giamGiaList)
                                {
                                    using (MySqlCommand cmd =
                                        new MySqlCommand(sqlTruLuot, conn, trans))
                                    {
                                        cmd.Parameters.AddWithValue(
                                            "@maGG", gg.MaGiamGia);

                                        if (cmd.ExecuteNonQuery() == 0)
                                        {
                                            throw new Exception(
                                                $"Mã giảm giá {gg.MaGiamGia} " +
                                                "đã hết lượt hoặc hết hạn.");
                                        }
                                    }

                                    using (MySqlCommand cmd =
                                        new MySqlCommand(sqlLuuGG, conn, trans))
                                    {
                                        cmd.Parameters.AddWithValue(
                                            "@maHD", maHoaDon);

                                        cmd.Parameters.AddWithValue(
                                            "@maGG", gg.MaGiamGia);

                                        cmd.Parameters.AddWithValue(
                                            "@tienGiam", gg.TienGiam);

                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }

                            trans.Commit();
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    loi = ex.Message;
                }
            }
        }

        // =====================================================
        // 2. TRA CUU HOA DON
        // =====================================================
        public static DataTable TraCuuHoaDon(string tuKhoa)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT *
                    FROM HoaDonBanHang
                    WHERE CAST(MaHoaDon AS CHAR) LIKE @tuKhoa
                       OR SoDienThoaiKhachHang LIKE @tuKhoa
                       OR CAST(MaNhanVien AS CHAR) LIKE @tuKhoa
                    ORDER BY NgayLap DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@tuKhoa", "%" + (tuKhoa ?? "") + "%");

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
        // 3. XOA HOA DON
        // =====================================================
        public static bool XoaHoaDon(int maHoaDon, out string loi)
        {
            return XoaHoaDonChung(maHoaDon, false, out loi);
        }

        // =====================================================
        // 4. HUY HOA DON VA HOAN HANG
        // =====================================================
        public static bool XoaHoaDonHoanHang(
            int maHoaDon, out string loi)
        {
            return XoaHoaDonChung(maHoaDon, true, out loi);
        }

        // =====================================================
        // 5. XU LY XOA HOA DON
        // =====================================================
        private static bool XoaHoaDonChung(
            int maHoaDon,
            bool hoanHang,
            out string loi)
        {
            loi = "";

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // Kiem tra hoa don
                            string sqlCheck = @"
                                SELECT MaHoaDon
                                FROM HoaDonBanHang
                                WHERE MaHoaDon = @maHD
                                FOR UPDATE";

                            using (MySqlCommand cmd =
                                new MySqlCommand(sqlCheck, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@maHD", maHoaDon);

                                if (cmd.ExecuteScalar() == null)
                                {
                                    throw new Exception(
                                        "Hóa đơn không tồn tại.");
                                }
                            }

                            // Hoan lai ton kho
                            if (hoanHang)
                            {
                                string sqlKho = @"
                                    UPDATE SanPham sp
                                    INNER JOIN ChiTietHoaDon ct
                                        ON sp.MaSP = ct.MaSP
                                    SET sp.SoLuongTon =
                                        sp.SoLuongTon + ct.SoLuong
                                    WHERE ct.MaHoaDon = @maHD";

                                using (MySqlCommand cmd =
                                    new MySqlCommand(sqlKho, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@maHD", maHoaDon);

                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Hoan lai luot ma giam gia
                            string sqlHoanLuot = @"
                                UPDATE MaGiamGia gg
                                INNER JOIN ChiTietGiamGiaHoaDon ct
                                    ON gg.MaGiamGia = ct.MaGiamGia
                                SET gg.SoLuong = gg.SoLuong + 1
                                WHERE ct.MaHoaDon = @maHD";

                            using (MySqlCommand cmd =
                                new MySqlCommand(sqlHoanLuot, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@maHD", maHoaDon);

                                cmd.ExecuteNonQuery();
                            }

                            // Xoa chi tiet giam gia
                            string sqlXoaGG = @"
                                DELETE FROM ChiTietGiamGiaHoaDon
                                WHERE MaHoaDon = @maHD";

                            using (MySqlCommand cmd =
                                new MySqlCommand(sqlXoaGG, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@maHD", maHoaDon);

                                cmd.ExecuteNonQuery();
                            }

                            // Xoa chi tiet hoa don
                            string sqlXoaCT = @"
                                DELETE FROM ChiTietHoaDon
                                WHERE MaHoaDon = @maHD";

                            using (MySqlCommand cmd =
                                new MySqlCommand(sqlXoaCT, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@maHD", maHoaDon);

                                cmd.ExecuteNonQuery();
                            }

                            // Xoa hoa don
                            string sqlXoaHD = @"
                                DELETE FROM HoaDonBanHang
                                WHERE MaHoaDon = @maHD";

                            using (MySqlCommand cmd =
                                new MySqlCommand(sqlXoaHD, conn, trans))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@maHD", maHoaDon);

                                cmd.ExecuteNonQuery();
                            }

                            trans.Commit();
                            return true;
                        }
                        catch
                        {
                            trans.Rollback();
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    loi = ex.Message;
                    return false;
                }
            }
        }

        // =====================================================
        // 6. LAY HOA DON THEO MA
        // =====================================================


        public static DataTable LayHoaDonTheoMa(int maHoaDon)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                string sql = @"
            SELECT
                hd.*,
                nv.HoTen AS TenNhanVien
            FROM HoaDonBanHang hd
            LEFT JOIN NhanVien nv
                ON hd.MaNhanVien COLLATE utf8mb4_unicode_ci
                 = nv.MaNV COLLATE utf8mb4_unicode_ci
            WHERE hd.MaHoaDon = @ma";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", maHoaDon);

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
        // 7. LAY CHI TIET HOA DON
        // =====================================================
        public static DataTable LayChiTietHoaDon(int maHoaDon)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        ct.*,
                        sp.TenSP
                    FROM ChiTietHoaDon ct
                    LEFT JOIN SanPham sp
                        ON ct.MaSP = sp.MaSP
                    WHERE ct.MaHoaDon = @ma
                    ORDER BY ct.MaChiTiet";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", maHoaDon);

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
