using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using GS25Management.DTO;

namespace GS25Management.DAL
{
    public class SanPhamDAL
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["GS25DB"].ConnectionString;

        private MySqlConnection GetConnection() => new MySqlConnection(_connStr);

        public List<SanPhamDTO> LayDanhSach()
        {
            var ds = new List<SanPhamDTO>();
            string sql = @"SELECT sp.MaSP, sp.MaVach, sp.TenSP, sp.MaDM, dm.TenDM,
                                  sp.DonViTinh, sp.GiaNhap, sp.GiaBan, sp.SoLuongTon,
                                  sp.HanSuDung, sp.TrangThai
                           FROM SanPham sp
                           INNER JOIN DanhMucSanPham dm ON sp.MaDM = dm.MaDM
                           ORDER BY sp.MaSP ASC";

            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) ds.Add(DocDong(rd));
                }
            }
            return ds;
        }

        public List<SanPhamDTO> TimKiem(string tuKhoa, string maDM = "")
        {
            var ds = new List<SanPhamDTO>();
            string sql = @"SELECT sp.MaSP, sp.MaVach, sp.TenSP, sp.MaDM, dm.TenDM,
                                  sp.DonViTinh, sp.GiaNhap, sp.GiaBan, sp.SoLuongTon,
                                  sp.HanSuDung, sp.TrangThai
                           FROM SanPham sp
                           INNER JOIN DanhMucSanPham dm ON sp.MaDM = dm.MaDM
                           WHERE (sp.MaSP LIKE @kw OR sp.TenSP LIKE @kw OR sp.MaVach LIKE @kw)
                             AND (@maDM = '' OR sp.MaDM = @maDM)
                           ORDER BY sp.MaSP ASC";

            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kw", $"%{tuKhoa}%");
                cmd.Parameters.AddWithValue("@maDM", maDM);
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read()) ds.Add(DocDong(rd));
                }
            }
            return ds;
        }

        public string SinhMaTuDong()
        {
            string sql = "SELECT MaSP FROM SanPham ORDER BY MaSP DESC LIMIT 1";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                object? kq = cmd.ExecuteScalar();
                if (kq == null || kq == DBNull.Value) return "SP001";

                string maCu = kq.ToString()!;
                if (maCu.Length > 2 && int.TryParse(maCu.Substring(2), out int so))
                    return $"SP{(so + 1):D3}";
                return "SP001";
            }
        }

        public bool KiemTraTrungMaVach(string maVach, string maSPBoQua = "")
        {
            if (string.IsNullOrWhiteSpace(maVach)) return false;
            string sql = "SELECT COUNT(*) FROM SanPham WHERE MaVach = @maVach AND MaSP <> @maSP";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maVach", maVach.Trim());
                cmd.Parameters.AddWithValue("@maSP", maSPBoQua);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Them(SanPhamDTO sp)
        {
            string sql = @"INSERT INTO SanPham (MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, HanSuDung, TrangThai)
                           VALUES (@MaSP, @MaVach, @TenSP, @MaDM, @DonViTinh, @GiaNhap, @GiaBan, @SoLuongTon, @HanSuDung, @TrangThai)";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                GanThamSo(cmd, sp);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(SanPhamDTO sp)
        {
            string sql = @"UPDATE SanPham
                           SET MaVach = @MaVach, TenSP = @TenSP, MaDM = @MaDM, DonViTinh = @DonViTinh,
                               GiaNhap = @GiaNhap, GiaBan = @GiaBan, SoLuongTon = @SoLuongTon,
                               HanSuDung = @HanSuDung, TrangThai = @TrangThai
                           WHERE MaSP = @MaSP";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                GanThamSo(cmd, sp);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(string maSP)
        {
            string sql = "DELETE FROM SanPham WHERE MaSP = @MaSP";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void GanThamSo(MySqlCommand cmd, SanPhamDTO sp)
        {
            cmd.Parameters.AddWithValue("@MaSP", sp.MaSP);
            cmd.Parameters.AddWithValue("@MaVach", string.IsNullOrWhiteSpace(sp.MaVach) ? DBNull.Value : sp.MaVach.Trim());
            cmd.Parameters.AddWithValue("@TenSP", sp.TenSP.Trim());
            cmd.Parameters.AddWithValue("@MaDM", sp.MaDM);
            cmd.Parameters.AddWithValue("@DonViTinh", sp.DonViTinh.Trim());
            cmd.Parameters.AddWithValue("@GiaNhap", sp.GiaNhap);
            cmd.Parameters.AddWithValue("@GiaBan", sp.GiaBan);
            cmd.Parameters.AddWithValue("@SoLuongTon", sp.SoLuongTon);
            cmd.Parameters.AddWithValue("@HanSuDung", sp.HanSuDung.HasValue ? sp.HanSuDung.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@TrangThai", sp.TrangThai ? 1 : 0);
        }

        private SanPhamDTO DocDong(MySqlDataReader rd)
        {
            return new SanPhamDTO
            {
                MaSP = rd["MaSP"].ToString() ?? "",
                MaVach = rd["MaVach"] == DBNull.Value ? "" : rd["MaVach"].ToString()!,
                TenSP = rd["TenSP"].ToString() ?? "",
                MaDM = rd["MaDM"].ToString() ?? "",
                TenDM = rd["TenDM"].ToString() ?? "",
                DonViTinh = rd["DonViTinh"].ToString() ?? "Cái",
                GiaNhap = Convert.ToDecimal(rd["GiaNhap"]),
                GiaBan = Convert.ToDecimal(rd["GiaBan"]),
                SoLuongTon = Convert.ToInt32(rd["SoLuongTon"]),
                HanSuDung = rd["HanSuDung"] == DBNull.Value ? null : Convert.ToDateTime(rd["HanSuDung"]),
                TrangThai = Convert.ToBoolean(rd["TrangThai"])
            };
        }
    }
}