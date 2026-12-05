using System;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    public partial class frmNhaCungCap : Form
    {
        private readonly NhaCungCapBUS _nccBus = new NhaCungCapBUS();

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            CauHinhBang();
            AnToan(() =>
            {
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
            dgvNhaCungCap.AutoGenerateColumns = false;
            dgvNhaCungCap.AllowUserToAddRows = false;
            dgvNhaCungCap.ReadOnly = true;
            dgvNhaCungCap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaCungCap.MultiSelect = false;
            dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhaCungCap.Columns.Clear();

            dgvNhaCungCap.Columns.Add(TaoCot("MaNCC", "Mã NCC", 75));
            dgvNhaCungCap.Columns.Add(TaoCot("TenNCC", "Tên nhà cung cấp", 200));
            dgvNhaCungCap.Columns.Add(TaoCot("SoDienThoai", "Số điện thoại", 105));
            dgvNhaCungCap.Columns.Add(TaoCot("Email", "Email", 145));
            dgvNhaCungCap.Columns.Add(TaoCot("DiaChi", "Địa chỉ", 180));
            dgvNhaCungCap.Columns.Add(TaoCot("NguoiLienHe", "Người liên hệ", 120));

            var colTrangThai = new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Hợp tác",
                FillWeight = 65
            };
            dgvNhaCungCap.Columns.Add(colTrangThai);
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

        private void TaiDuLieu()
        {
            string kw = txtTimKiem.Text.Trim();
            var ds = string.IsNullOrEmpty(kw) ? _nccBus.LayDanhSach() : _nccBus.TimKiem(kw);
            dgvNhaCungCap.DataSource = ds;
            lblSoNCC.Text = $"{ds.Count} nhà cung cấp";
        }

        private void LamMoi()
        {
            txtMaNCC.Text = _nccBus.SinhMaMoi();
            txtTenNCC.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtNguoiLienHe.Clear();
            chkTrangThai.Checked = true;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvNhaCungCap.ClearSelection();
            txtTenNCC.Focus();
        }

        private NhaCungCapDTO LayDuLieuTuForm()
        {
            return new NhaCungCapDTO
            {
                MaNCC = txtMaNCC.Text.Trim(),
                TenNCC = txtTenNCC.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                NguoiLienHe = txtNguoiLienHe.Text.Trim(),
                TrangThai = chkTrangThai.Checked
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var (ok, thongBao) = _nccBus.Them(LayDuLieuTuForm());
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
            var (ok, thongBao) = _nccBus.Sua(LayDuLieuTuForm());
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
            if (MessageBox.Show($"Bạn có chắc muốn xóa nhà cung cấp [{txtMaNCC.Text} - {txtTenNCC.Text}]?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var (ok, thongBao) = _nccBus.Xoa(txtMaNCC.Text.Trim());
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
            AnToan(() =>
            {
                TaiDuLieu();
                LamMoi();
            });
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhaCungCap.CurrentRow?.DataBoundItem is not NhaCungCapDTO ncc) return;

            txtMaNCC.Text = ncc.MaNCC;
            txtTenNCC.Text = ncc.TenNCC;
            txtSoDienThoai.Text = ncc.SoDienThoai;
            txtEmail.Text = ncc.Email;
            txtDiaChi.Text = ncc.DiaChi;
            txtNguoiLienHe.Text = ncc.NguoiLienHe;
            chkTrangThai.Checked = ncc.TrangThai;

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            AnToan(TaiDuLieu);
        }
    }
}