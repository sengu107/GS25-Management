using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using GS25Management.DTO;

namespace GS25Management.DAL
{
    public class PhieuNhapHangDAL
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["GS25DB"].ConnectionString;

        private MySqlConnection GetConnection() => new MySqlConnection(_connStr);

        public DataTable LayDanhSachPhieuNhap(string tuKhoa = "")
        {
            string sql = @"
                SELECT pn.MaPN, pn.NgayNhap, ncc.TenNCC, pn.MaNhanVien, pn.TongTien, pn.GhiChu
                FROM PhieuNhapHang pn
                INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                WHERE pn.MaPN LIKE @kw OR ncc.TenNCC LIKE @kw OR pn.MaNhanVien LIKE @kw
                ORDER BY pn.NgayNhap DESC";

            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kw", $"%{tuKhoa.Trim()}%");
                using (var da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable LayChiTietPhieuNhap(string maPN)
        {
            string sql = @"
                SELECT ct.MaSP, sp.TenSP, sp.DonViTinh, ct.SoLuong, ct.DonGiaNhap, ct.ThanhTien
                FROM ChiTietPhieuNhap ct
                INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaPN = @MaPN";

            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaPN", maPN);
                using (var da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public string SinhMaTuDong()
        {
            string sql = "SELECT MaPN FROM PhieuNhapHang ORDER BY MaPN DESC LIMIT 1";
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                conn.Open();
                object? kq = cmd.ExecuteScalar();
                if (kq == null || kq == DBNull.Value) return "PN001";

                string maCu = kq.ToString()!;
                if (maCu.StartsWith("PN") && int.TryParse(maCu.Substring(2), out int so))
                    return $"PN{(so + 1):D3}";
                return "PN001";
            }
        }

        public bool LuuPhieuNhap(PhieuNhapHangDTO pn, out string loi)
        {
            loi = "";
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlPN = @"INSERT INTO PhieuNhapHang (MaPN, NgayNhap, MaNCC, MaNhanVien, TongTien, GhiChu)
                                         VALUES (@MaPN, @NgayNhap, @MaNCC, @MaNhanVien, @TongTien, @GhiChu)";
                        using (var cmdPN = new MySqlCommand(sqlPN, conn, tran))
                        {
                            cmdPN.Parameters.AddWithValue("@MaPN", pn.MaPN);
                            cmdPN.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
                            cmdPN.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
                            cmdPN.Parameters.AddWithValue("@MaNhanVien", pn.MaNhanVien);
                            cmdPN.Parameters.AddWithValue("@TongTien", pn.TongTien);
                            cmdPN.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(pn.GhiChu) ? DBNull.Value : pn.GhiChu.Trim());
                            cmdPN.ExecuteNonQuery();
                        }

                        string sqlCT = @"INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, DonGiaNhap, ThanhTien)
                                         VALUES (@MaPN, @MaSP, @SoLuong, @DonGiaNhap, @ThanhTien)";
                        string sqlKho = @"UPDATE SanPham 
                                          SET SoLuongTon = SoLuongTon + @SoLuong, GiaNhap = @DonGiaNhap 
                                          WHERE MaSP = @MaSP";

                        foreach (var ct in pn.DanhSachChiTiet)
                        {
                            using (var cmdCT = new MySqlCommand(sqlCT, conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaPN", pn.MaPN);
                                cmdCT.Parameters.AddWithValue("@MaSP", ct.MaSP);
                                cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                cmdCT.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
                                cmdCT.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);
                                cmdCT.ExecuteNonQuery();
                            }

                            using (var cmdKho = new MySqlCommand(sqlKho, conn, tran))
                            {
                                cmdKho.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                cmdKho.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);
                                cmdKho.Parameters.AddWithValue("@MaSP", ct.MaSP);
                                cmdKho.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        loi = "Lỗi giao dịch nhập kho: " + ex.Message;
                        return false;
                    }
                }
            }
        }
    }
}