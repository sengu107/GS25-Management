using System;
using System.Data;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    public partial class frmDanhMuc : Form
    {
        private string maChon = ""; // mã danh mục đang chọn trên lưới ("" = chưa chọn)

        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
            LamMoi();
        }

        private void TaiDuLieu()
        {
            try
            {
                dgvDanhMuc.AutoGenerateColumns = true;
                bindingSource1.DataSource = DanhMucSanPhamBUS.TraCuuDanhMuc(txtTimKiem.Text.Trim());
                dgvDanhMuc.DataSource = bindingSource1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được CSDL!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Cot("MaDM", "Mã DM", 70);
            Cot("TenDM", "Tên danh mục", 180);
            Cot("MoTa", "Mô tả", 250);
            lblSoDanhMuc.Text = bindingSource1.Count + " danh mục";
        }

        private DataGridViewColumn? Cot(string ten, string tieuDe, float doRong)
        {
            if (!dgvDanhMuc.Columns.Contains(ten)) return null;
            DataGridViewColumn c = dgvDanhMuc.Columns[ten]!;
            c.HeaderText = tieuDe;
            c.FillWeight = doRong;
            return c;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView r = (DataRowView)bindingSource1[e.RowIndex]!;
            maChon = r["MaDM"].ToString()!;
            txtMaDM.Text = maChon;
            txtTenDM.Text = r["TenDM"].ToString();
            txtMoTa.Text = r["MoTa"] == DBNull.Value ? "" : r["MoTa"].ToString();
            errorProvider1.Clear();
        }

        private DanhMucSanPhamDTO DocForm()
        {
            return new DanhMucSanPhamDTO
            {
                MaDM = maChon,
                TenDM = txtTenDM.Text.Trim(),
                MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim()
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DanhMucSanPhamDTO dm = DocForm();
            bool ok = DanhMucSanPhamBUS.ThemDanhMuc(dm, out string loi);
            KetQua(ok, loi, "Đã thêm danh mục " + dm.MaDM + " - " + dm.TenDM + ".");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            bool ok = DanhMucSanPhamBUS.CapNhatDanhMuc(DocForm(), out string loi);
            KetQua(ok, loi, "Đã cập nhật danh mục " + maChon + ".");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maChon != "" && MessageBox.Show("Xóa danh mục \"" + txtTenDM.Text + "\"?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string ma = maChon;
            bool ok = DanhMucSanPhamBUS.XoaDanhMuc(ma, out string loi);
            KetQua(ok, loi, "Đã xóa danh mục " + ma + ".");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            maChon = "";
            txtMaDM.Text = "(tự sinh)";
            txtTenDM.Clear();
            txtMoTa.Clear();
            errorProvider1.Clear();
            txtTenDM.Focus();
        }

        private void KetQua(bool ok, string loi, string thongBao)
        {
            errorProvider1.Clear();
            if (ok)
            {
                TaiDuLieu();
                LamMoi();
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Control? o = loi.StartsWith("Tên danh mục") ? txtTenDM : null;
            if (o != null)
            {
                errorProvider1.SetError(o, loi);
                o.Focus();
            }
            else
            {
                MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMaDM_TextChanged(object sender, EventArgs e) { }
        private void txtTenDM_TextChanged(object sender, EventArgs e) { }
        private void txtMoTa_TextChanged(object sender, EventArgs e) { }
        private void lblSoDanhMuc_Click(object sender, EventArgs e) { }
    }
}