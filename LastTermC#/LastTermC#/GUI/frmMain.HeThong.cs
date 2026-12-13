using System;
using System.Windows.Forms;
using GS25Management.BUS;
using GS25Management.DTO;

namespace LastTermC_.GUI
{
    // Phan cua Le Minh Dung (He thong & Nhan su) gan vao frmMain.
    // Tach rieng file partial de khong sua frmMain.cs / frmMain.Designer.cs cua thanh vien khac.
    public partial class frmMain
    {
        // true khi nguoi dung bam "Dang xuat" -> quay lai man hinh dang nhap
        public bool DaDangXuat { get; private set; }

        private ToolStripMenuItem mnuTaiKhoan = null!;
        private ToolStripMenuItem mnuNhanSu = null!;
        private ToolStripSeparator sepHeThong = null!;
        private ToolStripStatusLabel lblNguoiDung = null!;
        private object pOSToolStripMenuItem;

        protected override void OnLoad(EventArgs e)
        {
            TaoMenuHeThong();
            PhanQuyen();
            base.OnLoad(e);
        }

        private void TaoMenuHeThong()
        {
            Text = "Hệ thống quản lý cửa hàng tiện lợi GS25";
            WindowState = FormWindowState.Maximized;

            mnuTaiKhoan = new ToolStripMenuItem("Quản Lý Tài Khoản", null, mnuTaiKhoan_Click);
            sepHeThong = new ToolStripSeparator();
            ToolStripMenuItem mnuHeThong = new ToolStripMenuItem("Hệ Thống");
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuTaiKhoan,
                sepHeThong,
                new ToolStripMenuItem("Đổi Mật Khẩu", null, (s, e) => { using (frmDoiMatKhau f = new frmDoiMatKhau()) f.ShowDialog(this); }),
                new ToolStripMenuItem("Đăng Xuất", null, mnuDangXuat_Click),
                new ToolStripMenuItem("Thoát", null, (s, e) => Close())
            });

            mnuNhanSu = new ToolStripMenuItem("Nhân Sự");
            mnuNhanSu.DropDownItems.Add(new ToolStripMenuItem("Quản Lý Nhân Viên", null, mnuNhanVien_Click));

            // dat 2 menu cua minh truoc menu "Ban Hang"
            menuStrip1.Items.Insert(0, mnuHeThong);
            menuStrip1.Items.Insert(1, mnuNhanSu);
            ThemLogo();

            // Them menu POS vao menu Ban Hang
            bánHàngToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem("POS", null, (s, e) => MoPOS(hoaDon: false))
            );

            lblNguoiDung = new ToolStripStatusLabel();
            StatusStrip status = new StatusStrip();
            status.Items.Add(lblNguoiDung);
            Controls.Add(status);
        }

        // Logo GS25 (nhung trong exe) o goc trai thanh menu, thu nho theo chieu cao menu va DPI man hinh
        private void ThemLogo()
        {
            using Stream? s = typeof(frmMain).Assembly.GetManifestResourceStream("GS25_Logo.png");
            if (s == null) return;

            using Image goc = Image.FromStream(s);
            int cao = LogicalToDeviceUnits(24);
            Bitmap logo = new Bitmap(goc.Width * cao / goc.Height, cao);
            using (Graphics g = Graphics.FromImage(logo))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(goc, 0, 0, logo.Width, logo.Height);
            }

            menuStrip1.Items.Insert(0, new ToolStripLabel
            {
                Image = logo,
                DisplayStyle = ToolStripItemDisplayStyle.Image,
                ImageScaling = ToolStripItemImageScaling.None,
                ToolTipText = "GS25",
                Margin = new Padding(6, 2, 14, 2)
            });
        }

        // Phan quyen: thu ngan khong duoc quan ly tai khoan va nhan su
        private void PhanQuyen()
        {
            TaiKhoanDTO? tk = TaiKhoanBUS.TaiKhoanHienTai;
            if (tk == null) return;

            lblNguoiDung.Text = "Người dùng: " + (tk.HoTen ?? tk.TenDangNhap) + "   |   Vai trò: " +
                                (tk.LaAdmin ? "Quản trị (Admin)" : "Thu ngân");
            mnuTaiKhoan.Visible = tk.LaAdmin;
            sepHeThong.Visible = tk.LaAdmin;
            mnuNhanSu.Visible = tk.LaAdmin;
        }

        // Mo form con trong MDI, neu da mo thi dua len truoc
        private void MoForm<T>() where T : Form, new()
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
            frm.Show();
        }

        private void mnuTaiKhoan_Click(object? sender, EventArgs e)
        {
            MoForm<frmTaiKhoan>();
        }

        private void mnuNhanVien_Click(object? sender, EventArgs e)
        {
            MoForm<frmNhanVien>();
        }

        private void mnuDangXuat_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            TaiKhoanBUS.DangXuat();
            DaDangXuat = true;
            Close();
        }
    }
}
