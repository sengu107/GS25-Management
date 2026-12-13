using System;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    // Phần của Kho hàng & Sản phẩm (M4, M5, M6) gắn vào frmMain.
    // Tách riêng file partial để không xung đột Git với thành viên khác.
    public partial class frmMain
    {
        private ToolStripMenuItem mnuKhoHang = null!;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            TaoMenuKhoHang();
        }

        private void TaoMenuKhoHang()
        {
            if (mnuKhoHang != null) return;

            mnuKhoHang = new ToolStripMenuItem("Kho Hàng");
            mnuKhoHang.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Quản Lý Danh Mục", null, (s, e) => MoFormKhoHang<frmDanhMuc>()),
                new ToolStripMenuItem("Quản Lý Sản Phẩm", null, (s, e) => MoFormKhoHang<frmSanPham>()),
                new ToolStripMenuItem("Quản Lý Nhà Cung Cấp", null, (s, e) => MoFormKhoHang<frmNhaCungCap>()),
                new ToolStripMenuItem("Quản Lý Nhập Hàng", null, (s, e) => MoFormKhoHang<frmPhieuNhap>()),
            });

            // Chèn menu Kho Hàng vào thanh menu chính
            menuStrip1.Items.Add(mnuKhoHang);

            // Phân quyền: chỉ Admin mới được quản lý Kho hàng (nếu Thu ngân cũng được xem thì bỏ dòng dưới)
            TaiKhoanDTO? tk = TaiKhoanBUS.TaiKhoanHienTai;
            if (tk != null)
            {
                mnuKhoHang.Visible = tk.LaAdmin;
            }
        }

        private void MoFormKhoHang<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
            {
                if (f is T)
                {
                    f.Activate();
                    return;
                }
            }
            T frm = new T();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            GiaoDien.ApDung(frm);
            frm.Show();
        }
    }
}