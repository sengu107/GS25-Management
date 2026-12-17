
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DAL;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    public partial class frmPOS : Form
    {


        private readonly SanPhamBUS _sanPhamBUS = new();
        private readonly BindingList<CartItem> _gioHang = new();
        private readonly BindingSource _cartSource = new();

        private readonly Label _lblTongTien = new();
        private readonly Label _lblSoLuong = new();

        private readonly List<string> _danhSachMaGG = new();
        private readonly List<MaGiamGiaDTO> _maGGDaApDung = new();

        private TextBox txtDangNhap;
        private string _soDienThoaiKhachHang = "";
        private string _phuongThucThanhToan = "Tiền mặt";

        // Tổng số tiền đang được giảm cho hóa đơn hiện tại.
        private decimal _tienGiam = 0;

        // Dữ liệu sản phẩm trong giỏ hàng đang thanh toán.

        private sealed class CartItem
        {
            public string MaSP { get; set; } = "";
            public string TenSP { get; set; } = "";
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public int TonKho { get; set; }

            public decimal ThanhTien => SoLuong * DonGia;
        }

        // Khởi tạo giao diện và phân quyền khi mở form.

        public frmPOS()
        {
            InitializeComponent();
            TaiTatCaHoaDon();
            CauHinhGiaoDienPOS();
            GanSuKien();

            // Bàn phím số chỉ nhập vào ô đang được bấm/focus.
            txtTimKiemSP.Enter += (_, _) => txtDangNhap = txtTimKiemSP;
            txtTimKiemSP.Click += (_, _) => txtDangNhap = txtTimKiemSP;
            txtSodienthoai.Enter += (_, _) => txtDangNhap = txtSodienthoai;
            txtSodienthoai.Click += (_, _) => txtDangNhap = txtSodienthoai;
            btnSodienthoai.Click += btnSodienthoai_Click;
            btnXoamotso.Click += (_, _) => XoaSoLuong(false);
            btnXoaTat.Click += (_, _) => XoaSoLuong(true);
            btnXoahoadon.Click += btnXoahoadon_Click;

            // Phân quyền: thu ngân chỉ được bán hàng, không xóa/hủy hóa đơn và không xem báo cáo doanh thu.
            bool laAdmin = TaiKhoanBUS.TaiKhoanHienTai?.LaAdmin == true;
            btnXoahoadon.Enabled = laAdmin;
            btnXoaHoaDonHoanSP.Enabled = laAdmin;
            if (!laAdmin) tabControl1.TabPages.Remove(tpThongkebaocao);
        }

        public void ChonTab(bool hoaDon) => tabControl1.SelectedTab = hoaDon ? tpHoaDon : tpBanHang;

        // Chuyển form POS sang tab Thống kê - Báo cáo.
        public void ChonTabBaoCao() => tabControl1.SelectedTab = tpThongkebaocao;

        private void btnXoahoadon_Click(object sender, EventArgs e)
        {
            if (dgvDanhsachhoadon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!");
                return;
            }

            int maHD = Convert.ToInt32(
                dgvDanhsachhoadon.CurrentRow
                .Cells["MaHoaDon"].Value);

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn #{maHD}?\n\n" +
                "Lưu ý: Số lượng sản phẩm sẽ KHÔNG được hoàn lại kho.",
                "Xác nhận xóa hóa đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            bool ok = HoaDonBanHangBUS.XoaHoaDon(
                maHD,
                out string loi);

            if (ok)
            {
                MessageBox.Show("Xóa hóa đơn thành công!");

                TraCuuHoaDon();
                rtbChitiethoadon.Clear();
            }
            else
            {
                MessageBox.Show(
                    "Xóa hóa đơn thất bại: " + loi,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void XoaSoLuong(bool xoaHet)
        {
            // C và ⌫ hoạt động trên dòng giỏ hàng đang được chọn,
            // không phụ thuộc vào ô số lượng đang trở thành ô hiện hành.
            if (dtvSanPhamtrongHoaDon.CurrentRow == null ||
                _gioHang.Count == 0)
                return;

            int idx = dtvSanPhamtrongHoaDon.CurrentRow.Index;

            if (idx < 0 || idx >= _gioHang.Count)
                return;

            var item = _gioHang[idx];

            if (xoaHet)
            {
                item.SoLuong = 0;
            }
            else
            {
                string soLuongHienTai = item.SoLuong.ToString();
                item.SoLuong = soLuongHienTai.Length > 1
                    ? int.Parse(soLuongHienTai.Substring(0, soLuongHienTai.Length - 1))
                    : 0;
            }

            _cartSource.ResetBindings(false);
            CapNhatTongTien();
        }
        private void btnSodienthoai_Click(object sender, EventArgs e)
        {
            string sdt = txtSodienthoai.Text.Trim();

            if (string.IsNullOrEmpty(sdt))
            {
                _soDienThoaiKhachHang = "";
                MessageBox.Show("Đã chọn khách vãng lai!");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!");
                return;
            }

            _soDienThoaiKhachHang = sdt;

            MessageBox.Show("Đã thêm SĐT vào hóa đơn!");
        }
        private void CauHinhGiaoDienPOS()
        {

            // Danh sách sản phẩm trong kho
            dtvSanPhamtrongKhoHang.AutoGenerateColumns = true;
            dtvSanPhamtrongKhoHang.ReadOnly = true;
            dtvSanPhamtrongKhoHang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dtvSanPhamtrongKhoHang.MultiSelect = false;
            dtvSanPhamtrongKhoHang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Giỏ hàng
            dtvSanPhamtrongHoaDon.AutoGenerateColumns = true;
            dtvSanPhamtrongHoaDon.ReadOnly = true;
            dtvSanPhamtrongHoaDon.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dtvSanPhamtrongHoaDon.MultiSelect = false;
            dtvSanPhamtrongHoaDon.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            _cartSource.DataSource = _gioHang;
            dtvSanPhamtrongHoaDon.DataSource = _cartSource;

            // Label tổng tiền
            _lblTongTien.AutoSize = true;
            _lblTongTien.Font = new Font(
                "Segoe UI", 15, FontStyle.Bold);
            _lblTongTien.ForeColor = Color.DarkGreen;
            _lblTongTien.Location = new Point(dtvSanPhamtrongHoaDon.Left, dtvSanPhamtrongHoaDon.Bottom + LogicalToDeviceUnits(6));
            _lblTongTien.Text = "Tổng thanh toán: 0 đ";

            tpBanHang.Controls.Add(_lblTongTien);

            // Label số lượng
            _lblSoLuong.AutoSize = true;
            _lblSoLuong.Location = new Point(dtvSanPhamtrongHoaDon.Left + 2, dtvSanPhamtrongHoaDon.Bottom + LogicalToDeviceUnits(36));
            _lblSoLuong.Text = "Số mặt hàng: 0";

            tpBanHang.Controls.Add(_lblSoLuong);

            // ComboBox tra cứu hóa đơn
            cbtracuutheo.Items.Clear();
            cbtracuutheo.Items.Add(
                "Mã hóa đơn / SĐT / NV");
            cbtracuutheo.SelectedIndex = 0;

            // Bàn phím số
            foreach (var btn in new[]
                {
                    btnso0, btnso1, btnso2, btnso3, btnso4,
                    btnso5, btnso6, btnso7, btnso8, btnso9
                })
            {
                btn.Click += (_, _) =>
                {
                    string so = btn.Text;

                    // 1. Nếu ô tìm kiếm hoặc ô SĐT vừa được kích hoạt,
                    // bàn phím cảm ứng sẽ tiếp tục nhập số vào ô đó.
                    if (txtDangNhap != null &&
                        !txtDangNhap.IsDisposed)
                    {
                        int viTri = txtDangNhap.SelectionStart;

                        txtDangNhap.Text =
                            txtDangNhap.Text.Insert(viTri, so);

                        txtDangNhap.SelectionStart = viTri + so.Length;

                        txtDangNhap.Focus();
                        return;
                    }

                    // 2. Nếu đang chọn dòng trong giỏ hàng, bàn phím số sẽ nhập số lượng.
                    if (dtvSanPhamtrongHoaDon.CurrentRow != null &&
                        _gioHang.Count > 0)
                    {
                        TangSoLuong(int.Parse(so));
                        return;
                    }

                    // 3. Mặc định: tăng số lượng của sản phẩm đang chọn.
                    TangSoLuong(int.Parse(so));
                };
            }
            // Phương thức thanh toán
            btnTienMat.Click += (_, _) =>
                ChonPhuongThuc("Tiền mặt", btnTienMat);

            btnQRcode.Click += (_, _) =>
                ChonPhuongThuc("QR", btnQRcode);

            btnTheNganHang.Click += (_, _) =>
                ChonPhuongThuc("Thẻ ngân hàng", btnTheNganHang);

            ChonPhuongThuc("Tiền mặt", btnTienMat); // Tô đậm phương thức thanh toán mặc định.

            // Khoảng ngày thống kê mặc định
            dtpTuNgay.Value = new DateTime(
                DateTime.Now.Year,
                DateTime.Now.Month,
                1);

            dtpDenNgay.Value = DateTime.Today;

            // Danh sách hóa đơn
            dgvDanhsachhoadon.AutoGenerateColumns = true;
            dgvDanhsachhoadon.ReadOnly = true;
            dgvDanhsachhoadon.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvDanhsachhoadon.MultiSelect = false;
            dgvDanhsachhoadon.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        // =========================================================
        // GÁN SỰ KIỆN CHO CÁC NÚT VÀ BẢNG DỮ LIỆU
        // =========================================================
        private void GanSuKien()
        {
            Load += (_, _) => TaiDanhSachSanPham();

            // Chức năng M7: Bán hàng và thanh toán POS.
            btnTimKiem.Click += (_, _) =>
            {
                txtDangNhap = txtTimKiemSP;
                txtTimKiemSP.Focus();
                TaiDanhSachSanPham(txtTimKiemSP.Text.Trim());
            };

            txtTimKiemSP.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    TaiDanhSachSanPham(
                        txtTimKiemSP.Text.Trim());

                    e.SuppressKeyPress = true;
                }
            };

            dtvSanPhamtrongKhoHang.CellDoubleClick += (_, _) =>
            {
                txtDangNhap = null;
                ThemSanPhamDangChon();
            };

            btnThemSP.Click += (_, _) =>
            {
                txtDangNhap = null;
                ThemSanPhamDangChon();
            };

            btnXoaSP.Click += (_, _) =>
                XoaSanPhamDangChon();

            btnThanhToan.Click += (_, _) =>
                ThanhToan();

            btnMaGiamGia.Click += (_, _) =>
                ApDungMaGiamGia();

            // Chức năng M8: Tra cứu, hủy và in hóa đơn.
            btnTraCuuHoaDon.Click += (_, _) =>
                TraCuuHoaDon();

            btnXoaHoaDonHoanSP.Click += (_, _) =>
                HuyHoaDon();

            btnInHoaDon.Click += (_, _) =>
                InHoaDon();

            dtvSanPhamtrongHoaDon.SelectionChanged += (_, _) =>
            {
                txtDangNhap = null;
            };

            dgvDanhsachhoadon.SelectionChanged += (_, _) =>
            {
                if (dgvDanhsachhoadon.CurrentRow != null &&
                    dgvDanhsachhoadon.CurrentRow.Cells["MaHoaDon"].Value != null)
                {
                    int maHD = Convert.ToInt32(
                        dgvDanhsachhoadon.CurrentRow
                        .Cells["MaHoaDon"].Value);

                    XemChiTietHoaDonTuDong(maHD);
                }
            };
            

            // Chức năng M9: Thống kê và xuất báo cáo.
            btnThongKe.Click += (_, _) => ThongKe();

            // Thống kê ngày
            button1.Click += (_, _) =>
            {
                dtpTuNgay.Value = DateTime.Today;
                dtpDenNgay.Value = DateTime.Today;
                ThongKe();
            };

            // Thống kê tháng
            button2.Click += (_, _) =>
            {
                dtpTuNgay.Value = new DateTime(
                    DateTime.Now.Year,
                    DateTime.Now.Month,
                    1);

                dtpDenNgay.Value = DateTime.Today;
                ThongKe();
            };

            // Thống kê năm
            button3.Click += (_, _) =>
            {
                dtpTuNgay.Value = new DateTime(
                    DateTime.Now.Year, 1, 1);

                dtpDenNgay.Value = DateTime.Today;
                ThongKe();
            };

            btnXUATCSV.Click += (_, _) => XuatCSV();
            btnXuatEXCEL.Click += (_, _) => XuatExcel();
        }

        // =========================================================
        // M7 - BÁN HÀNG (POS)
        // =========================================================

        // Tải danh sách sản phẩm hoặc lọc theo từ khóa nhập vào.

        private void TaiDanhSachSanPham(string tuKhoa = "")
        {
            var ds = string.IsNullOrEmpty(tuKhoa)
                ? _sanPhamBUS.LayDanhSach()
                : _sanPhamBUS.TimKiem(tuKhoa);

            var hienThi = ds.Select(sp => new
            {
                sp.MaSP,
                sp.TenSP,
                GiaBan = sp.GiaBan.ToString("N0") + " đ",
                TonKho = sp.SoLuongTon
            }).ToList();

            dtvSanPhamtrongKhoHang.DataSource = hienThi;
        }
        private void TaiTatCaHoaDon()
        {
            try
            {
                txttracuuMahoadon.Clear();

                DataTable dt = HoaDonBanHangBUS.TraCuuHoaDon("");

                dgvDanhsachhoadon.DataSource = dt;

                rtbChitiethoadon.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách hóa đơn: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        // Thêm sản phẩm đang chọn vào giỏ hàng và kiểm tra tồn kho.
        private void ThemSanPhamDangChon()
        {
            if (dtvSanPhamtrongKhoHang.CurrentRow == null)
                return;

            string maSP =
                dtvSanPhamtrongKhoHang.CurrentRow
                .Cells["MaSP"].Value?.ToString() ?? "";

            string tenSP =
                dtvSanPhamtrongKhoHang.CurrentRow
                .Cells["TenSP"].Value?.ToString() ?? "";

            string giaStr =
                dtvSanPhamtrongKhoHang.CurrentRow
                .Cells["GiaBan"].Value?.ToString()
                ?.Replace(" đ", "")
                .Replace(",", "")
                .Replace(".", "") ?? "0";

            int tonKho = Convert.ToInt32(
                dtvSanPhamtrongKhoHang.CurrentRow
                .Cells["TonKho"].Value);

            decimal gia = decimal.Parse(
                giaStr, CultureInfo.InvariantCulture);

            if (tonKho <= 0)
            {
                MessageBox.Show(
                    "Sản phẩm đã hết hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var existing = _gioHang.FirstOrDefault(
                c => c.MaSP == maSP);

            if (existing != null)
            {
                if (existing.SoLuong >= tonKho)
                {
                    MessageBox.Show(
                        $"Chỉ còn {tonKho} sản phẩm trong kho.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                existing.SoLuong++;
            }
            else
            {
                _gioHang.Add(new CartItem
                {
                    MaSP = maSP,
                    TenSP = tenSP,
                    SoLuong = 1,
                    DonGia = gia,
                    TonKho = tonKho
                });
            }

            _cartSource.ResetBindings(false);
            CapNhatTongTien();
        }

        // Xóa sản phẩm khỏi giỏ hàng theo dòng đang chọn.
        private void XoaSanPhamDangChon()
        {
            if (dtvSanPhamtrongHoaDon.CurrentRow == null ||
                _gioHang.Count == 0)
                return;

            int idx =
                dtvSanPhamtrongHoaDon.CurrentRow.Index;

            if (idx >= 0 && idx < _gioHang.Count)
            {
                _gioHang.RemoveAt(idx);

                _cartSource.ResetBindings(false);
                CapNhatTongTien();
            }
        }

        // Nhập số lượng mới bằng các nút số trên giao diện POS.
        private void TangSoLuong(int chuSo)
        {
            if (dtvSanPhamtrongHoaDon.CurrentRow == null ||
                _gioHang.Count == 0)
                return;

            int idx =
                dtvSanPhamtrongHoaDon.CurrentRow.Index;

            if (idx < 0 || idx >= _gioHang.Count)
                return;

            var item = _gioHang[idx];

            int soLuongMoi =
                item.SoLuong * 10 + chuSo;

            if (soLuongMoi > item.TonKho)
            {
                MessageBox.Show(
                    $"Chỉ còn {item.TonKho} trong kho.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (soLuongMoi <= 0)
                soLuongMoi = chuSo;

            item.SoLuong = soLuongMoi;

            _cartSource.ResetBindings(false);
            CapNhatTongTien();
        }

        // Chọn phương thức thanh toán và cập nhật trạng thái nút.
        private void ChonPhuongThuc(
            string phuongThuc,
            Button buttonDuocChon)
        {
            _phuongThucThanhToan = phuongThuc;

            foreach (var btn in new[]
            {
                btnTienMat,
                btnQRcode,
                btnTheNganHang
            })
            {
                btn.BackColor =
                    btn == buttonDuocChon
                    ? Color.LightGreen
                    : Color.Chartreuse;
            }
        }

        // =========================================================
        // ÁP DỤNG MÃ GIẢM GIÁ
        // =========================================================

        private void ApDungMaGiamGia()
        {
            string ma = txtNhapMaGiamGia.Text
                .Trim()
                .ToUpperInvariant();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show(
                    "Vui lòng nhập mã giảm giá.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_gioHang.Count == 0)
            {
                MessageBox.Show(
                    "Giỏ hàng đang trống.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_danhSachMaGG.Contains(ma, StringComparer.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Mã giảm giá này đã được áp dụng.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MaGiamGiaDTO? maGG =
                MaGiamGiaDAL.LayMaGiamGia(ma);

            if (maGG == null)
            {
                MessageBox.Show(
                    $"Mã giảm giá '{ma}' không tồn tại.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!maGG.TrangThai)
            {
                MessageBox.Show(
                    $"Mã '{ma}' hiện không hoạt động.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            DateTime now = DateTime.Now;

            if (now < maGG.NgayBatDau ||
                now > maGG.NgayKetThuc)
            {
                MessageBox.Show(
                    $"Mã '{ma}' đã hết hạn hoặc chưa có hiệu lực.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (maGG.SoLuongDaSuDung >= maGG.SoLuong)
            {
                MessageBox.Show(
                    $"Mã '{ma}' đã hết lượt sử dụng.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if ((maGG.LoaiGiamGia == "PhanTram" &&
                 (maGG.GiaTriGiam <= 0 || maGG.GiaTriGiam > 100)) ||
                (maGG.LoaiGiamGia == "SoTien" && maGG.GiaTriGiam <= 0) ||
                (maGG.LoaiGiamGia != "PhanTram" &&
                 maGG.LoaiGiamGia != "SoTien"))
            {
                MessageBox.Show(
                    $"Loại hoặc giá trị giảm của mã '{ma}' không hợp lệ.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            decimal tongTien = _gioHang.Sum(c => c.ThanhTien);

            if (tongTien < maGG.DonToiThieu)
            {
                MessageBox.Show(
                    $"Đơn hàng cần tối thiểu {maGG.DonToiThieu:N0} đ để dùng mã '{ma}'.",
                    "Chưa đủ điều kiện",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal tienGiam = TinhTienGiam(maGG, tongTien, _tienGiam);

            if (tienGiam <= 0)
            {
                MessageBox.Show(
                    $"Không thể áp dụng mã giảm giá '{ma}' cho hóa đơn này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            _danhSachMaGG.Add(ma);
            _maGGDaApDung.Add(maGG);
            CapNhatTongTien();

            txtNhapMaGiamGia.Clear();

            MessageBox.Show(
                $"Áp dụng thành công! Giảm {tienGiam:N0} đ",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // =========================================================
        // CẬP NHẬT TỔNG TIỀN
        // =========================================================

        private static decimal TinhTienGiam(
            MaGiamGiaDTO maGG,
            decimal tongTien,
            decimal tongTienGiam)
        {
            if (tongTien < maGG.DonToiThieu)
            {
                return 0;
            }

            decimal tienGiam = maGG.LoaiGiamGia == "PhanTram"
                ? tongTien * maGG.GiaTriGiam / 100
                : maGG.GiaTriGiam;

            if (maGG.GiamToiDa.HasValue)
            {
                tienGiam = Math.Min(tienGiam, maGG.GiamToiDa.Value);
            }

            return Math.Min(tienGiam, Math.Max(0, tongTien - tongTienGiam));
        }

        private void CapNhatTongTien()
        {
            decimal tong = _gioHang.Sum(c => c.ThanhTien);
            _tienGiam = 0;

            foreach (MaGiamGiaDTO maGG in _maGGDaApDung)
            {
                _tienGiam += TinhTienGiam(maGG, tong, _tienGiam);
            }

            lblthongtinmagiamgia.Text = _danhSachMaGG.Count == 0
                ? ""
                : string.Join(", ", _danhSachMaGG) +
                  $"  →  Giảm: {_tienGiam:N0} đ";

            decimal thanhToan = Math.Max(0, tong - _tienGiam);

            _lblTongTien.Text =
                $"Tổng thanh toán: {thanhToan:N0} đ" +
                (_tienGiam > 0
                    ? $"  (giảm {_tienGiam:N0} đ)"
                    : "");

            _lblSoLuong.Text =
                $"Số mặt hàng: {_gioHang.Count}  |  " +
                $"SL: {_gioHang.Sum(c => c.SoLuong)}";
        }

        // =========================================================
        // THANH TOÁN
        // =========================================================

        private void ThanhToan()
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show(
                    "Giỏ hàng đang trống.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var tk = TaiKhoanBUS.TaiKhoanHienTai;



            if (tk == null || string.IsNullOrWhiteSpace(tk.MaNV))
            {
                MessageBox.Show("Không xác định được nhân viên đăng nhập!");
                return;
            }

            string maNV = tk.MaNV;
            decimal tongTien =
                _gioHang.Sum(c => c.ThanhTien);

            decimal thanhToan =
                Math.Max(0, tongTien - _tienGiam);

            var confirm = MessageBox.Show(
                $"Thanh toán {thanhToan:N0} đ bằng {_phuongThucThanhToan}?\n" +
                $"({_gioHang.Sum(c => c.SoLuong)} sản phẩm)",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            var hd = new HoaDonBanHangDTO
            {
                NgayLap = DateTime.Now,
                MaNhanVien = maNV,
                TongTien = tongTien,
                TienGiam = _tienGiam,
                ThanhTien = thanhToan,
                TrangThai = "Đã thanh toán",
                GhiChu = _phuongThucThanhToan,
                SoDienThoaiKhachHang = _soDienThoaiKhachHang
            };

            var chiTiet = _gioHang.Select(c =>
                new ChiTietHoaDonDTO(
                    c.MaSP,
                    c.TenSP,
                    c.SoLuong,
                    c.DonGia,
                    0
                )).ToList();

            bool ok = HoaDonBanHangBUS.LapHoaDon(
                hd,
                chiTiet,
                _danhSachMaGG,
                out string loi);

            if (ok)
            {
                // DAL đã trừ lượt sử dụng mã giảm giá trong cùng transaction
                // với khi lập hóa đơn. Không thực hiện trừ lượt lần thứ hai ở đây.

                MessageBox.Show(
                    $"Thanh toán thành công!\nTổng: {hd.ThanhTien:N0} đ",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                XoaGioHang();
                TraCuuHoaDon();
            }
            else
            {
                MessageBox.Show(
                    "Lỗi: " + loi,
                    "Lỗi thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // XÓA GIỎ HÀNG
        // =========================================================

        private void XoaGioHang()
        {
            _gioHang.Clear();
            _danhSachMaGG.Clear();
            _maGGDaApDung.Clear();
            _tienGiam = 0;
            _soDienThoaiKhachHang = "";
            txtSodienthoai.Clear();
            lblthongtinmagiamgia.Text = "";
            txtNhapMaGiamGia.Clear();
            txtDangNhap = null;
            _cartSource.ResetBindings(false);

            CapNhatTongTien();

            // Làm mới tồn kho sau thanh toán
            TaiDanhSachSanPham();
        }

        // =========================================================
        // M8 - QUẢN LÝ HÓA ĐƠN
        // =========================================================

        // Tra cứu hóa đơn theo mã, số điện thoại hoặc nhân viên.
        private void TraCuuHoaDon()
        {
            string tuKhoa =
                txttracuuMahoadon.Text.Trim();

            DataTable dt =
                HoaDonBanHangBUS.TraCuuHoaDon(tuKhoa);

            dgvDanhsachhoadon.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                rtbChitiethoadon.Text =
                    "(Không tìm thấy hóa đơn)";
            }
        }

        // Xem chi tiết hóa đơn đang được chọn trong danh sách.
        private void XemChiTietHoaDon()
        {
            if (dgvDanhsachhoadon.CurrentRow == null)
                return;

            int maHD = Convert.ToInt32(
                dgvDanhsachhoadon.CurrentRow
                .Cells["MaHoaDon"].Value);

            XemChiTietHoaDonTuDong(maHD);
        }

        // Tải chi tiết hóa đơn
        private void XemChiTietHoaDonTuDong(int maHoaDon)
        {
            try
            {
                DataTable dt =
                    HoaDonBanHangDAL.LayChiTietHoaDon(maHoaDon);

                DataTable hdRow =
                    HoaDonBanHangDAL.LayHoaDonTheoMa(maHoaDon);

                var sb = new StringBuilder();

                sb.AppendLine(
                    "═══════════════════════════════════════");

                sb.AppendLine($"  HÓA ĐƠN #{maHoaDon}");

                sb.AppendLine(
                    "═══════════════════════════════════════");

                if (hdRow != null && hdRow.Rows.Count > 0)
                {
                    var r = hdRow.Rows[0];

                    sb.AppendLine(
                        $"Ngày lập   : {Convert.ToDateTime(r["NgayLap"]):dd/MM/yyyy HH:mm}");

                    sb.AppendLine(
                        $"Nhân viên  : {r["MaNhanVien"]}");

                    sb.AppendLine(
                        $"SĐT KH     : {r["SoDienThoaiKhachHang"]}");

                    sb.AppendLine(
                        $"Trạng thái : {r["TrangThai"]}");

                    sb.AppendLine(
                        $"Ghi chú    : {r["GhiChu"]}");

                    sb.AppendLine(
                        "───────────────────────────────────────");
                }

                sb.AppendLine(
                    $"{"Sản phẩm",-24} {"SL",4} {"Đơn giá",12} {"T.Tiền",12}");

                sb.AppendLine(
                    "───────────────────────────────────────");

                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        // TenSP là dữ liệu tên sản phẩm được DAL cung cấp.
                        string ten =
                            row["TenSP"]?.ToString() ?? "";

                        int sl =
                            Convert.ToInt32(row["SoLuong"]);

                        decimal dg =
                            Convert.ToDecimal(row["DonGia"]);

                        decimal tt =
                            Convert.ToDecimal(row["ThanhTien"]);

                        sb.AppendLine(
                            $"{ten,-24} {sl,4} {dg,12:N0} {tt,12:N0}");
                    }
                }

                if (hdRow != null && hdRow.Rows.Count > 0)
                {
                    var r = hdRow.Rows[0];

                    decimal tong =
                        Convert.ToDecimal(r["TongTien"]);

                    decimal giam =
                        Convert.ToDecimal(r["TienGiam"]);

                    decimal thanh =
                        Convert.ToDecimal(r["ThanhTien"]);

                    sb.AppendLine(
                        "───────────────────────────────────────");

                    sb.AppendLine(
                        $"{"Tổng tiền:",-30} {tong,12:N0} đ");

                    if (giam > 0)
                    {
                        sb.AppendLine(
                            $"{"Giảm giá:",-30} -{giam,11:N0} đ");
                    }

                    sb.AppendLine(
                        $"{"THANH TOÁN:",-30} {thanh,12:N0} đ");
                }

                sb.AppendLine(
                    "═══════════════════════════════════════");

                rtbChitiethoadon.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                rtbChitiethoadon.Text =
                    "Lỗi tải chi tiết: " + ex.Message;
            }
        }

        // Hủy hóa đơn đã thanh toán và hoàn số lượng sản phẩm về kho.
        private void HuyHoaDon()
        {
            if (dgvDanhsachhoadon.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần hủy.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int maHD = Convert.ToInt32(
                dgvDanhsachhoadon.CurrentRow
                .Cells["MaHoaDon"].Value);

            var confirm = MessageBox.Show(
                $"Hủy hóa đơn #{maHD} và hoàn lại tồn kho?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            bool ok =
                HoaDonBanHangBUS.XoaHoaDonHoanHang(
                    maHD,
                    out string loi);

            if (ok)
            {
                MessageBox.Show(
                    $"Đã hủy hóa đơn #{maHD} và hoàn tồn kho.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TraCuuHoaDon();
            }
            else
            {
                MessageBox.Show(
                    "Lỗi: " + loi,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // IN HÓA ĐƠN
        // =========================================================

        private void InHoaDon()
        {
            if (dgvDanhsachhoadon.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn hóa đơn cần in.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(rtbChitiethoadon.Text))
                XemChiTietHoaDon();

            using var pd =
                new System.Drawing.Printing.PrintDocument();

            string content = rtbChitiethoadon.Text;

            pd.PrintPage += (_, e) =>
            {
                e.Graphics!.DrawString(
                    content,
                    new Font("Courier New", 9),
                    Brushes.Black,
                    e.MarginBounds);
            };

            using var preview =
                new System.Windows.Forms.PrintPreviewDialog
                {
                    Document = pd
                };

            preview.ShowDialog(this);
        }

        // =========================================================
        // M9 - THỐNG KÊ VÀ BÁO CÁO
        // =========================================================

        private void ThongKe()
        {
            // Chuẩn hóa hai mốc ngày để lấy dữ liệu trong khoảng cần thống kê.
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Từ ngày phải nhỏ hơn hoặc bằng đến ngày.",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // Lấy dữ liệu thống kê từ lớp DAL chuyên trách báo cáo.
                DataTable dtDT =
                    BaoCaoDAL.ThongKeDoanhThu(
                        tuNgay,
                        denNgay);

                DataTable dtTop =
                    BaoCaoDAL.TopSanPhamBanChay(
                        tuNgay,
                        denNgay,
                        10);

                // Đưa dữ liệu doanh thu và top sản phẩm lên các bảng.
                dgvDoanhThu.DataSource = dtDT;
                dgvTopSanPham.DataSource = dtTop;

                // Tính tổng doanh thu trong khoảng thời gian đã chọn.
                decimal tongDT =
                    dtDT.Rows.Count > 0
                    ? dtDT.AsEnumerable()
                        .Sum(r => Convert.ToDecimal(r["DoanhThu"]))
                    : 0;

                // Tính tổng số hóa đơn trong khoảng thời gian đã chọn.
                int soHD =
                    dtDT.Rows.Count > 0
                    ? dtDT.AsEnumerable()
                        .Sum(r => Convert.ToInt32(r["SoHoaDon"]))
                    : 0;

                // Tính giá trị trung bình của mỗi hóa đơn.
                decimal trungBinh =
                    soHD > 0 ? tongDT / soHD : 0;

                // Tính tổng số lượng sản phẩm có trong danh sách bán chạy.
                int soDaBan =
                    dtTop.Rows.Count > 0
                    ? dtTop.AsEnumerable()
                        .Sum(r => Convert.ToInt32(r["TongSoLuong"]))
                    : 0;

                // Cập nhật các chỉ số tổng hợp lên giao diện.
                lblsotongdoanhthu.Text =
                    tongDT.ToString("N0") + " đ";

                lblSoHoaDonDaBan.Text =
                    soHD.ToString();

                lblgiatritbtrenhoadon.Text =
                    trungBinh.ToString("N0") + " đ";

                lblsospdaban.Text =
                    soDaBan.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thống kê: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // XUẤT CSV
        // =========================================================

        private void XuatCSV()
        {
            if (dgvDoanhThu.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có dữ liệu để xuất.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName =
                    $"DoanhThu_{dtpTuNgay.Value:yyyyMMdd}_{dtpDenNgay.Value:yyyyMMdd}.csv"
            };

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var sb = new StringBuilder();

                // Ghi dòng tiêu đề cột của bảng doanh thu.
                sb.AppendLine(
                    string.Join(",",
                        dgvDoanhThu.Columns
                        .Cast<DataGridViewColumn>()
                        .Select(c => $"\"{c.HeaderText}\"")));

                // Ghi từng dòng dữ liệu doanh thu, bỏ qua dòng mới trống.
                foreach (DataGridViewRow row in dgvDoanhThu.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        sb.AppendLine(
                            string.Join(",",
                                row.Cells
                                .Cast<DataGridViewCell>()
                                .Select(c => $"\"{c.Value}\"")));
                    }
                }

                File.WriteAllText(
                    dlg.FileName,
                    sb.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Xuất CSV thành công!\n" + dlg.FileName,
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xuất CSV: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // XUẤT EXCEL
        // =========================================================

        private void XuatExcel()
        {
            if (dgvDoanhThu.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có dữ liệu để xuất.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter =
                    "Excel CSV (*.csv)|*.csv|" +
                    "HTML Spreadsheet (*.xls)|*.xls",

                FileName =
                    $"BaoCao_{dtpTuNgay.Value:yyyyMMdd}_{dtpDenNgay.Value:yyyyMMdd}"
            };

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                if (dlg.FilterIndex == 1)
                {
                    // Xuất CSV với UTF-8 BOM để Excel hiển thị đúng tiếng Việt.
                    var sb = new StringBuilder();

                    sb.AppendLine(
                        string.Join(",",
                            dgvDoanhThu.Columns
                            .Cast<DataGridViewColumn>()
                            .Select(c => $"\"{c.HeaderText}\"")));

                    foreach (DataGridViewRow row in dgvDoanhThu.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            sb.AppendLine(
                                string.Join(",",
                                    row.Cells
                                    .Cast<DataGridViewCell>()
                                    .Select(c => $"\"{c.Value}\"")));
                        }
                    }

                    File.WriteAllText(
                        dlg.FileName,
                        sb.ToString(),
                        new UTF8Encoding(true));
                }
                else
                {
                    // Xuất HTML để Excel có thể mở và hiển thị dưới dạng bảng tính.
                    var sb = new StringBuilder();

                    sb.AppendLine(
                        "<html><head><meta charset='utf-8'/></head><body>");

                    sb.AppendLine(
                        $"<h2>Báo cáo doanh thu {dtpTuNgay.Value:dd/MM/yyyy} – {dtpDenNgay.Value:dd/MM/yyyy}</h2>");

                    // Tạo bảng doanh thu theo ngày.
                    sb.AppendLine(
                        "<h3>Doanh thu theo ngày</h3>");

                    sb.AppendLine(
                        "<table border='1'><tr>");

                    foreach (DataGridViewColumn col in dgvDoanhThu.Columns)
                    {
                        sb.AppendLine(
                            $"<th>{col.HeaderText}</th>");
                    }

                    sb.AppendLine("</tr>");

                    foreach (DataGridViewRow row in dgvDoanhThu.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            sb.Append("<tr>");

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                sb.Append(
                                    $"<td>{cell.Value}</td>");
                            }

                            sb.AppendLine("</tr>");
                        }
                    }

                    sb.AppendLine("</table><br/>");

                    // Tạo bảng các sản phẩm bán chạy.
                    sb.AppendLine(
                        "<h3>Top sản phẩm bán chạy</h3>");

                    sb.AppendLine(
                        "<table border='1'><tr>");

                    foreach (DataGridViewColumn col in dgvTopSanPham.Columns)
                    {
                        sb.AppendLine(
                            $"<th>{col.HeaderText}</th>");
                    }

                    sb.AppendLine("</tr>");

                    foreach (DataGridViewRow row in dgvTopSanPham.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            sb.Append("<tr>");

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                sb.Append(
                                    $"<td>{cell.Value}</td>");
                            }

                            sb.AppendLine("</tr>");
                        }
                    }

                    sb.AppendLine(
                        "</table></body></html>");

                    File.WriteAllText(
                        dlg.FileName,
                        sb.ToString(),
                        new UTF8Encoding(true));
                }

                MessageBox.Show(
                    "Xuất thành công!\n" + dlg.FileName,
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xuất file: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

    }
}
