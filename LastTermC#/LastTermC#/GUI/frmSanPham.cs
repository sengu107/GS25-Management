using System;
using System.Data;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    public partial class frmSanPham : Form
    {
        private readonly SanPhamBUS _spBus = new SanPhamBUS();
        private bool _dangNapCombo = false;

        public frmSanPham()
        {
            InitializeComponent();
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            CauHinhBang();
            AnToan(() =>
            {
                NapComboBoxDanhMuc();
                TaiDuLieu();
                LamMoi();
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

        private void CauHinhBang()
        {
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.Columns.Clear();

            dgvSanPham.Columns.Add(TaoCot("MaSP", "Mã SP", 75));
            dgvSanPham.Columns.Add(TaoCot("MaVach", "Mã vạch", 115));
            dgvSanPham.Columns.Add(TaoCot("TenSP", "Tên sản phẩm", 190));
            dgvSanPham.Columns.Add(TaoCot("TenDM", "Danh mục", 135));
            dgvSanPham.Columns.Add(TaoCot("DonViTinh", "ĐVT", 55));

            var colGiaNhap = TaoCot("GiaNhap", "Giá nhập", 90);
            colGiaNhap.DefaultCellStyle.Format = "N0";
            colGiaNhap.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSanPham.Columns.Add(colGiaNhap);

            var colGiaBan = TaoCot("GiaBan", "Giá bán", 90);
            colGiaBan.DefaultCellStyle.Format = "N0";
            colGiaBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSanPham.Columns.Add(colGiaBan);

            var colTon = TaoCot("SoLuongTon", "Tồn", 55);
            colTon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSanPham.Columns.Add(colTon);

            var colHSD = TaoCot("HanSuDung", "Hạn SD", 90);
            colHSD.DefaultCellStyle.Format = "dd/MM/yyyy";
            colHSD.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSanPham.Columns.Add(colHSD);

            var colTrangThai = new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Đang bán",
                FillWeight = 65
            };
            dgvSanPham.Columns.Add(colTrangThai);
        }

        private DataGridViewTextBoxColumn TaoCot(string prop, string header, float weight)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = weight
            };
        }

        private void NapComboBoxDanhMuc()
        {
            DataTable dtNhap = DanhMucSanPhamBUS.TraCuuDanhMuc("");
            cboDanhMuc.DataSource = dtNhap;
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";

            DataTable dtLoc = DanhMucSanPhamBUS.TraCuuDanhMuc("");
            DataRow tatCa = dtLoc.NewRow();
            tatCa["MaDM"] = "";
            tatCa["TenDM"] = "-- Tất cả danh mục --";
            dtLoc.Rows.InsertAt(tatCa, 0);

            // bat co sau khi doc CSDL xong: neu doc loi thi bo loc van hoat dong
            _dangNapCombo = true;
            cboLocDanhMuc.DataSource = dtLoc;
            cboLocDanhMuc.DisplayMember = "TenDM";
            cboLocDanhMuc.ValueMember = "MaDM";

            _dangNapCombo = false;
        }

        private void TaiDuLieu()
        {
            string kw = txtTimKiem.Text.Trim();
            string maDM = cboLocDanhMuc.SelectedValue?.ToString() ?? "";
            var ds = (string.IsNullOrEmpty(kw) && string.IsNullOrEmpty(maDM))
                ? _spBus.LayDanhSach()
                : _spBus.TimKiem(kw, maDM);

            dgvSanPham.DataSource = ds;
            lblSoSanPham.Text = $"{ds.Count} sản phẩm";
        }

        private void LamMoi()
        {
            txtMaSP.Text = _spBus.SinhMaMoi();
            txtMaVach.Clear();
            txtTenSP.Clear();
            if (cboDanhMuc.Items.Count > 0) cboDanhMuc.SelectedIndex = 0;
            cboDonViTinh.Text = "Cái";
            numGiaNhap.Value = 0;
            numGiaBan.Value = 0;
            numSoLuongTon.Value = 0;
            dtpHanSuDung.Value = DateTime.Today.AddMonths(6);
            dtpHanSuDung.Checked = false;
            chkTrangThai.Checked = true;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvSanPham.ClearSelection();
            txtTenSP.Focus();
        }

        private SanPhamDTO LayDuLieuTuForm()
        {
            return new SanPhamDTO
            {
                MaSP = txtMaSP.Text.Trim(),
                MaVach = txtMaVach.Text.Trim(),
                TenSP = txtTenSP.Text.Trim(),
                MaDM = cboDanhMuc.SelectedValue?.ToString() ?? "",
                DonViTinh = cboDonViTinh.Text.Trim(),
                GiaNhap = numGiaNhap.Value,
                GiaBan = numGiaBan.Value,
                SoLuongTon = (int)numSoLuongTon.Value,
                HanSuDung = dtpHanSuDung.Checked ? dtpHanSuDung.Value.Date : null,
                TrangThai = chkTrangThai.Checked
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var (ok, thongBao) = _spBus.Them(LayDuLieuTuForm());
            if (ok)
            {
                TaiDuLieu();
                LamMoi();
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            var (ok, thongBao) = _spBus.Sua(LayDuLieuTuForm());
            if (ok)
            {
                TaiDuLieu();
                LamMoi();
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm [{txtMaSP.Text} - {txtTenSP.Text}]?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var (ok, thongBao) = _spBus.Xoa(txtMaSP.Text.Trim());
            if (ok)
            {
                TaiDuLieu();
                LamMoi();
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            if (cboLocDanhMuc.Items.Count > 0) cboLocDanhMuc.SelectedIndex = 0;
            AnToan(() =>
            {
                NapComboBoxDanhMuc();
                TaiDuLieu();
                LamMoi();
            });
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSanPham.CurrentRow?.DataBoundItem is not SanPhamDTO sp) return;

            txtMaSP.Text = sp.MaSP;
            txtMaVach.Text = sp.MaVach;
            txtTenSP.Text = sp.TenSP;
            cboDanhMuc.SelectedValue = sp.MaDM;
            cboDonViTinh.Text = sp.DonViTinh;
            numGiaNhap.Value = sp.GiaNhap;
            numGiaBan.Value = sp.GiaBan;
            numSoLuongTon.Value = sp.SoLuongTon;

            if (sp.HanSuDung.HasValue)
            {
                dtpHanSuDung.Value = sp.HanSuDung.Value;
                dtpHanSuDung.Checked = true;
            }
            else
            {
                dtpHanSuDung.Checked = false;
            }

            chkTrangThai.Checked = sp.TrangThai;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            AnToan(TaiDuLieu);
        }

        private void cboLocDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangNapCombo) AnToan(TaiDuLieu);
        }

    }
}