using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;
using GS25Management.DTO;

namespace GS25Management.DAL
{
    public class DanhMucSanPhamDAL
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["GS25DB"].ConnectionString;

        // TRA CUU DANH MUC (theo ma hoac ten)
        public static DataTable TraCuuDanhMuc(string tuKhoa)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string sql = @"
                    SELECT MaDM, TenDM, MoTa
                    FROM DanhMucSanPham
                    WHERE MaDM LIKE @tuKhoa
                       OR TenDM LIKE @tuKhoa
                    ORDER BY MaDM";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tuKhoa", "%" + (tuKhoa ?? "") + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // SINH MA DANH MUC MOI: DM001, DM002, ...
        public static string TaoMaMoi()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT IFNULL(MAX(CAST(SUBSTRING(MaDM, 3) AS UNSIGNED)), 0) + 1 FROM DanhMucSanPham";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    return "DM" + Convert.ToInt32(cmd.ExecuteScalar()).ToString("000");
                }
            }
        }

        // 1. THEM DANH MUC
        public static bool ThemDanhMuc(DanhMucSanPhamDTO dm, out string loi)
        {
            return ThucThi(@"
                INSERT INTO DanhMucSanPham (MaDM, TenDM, MoTa)
                VALUES (@ma, @ten, @moTa)", dm, out loi);
        }

        // 2. CAP NHAT DANH MUC
        public static bool CapNhatDanhMuc(DanhMucSanPhamDTO dm, out string loi)
        {
            return ThucThi(@"
                UPDATE DanhMucSanPham
                SET TenDM = @ten, MoTa = @moTa
                WHERE MaDM = @ma", dm, out loi);
        }

        // 3. XOA DANH MUC
        public static bool XoaDanhMuc(string maDM, out string loi)
        {
            return ThucThi("DELETE FROM DanhMucSanPham WHERE MaDM = @ma", new DanhMucSanPhamDTO { MaDM = maDM }, out loi);
        }

        private static bool ThucThi(string sql, DanhMucSanPhamDTO dm, out string loi)
        {
            loi = "";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", dm.MaDM);
                        cmd.Parameters.AddWithValue("@ten", dm.TenDM);
                        cmd.Parameters.AddWithValue("@moTa", (object?)dm.MoTa ?? DBNull.Value);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            loi = "Không tìm thấy danh mục " + dm.MaDM + ".";
                            return false;
                        }
                    }

                    return true;
                }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    loi = "Không thể xóa: danh mục này đang có sản phẩm thuộc về nó.";
                    return false;
                }
                catch (Exception ex)
                {
                    loi = ex.Message;
                    return false;
                }
            }
        }
    }
}