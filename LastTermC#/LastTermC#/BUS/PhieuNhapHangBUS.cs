using System;
using System.Data;
using System.Linq;
using GS25Management.DAL;
using GS25Management.DTO;

namespace GS25Management.BUS
{
    public class PhieuNhapHangBUS
    {
        private readonly PhieuNhapHangDAL _dal = new PhieuNhapHangDAL();

        public DataTable TraCuuPhieuNhap(string tuKhoa = "") => _dal.LayDanhSachPhieuNhap(tuKhoa);

        public DataTable LayChiTietPhieuNhap(string maPN) => _dal.LayChiTietPhieuNhap(maPN);

        public string SinhMaMoi() => _dal.SinhMaTuDong();

        public bool TaoPhieuNhap(PhieuNhapHangDTO pn, out string loi)
        {
            loi = "";
            if (string.IsNullOrWhiteSpace(pn.MaNCC))
            {
                loi = "Vui lòng chọn nhà cung cấp.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(pn.MaNhanVien))
            {
                loi = "Vui lòng nhập hoặc chọn mã nhân viên lập phiếu.";
                return false;
            }
            if (pn.DanhSachChiTiet == null || pn.DanhSachChiTiet.Count == 0)
            {
                loi = "Phiếu nhập phải có ít nhất 1 sản phẩm.";
                return false;
            }

            foreach (var ct in pn.DanhSachChiTiet)
            {
                if (ct.SoLuong <= 0)
                {
                    loi = $"Số lượng nhập của {ct.TenSP} phải lớn hơn 0.";
                    return false;
                }
                if (ct.DonGiaNhap <= 0)
                {
                    loi = $"Đơn giá nhập của {ct.TenSP} phải lớn hơn 0.";
                    return false;
                }
            }

            try
            {
                pn.MaPN = _dal.SinhMaTuDong();
                pn.NgayNhap = DateTime.Now;
                pn.TongTien = pn.DanhSachChiTiet.Sum(x => x.ThanhTien);

                return _dal.LuuPhieuNhap(pn, out loi);
            }
            catch (Exception ex)    // loi mo ket noi xay ra truoc khi vao transaction
            {
                loi = "Lỗi CSDL: " + ex.Message;
                return false;
            }
        }
    }
}