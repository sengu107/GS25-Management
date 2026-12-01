using System;
using System.Collections.Generic;
using System.Configuration;
using MySql.Data.MySqlClient;
using GS25Management.DTO;

namespace GS25Management.DAL
{
    public class NhaCungCapDAL
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["GS25DB"].ConnectionString;

        private MySqlConnection GetConnection() => new MySqlConnection(_connStr);

        public List<NhaCungCapDTO> LayDanhSach()
        {
            var ds = new List<NhaCungCapDTO>();
            string sql = "SELECT * FROM NhaCungCap ORDER BY MaNCC ASC";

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

        public List<NhaCungCapDTO> TimKiem(string tuKhoa)
        {
            var ds = new List<NhaCungCapDTO>();
            string sql = @"SELECT * FROM NhaCungCap
                           WHERE MaNCC LIKE @kw OR TenNCC LIKE @kw OR SoDienThoai LIKE @kw OR NguoiLienHe LIKE @kw
                           ORDER BY MaNCC ASC";

            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kw", $"%{tuKhoa}%");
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
            string sql = "SELECT MaNCC FROM NhaCungCap ORDER BY MaNCC DESC LIMIT 1";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                object? kq = cmd.ExecuteScalar();
                if (kq == null || kq == DBNull.Value) return "NCC001";

                string maCu = kq.ToString()!;
                if (maCu.Length > 3 && int.TryParse(maCu.Substring(3), out int so))
                    return $"NCC{(so + 1):D3}";
                return "NCC001";
            }
        }

        public bool KiemTraTrungSDT(string sdt, string maNCCBoQua = "")
        {
            string sql = "SELECT COUNT(*) FROM NhaCungCap WHERE SoDienThoai = @sdt AND MaNCC <> @maNCC";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sdt", sdt.Trim());
                cmd.Parameters.AddWithValue("@maNCC", maNCCBoQua);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Them(NhaCungCapDTO ncc)
        {
            string sql = @"INSERT INTO NhaCungCap (MaNCC, TenNCC, SoDienThoai, Email, DiaChi, NguoiLienHe, TrangThai)
                           VALUES (@MaNCC, @TenNCC, @SoDienThoai, @Email, @DiaChi, @NguoiLienHe, @TrangThai)";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                GanThamSo(cmd, ncc);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(NhaCungCapDTO ncc)
        {
            string sql = @"UPDATE NhaCungCap
                           SET TenNCC = @TenNCC, SoDienThoai = @SoDienThoai, Email = @Email,
                               DiaChi = @DiaChi, NguoiLienHe = @NguoiLienHe, TrangThai = @TrangThai
                           WHERE MaNCC = @MaNCC";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                GanThamSo(cmd, ncc);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(string maNCC)
        {
            string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private void GanThamSo(MySqlCommand cmd, NhaCungCapDTO ncc)
        {
            cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
            cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC.Trim());
            cmd.Parameters.AddWithValue("@SoDienThoai", ncc.SoDienThoai.Trim());
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(ncc.Email) ? DBNull.Value : ncc.Email.Trim());
            cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(ncc.DiaChi) ? DBNull.Value : ncc.DiaChi.Trim());
            cmd.Parameters.AddWithValue("@NguoiLienHe", string.IsNullOrWhiteSpace(ncc.NguoiLienHe) ? DBNull.Value : ncc.NguoiLienHe.Trim());
            cmd.Parameters.AddWithValue("@TrangThai", ncc.TrangThai ? 1 : 0);
        }

        private NhaCungCapDTO DocDong(MySqlDataReader rd)
        {
            return new NhaCungCapDTO
            {
                MaNCC = rd["MaNCC"].ToString() ?? "",
                TenNCC = rd["TenNCC"].ToString() ?? "",
                SoDienThoai = rd["SoDienThoai"].ToString() ?? "",
                Email = rd["Email"] == DBNull.Value ? "" : rd["Email"].ToString()!,
                DiaChi = rd["DiaChi"] == DBNull.Value ? "" : rd["DiaChi"].ToString()!,
                NguoiLienHe = rd["NguoiLienHe"] == DBNull.Value ? "" : rd["NguoiLienHe"].ToString()!,
                TrangThai = Convert.ToBoolean(rd["TrangThai"])
            };
        }
    }
}