using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    public partial class frmPhieuNhap : Form
    {
        private readonly PhieuNhapHangBUS _pnBus = new PhieuNhapHangBUS();
        private readonly NhaCungCapBUS _nccBus = new NhaCungCapBUS();
        private readonly SanPhamBUS _spBus = new SanPhamBUS();

        private readonly BindingList<ChiTietPhieuNhapDTO> _gioNhap = new BindingList<ChiTietPhieuNhapDTO>();

        public frmPhieuNhap()
        {
            InitializeComponent();
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            CauHinhLuoiGioNhap();
            dgvChiTietNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSuChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AnToan(() =>
            {
                NapComboBox();
                LamMoiFormNhap();
                TaiLichSuPhieuNhap();
            });
        }

        // Chay thao tac doc CSDL, loi ket noi thi bao bang tieng Viet thay vi crash form
        private static void AnToan(Action thaoTac)
        {
            try
            {
                thaoTac();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được CSDL!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapComboBox()
        {
            var dsNCC = _nccBus.LayDanhSach().Where(x => x.TrangThai).ToList();
            cboNhaCungCap.DataSource = dsNCC;
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";

            var dsSP = _spBus.LayDanhSach().Where(x => x.TrangThai).ToList();
            cboSanPham.DataSource = dsSP;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";
        }

        private void CauHinhLuoiGioNhap()
        {
            dgvChiTietNhap.AutoGenerateColumns = false;
            dgvChiTietNhap.Columns.Clear();

            dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaSP",
                HeaderText = "Mã SP",
                Width = 70
            });
            dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenSP",
                HeaderText = "Tên sản phẩm",
                Width = 175
            });
            dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "SL",
                Width = 55
            });
            dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGiaNhap",
                HeaderText = "Đơn giá",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvChiTietNhap.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                Width = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });

            dgvChiTietNhap.DataSource = _gioNhap;
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is SanPhamDTO sp)
            {
                txtDonGiaNhap.Text = sp.GiaNhap.ToString("0");
            }
        }

        private void btnThemHang_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not SanPhamDTO sp)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)nudSoLuong.Value;
            if (!decimal.TryParse(txtDonGiaNhap.Text.Trim(), out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá nhập phải là số lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGiaNhap.Focus();
                return;
            }

            var dongDaCo = _gioNhap.FirstOrDefault(x => x.MaSP == sp.MaSP);
            if (dongDaCo != null)
            {
                dongDaCo.SoLuong += soLuong;
                dongDaCo.DonGiaNhap = donGia;
                _gioNhap.ResetBindings();
            }
            else
            {
                _gioNhap.Add(new ChiTietPhieuNhapDTO
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonViTinh = sp.DonViTinh,
                    SoLuong = soLuong,
                    DonGiaNhap = donGia
                });
            }

            CapNhatTongTien();
            nudSoLuong.Value = 1;
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTietNhap.CurrentRow?.DataBoundItem is ChiTietPhieuNhapDTO item)
            {
                _gioNhap.Remove(item);
                CapNhatTongTien();
            }
        }

        private void CapNhatTongTien()
        {
            decimal tong = _gioNhap.Sum(x => x.ThanhTien);
            lblTongTien.Text = $"Tổng tiền: {tong:N0} VNĐ";
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pn = new PhieuNhapHangDTO
            {
                MaNCC = cboNhaCungCap.SelectedValue.ToString()!,
                MaNhanVien = txtMaNV.Text.Trim(),
                GhiChu = txtGhiChu.Text.Trim(),
                DanhSachChiTiet = _gioNhap.ToList()
            };

            if (_pnBus.TaoPhieuNhap(pn, out string loi))
            {
                MessageBox.Show($"Lưu phiếu nhập {pn.MaPN} thành công!\nĐã tự động cập nhật số lượng tồn kho.",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormNhap();
                TaiLichSuPhieuNhap();
                NapComboBox();
            }
            else
            {
                MessageBox.Show(loi, "Lỗi lưu phiếu nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            AnToan(() =>
            {
                NapComboBox();
                LamMoiFormNhap();
                TaiLichSuPhieuNhap();
            });
        }

        private void LamMoiFormNhap()
        {
            txtMaPN.Text = _pnBus.SinhMaMoi();
            // Nguoi lap phieu = nhan vien dang dang nhap, khong cho go tay
            txtMaNV.Text = TaiKhoanBUS.TaiKhoanHienTai?.MaNV ?? "";
            txtMaNV.ReadOnly = true;
            txtGhiChu.Clear();
            nudSoLuong.Value = 1;
            _gioNhap.Clear();
            CapNhatTongTien();
        }

        private void TaiLichSuPhieuNhap()
        {
            DataTable dt = _pnBus.TraCuuPhieuNhap(txtTimKiem.Text.Trim());
            dgvPhieuNhap.DataSource = dt;
            lblSoPhieu.Text = $"{dt.Rows.Count} phiếu nhập";

            if (dgvPhieuNhap.Columns.Count > 0)
            {
                dgvPhieuNhap.Columns["MaPN"].HeaderText = "Mã PN";
                dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày nhập";
                dgvPhieuNhap.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
                dgvPhieuNhap.Columns["MaNhanVien"].HeaderText = "Mã NV";
                dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvPhieuNhap.Columns["GhiChu"].HeaderText = "Ghi chú";
            }

            if (dt.Rows.Count > 0)
            {
                string maPNDau = dt.Rows[0]["MaPN"].ToString()!;
                TaiChiTietLichSu(maPNDau);
            }
            else
            {
                dgvLichSuChiTiet.DataSource = null;
            }
        }

        private void TaiChiTietLichSu(string maPN)
        {
            DataTable dtCT = _pnBus.LayChiTietPhieuNhap(maPN);
            dgvLichSuChiTiet.DataSource = dtCT;

            if (dgvLichSuChiTiet.Columns.Count > 0)
            {
                dgvLichSuChiTiet.Columns["MaSP"].HeaderText = "Mã SP";
                dgvLichSuChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgvLichSuChiTiet.Columns["DonViTinh"].HeaderText = "ĐVT";
                dgvLichSuChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvLichSuChiTiet.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
                dgvLichSuChiTiet.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                dgvLichSuChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvLichSuChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            AnToan(TaiLichSuPhieuNhap);
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPhieuNhap.Rows[e.RowIndex].Cells["MaPN"].Value != null)
            {
                string maPN = dgvPhieuNhap.Rows[e.RowIndex].Cells["MaPN"].Value.ToString()!;
                AnToan(() => TaiChiTietLichSu(maPN));
            }
        }
    }
}