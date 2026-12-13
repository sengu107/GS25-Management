using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LastTermC_.GUI
{
    // Giao dien chung theo mau cua gs25.com.vn. Goi GiaoDien.ApDung(form) mot lan cho moi form.
    // Chi doi mau, font, cach ve; khong doi ten, vi tri hay su kien cua control.
    public static class GiaoDien
    {
        public static readonly Color Xanh = ColorTranslator.FromHtml("#007CFF");
        public static readonly Color XanhDam = ColorTranslator.FromHtml("#0056B3");
        public static readonly Color Ngoc = ColorTranslator.FromHtml("#00D4EA");
        public static readonly Color Chu = ColorTranslator.FromHtml("#00263E");
        public static readonly Color Nen = ColorTranslator.FromHtml("#F5FAFF");
        public static readonly Color XanhNhat = ColorTranslator.FromHtml("#DCEEFF");
        public static readonly Color Cam = ColorTranslator.FromHtml("#E65F00");     // #FF6B00 cua web, dam hon de doc duoc tren nen trang
        public static readonly Color Do = ColorTranslator.FromHtml("#D92D20");

        private enum Kieu { Chinh, Phu, Xoa, PhimSo }

        // Tieu de cot cho luoi tu sinh cot (POS, hoa don, thong ke)
        private static readonly Dictionary<string, string> TenCot = new Dictionary<string, string>
        {
            ["MaSP"] = "Mã SP", ["TenSP"] = "Tên sản phẩm", ["GiaBan"] = "Giá bán", ["TonKho"] = "Tồn kho",
            ["SoLuong"] = "Số lượng", ["DonGia"] = "Đơn giá", ["ThanhTien"] = "Thành tiền",
            ["MaHoaDon"] = "Mã HĐ", ["NgayLap"] = "Ngày lập", ["MaNhanVien"] = "Mã NV",
            ["SoDienThoaiKhachHang"] = "SĐT khách", ["TongTien"] = "Tổng tiền", ["TienGiam"] = "Giảm",
            ["TrangThai"] = "Trạng thái", ["GhiChu"] = "Ghi chú",
            ["Ngay"] = "Ngày", ["SoHoaDon"] = "Số HĐ", ["DoanhThu"] = "Doanh thu", ["TongSoLuong"] = "Đã bán", ["TongDoanhThu"] = "Doanh thu"
        };

        public static void ApDung(Form f)
        {
            f.BackColor = Nen;
            f.ForeColor = Chu;
            f.Icon = f.IsMdiChild ? IconTrong : IconApp;        // form con khong can icon, da co logo ben canh
            if (f.IsMdiChild)
            {
                // man hinh nho hon form thi cuon, khong de khuat nut (vd laptop phong to 150%)
                f.AutoScroll = true;
                f.AutoScrollMinSize = f.ClientSize;
            }
            if (f.IsMdiContainer)
            {
                f.HandleCreated += (s, e) => ToMauTieuDeCuaSo(f);
                if (f.IsHandleCreated) ToMauTieuDeCuaSo(f);
            }
            foreach (Control c in f.Controls)
            {
                // form chua dat ten thi lay tieu de ben trong form, tranh hien "[frmSanPham]"
                if (c is Label l && f.Text == f.Name && l.Font.Bold && l.Font.SizeInPoints >= 14) f.Text = l.Text;
                Duyet(c);
            }
        }

        private static void Duyet(Control c)
        {
            switch (c)
            {
                case Button b: NutBam(b); return;
                case DataGridView d: Luoi(d); return;
                case MenuStrip m: ThanhMenu(m); return;
                case StatusStrip s: ThanhTrangThai(s); return;
                case MdiClient m: NenChinh(m); return;
                case TabControl t: CacTab(t); break;
                case TabPage p: p.UseVisualStyleBackColor = false; p.BackColor = Nen; break;
                case GroupBox g: Nhom(g); break;
                case Label l: Nhan(l); return;
                case TextBox x:
                    if (x.ReadOnly) x.BackColor = XanhNhat;
                    x.ReadOnlyChanged += (s, e) => x.BackColor = x.ReadOnly ? XanhNhat : Color.White;
                    x.ForeColor = Chu;
                    return;
                case RichTextBox r:
                    r.BackColor = Color.White; r.ForeColor = Chu; r.BorderStyle = BorderStyle.None;
                    r.LanguageOption = RichTextBoxLanguageOptions.UIFonts; r.Font = new Font("Consolas", 10F);     // hoa don can thang cot
                    return;
                case ComboBox or NumericUpDown or DateTimePicker: c.ForeColor = Chu; return;
            }
            foreach (Control con in c.Controls) Duyet(con);
        }

        // ----- Nhan -----
        private static void Nhan(Label l)
        {
            if (l.ForeColor.ToArgb() == Color.Red.ToArgb() || l.ForeColor.ToArgb() == Color.DarkGreen.ToArgb()) l.ForeColor = Cam;   // tong tien
            else if (l.ForeColor.ToArgb() == Color.Tomato.ToArgb()) l.ForeColor = Xanh;     // so lieu thong ke
            else if (l.Parent is Form && l.Font.Bold && l.Font.SizeInPoints >= 14) l.ForeColor = Xanh; // tieu de form
            else if (l.ForeColor != SystemColors.GrayText) l.ForeColor = Chu;
        }

        // ----- Nut bam -----
        private static Kieu LoaiNut(Button b)
        {
            string t = b.Text.Trim();
            if (t.Length <= 1) return Kieu.PhimSo;
            if (t.StartsWith("Xóa") || t.StartsWith("Xoá") || t.StartsWith("Hoàn")) return Kieu.Xoa;
            foreach (string s in new[] { "Thêm", "Lưu", "Đăng nhập", "Tìm", "Tra Cứu", "Thanh Toán", "Thống Kê", "In Hoá", "Nhập Mã" })
                if (t.StartsWith(s)) return Kieu.Chinh;
            return Kieu.Phu;
        }

        private static void NutBam(Button b)
        {
            Kieu kieu = LoaiNut(b);
            bool tren = false, nhan = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI Semibold", b.Font.SizeInPoints);
            b.MouseEnter += (s, e) => { tren = true; b.Invalidate(); };
            b.MouseLeave += (s, e) => { tren = nhan = false; b.Invalidate(); };
            b.MouseDown += (s, e) => { nhan = true; b.Invalidate(); };
            b.MouseUp += (s, e) => { nhan = false; b.Invalidate(); };
            b.Paint += (s, e) =>
            {
                // POS danh dau phuong thuc thanh toan dang chon bang LightGreen
                Kieu k = b.BackColor == Color.LightGreen ? Kieu.Chinh : kieu;
                Color nen, chu, vien;
                if (!b.Enabled) { nen = Color.FromArgb(232, 238, 244); chu = Color.FromArgb(120, 136, 150); vien = nen; }
                else if (k == Kieu.Chinh) { nen = nhan || tren ? XanhDam : Xanh; chu = Color.White; vien = nen; }
                else if (k == Kieu.Xoa) { nen = nhan || tren ? Color.FromArgb(254, 242, 242) : Color.White; chu = Do; vien = Do; }
                else if (k == Kieu.PhimSo) { nen = nhan || tren ? Color.FromArgb(190, 222, 255) : XanhNhat; chu = XanhDam; vien = nen; }
                else { nen = nhan || tren ? XanhNhat : Color.White; chu = XanhDam; vien = Xanh; }

                Graphics g = e.Graphics;
                g.Clear(b.Parent?.BackColor ?? Nen);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int bo = b.LogicalToDeviceUnits(k == Kieu.PhimSo ? 12 : 7);
                RectangleF r = new RectangleF(1, 1, b.Width - 3, b.Height - 3);
                using (GraphicsPath p = BoGoc(r, bo))
                using (SolidBrush br = new SolidBrush(nen))
                using (Pen pen = new Pen(vien, b.LogicalToDeviceUnits(1)))
                {
                    g.FillPath(br, p);
                    g.DrawPath(pen, p);
                }
                if (b.Focused && b.Enabled)     // thay duoc nut dang chon khi dung phim Tab
                    using (GraphicsPath p = BoGoc(RectangleF.Inflate(r, -3, -3), bo - 2))
                    using (Pen pen = new Pen(k == Kieu.Chinh ? Color.White : Ngoc, b.LogicalToDeviceUnits(1)))
                        g.DrawPath(pen, p);
                string t = b.Text.Trim();
                float co = b.Font.SizeInPoints;     // chu dai hon nut thi thu nho cho vua
                Font f = new Font(b.Font.FontFamily, co);
                while (co > 7 && TextRenderer.MeasureText(t, f).Width > b.Width)
                {
                    f.Dispose();
                    co -= 0.5F;
                    f = new Font(b.Font.FontFamily, co);
                }
                TextRenderer.DrawText(g, t, f, b.ClientRectangle, chu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                f.Dispose();
            };
        }

        private static GraphicsPath BoGoc(RectangleF r, float bo)
        {
            float d = Math.Max(1, Math.Min(bo * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // ----- Luoi du lieu -----
        private static void Luoi(DataGridView d)
        {
            d.EnableHeadersVisualStyles = false;
            d.BackgroundColor = Color.White;
            d.BorderStyle = BorderStyle.None;
            d.GridColor = XanhNhat;
            d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            d.RowHeadersVisible = false;
            d.ReadOnly = true;                      // khong form nao sua truc tiep tren luoi
            d.AllowUserToAddRows = false;           // bo dong trong danh dau *
            d.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (d.AutoSizeColumnsMode == DataGridViewAutoSizeColumnsMode.None) d.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            d.ColumnHeadersDefaultCellStyle.BackColor = XanhNhat;
            d.ColumnHeadersDefaultCellStyle.ForeColor = Chu;
            d.ColumnHeadersDefaultCellStyle.SelectionBackColor = XanhNhat;
            d.ColumnHeadersDefaultCellStyle.SelectionForeColor = Chu;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", d.Font.SizeInPoints);
            d.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            d.ColumnHeadersHeight = d.LogicalToDeviceUnits(34);

            d.DefaultCellStyle.BackColor = Color.White;
            d.DefaultCellStyle.ForeColor = Chu;
            d.DefaultCellStyle.SelectionBackColor = Xanh;
            d.DefaultCellStyle.SelectionForeColor = Color.White;
            d.AlternatingRowsDefaultCellStyle.BackColor = Nen;
            d.RowTemplate.Height = d.LogicalToDeviceUnits(28);
            foreach (DataGridViewRow r in d.Rows) r.Height = d.RowTemplate.Height;

            foreach (DataGridViewColumn c in d.Columns) DatTenCot(c);
            d.ColumnAdded += (s, e) => DatTenCot(e.Column);
        }

        private static void DatTenCot(DataGridViewColumn c)
        {
            if (c.HeaderText != c.DataPropertyName || !TenCot.TryGetValue(c.HeaderText, out string? ten)) return;
            c.HeaderText = ten;
            if (c.DataPropertyName == "TenSP") c.FillWeight = 220;      // ten san pham dai hon cac cot khac
            if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N0";
        }

        // ----- Nhom -----
        private static void Nhom(GroupBox g)
        {
            g.BackColor = Color.White;
            g.ForeColor = Chu;
            g.Paint += (s, e) =>
            {
                e.Graphics.Clear(g.Parent?.BackColor ?? Nen);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using Font f = new Font("Segoe UI Semibold", g.Font.SizeInPoints);
                int cao = TextRenderer.MeasureText(g.Text, f).Height, le = g.LogicalToDeviceUnits(10);
                using (GraphicsPath p = BoGoc(new RectangleF(0.5f, cao / 2f, g.Width - 2, g.Height - cao / 2f - 2), g.LogicalToDeviceUnits(8)))
                using (Pen pen = new Pen(Color.FromArgb(176, 212, 250)))
                {
                    e.Graphics.FillPath(Brushes.White, p);
                    e.Graphics.DrawPath(pen, p);
                }
                // nua tren cua chu nam ngoai khung nen can nen rieng
                Size co = TextRenderer.MeasureText(g.Text, f);
                using (SolidBrush br = new SolidBrush(g.Parent?.BackColor ?? Nen)) e.Graphics.FillRectangle(br, le, 0, co.Width, cao / 2 + 1);
                TextRenderer.DrawText(e.Graphics, g.Text, f, new Point(le, 0), XanhDam);
            };
        }

        // ----- Tab -----
        private static void CacTab(TabControl t)
        {
            t.DrawMode = TabDrawMode.OwnerDrawFixed;
            t.SizeMode = TabSizeMode.Fixed;
            t.ItemSize = new Size(t.LogicalToDeviceUnits(190), t.LogicalToDeviceUnits(36));
            Font f = new Font("Segoe UI Semibold", t.Font.SizeInPoints + 1);
            t.DrawItem += (s, e) =>
            {
                bool chon = e.Index == t.SelectedIndex;
                Rectangle r = t.GetTabRect(e.Index);
                r.Inflate(2, 2);
                using (SolidBrush br = new SolidBrush(chon ? Xanh : XanhNhat)) e.Graphics.FillRectangle(br, r);
                if (chon) using (SolidBrush br = new SolidBrush(Ngoc)) e.Graphics.FillRectangle(br, r.X, r.Bottom - t.LogicalToDeviceUnits(5), r.Width, t.LogicalToDeviceUnits(5));
                TextRenderer.DrawText(e.Graphics, t.TabPages[e.Index].Text, f, r, chon ? Color.White : XanhDam,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                if (e.Index == t.TabCount - 1)      // phan con trong cua thanh tab
                    using (SolidBrush br = new SolidBrush(Nen)) e.Graphics.FillRectangle(br, r.Right, 0, t.Width - r.Right, r.Bottom);
            };
        }

        // ----- Man hinh chinh -----
        private static void ThanhMenu(MenuStrip m)
        {
            m.Renderer = new VeMenu();
            m.BackColor = Color.White;
            m.Font = new Font("Segoe UI Semibold", 10.5F);
            m.Padding = new Padding(m.LogicalToDeviceUnits(6), m.LogicalToDeviceUnits(6), 0, m.LogicalToDeviceUnits(10));
            foreach (ToolStripItem i in m.Items) MucMenu(i);
            m.ItemAdded += (s, e) => MucMenu(e.Item);
        }

        private static void MucMenu(ToolStripItem? i)
        {
            if (i is not ToolStripMenuItem mi) return;
            mi.ForeColor = XanhDam;
            mi.Padding = new Padding(8, 4, 8, 4);
            foreach (ToolStripItem con in mi.DropDownItems)
            {
                con.ForeColor = Chu;
                con.Font = new Font("Segoe UI", 10F);
                if (con is ToolStripMenuItem) con.Padding = new Padding(0, 4, 0, 4);
            }
        }

        private static void ThanhTrangThai(StatusStrip s)
        {
            s.BackColor = Xanh;
            s.ForeColor = Color.White;
            s.SizingGrip = false;
            s.Renderer = new VeMenu();
            s.Font = new Font("Segoe UI Semibold", 9.75F);
            s.Padding = new Padding(s.LogicalToDeviceUnits(10), 3, 0, 3);
            foreach (ToolStripItem i in s.Items) i.ForeColor = Color.White;
        }

        private static void NenChinh(MdiClient m)
        {
            m.BackColor = Nen;
            m.Resize += (s, e) => m.Invalidate();
            using Bitmap? logo = Logo(m.LogicalToDeviceUnits(110), trang: false);
            if (logo == null || m.Parent is not Form f) return;

            int rong = m.LogicalToDeviceUnits(460), cao = logo.Height + m.LogicalToDeviceUnits(70);
            Bitmap anh = new Bitmap(rong, cao);
            using (Graphics g = Graphics.FromImage(anh))
            using (Font font = new Font("Segoe UI", 13F))
            {
                g.Clear(Nen);
                g.DrawImage(logo, (rong - logo.Width) / 2, 0, logo.Width, logo.Height);
                TextRenderer.DrawText(g, "Chọn một mục trên thanh menu để bắt đầu", font,
                    new Rectangle(0, logo.Height, rong, cao - logo.Height), Chu, Nen, TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
            }
            f.BackgroundImageLayout = ImageLayout.Center;     // MdiClient ve anh nen cua form cha
            f.BackgroundImage = anh;
        }

        // Dai bien hieu: xanh + ngoc theo ti le chu "GS" va "25" trong logo
        private static void DaiMau(Graphics g, int y, int rong, int cao)
        {
            int chia = (int)(rong * 0.53);
            using SolidBrush a = new SolidBrush(Xanh), b = new SolidBrush(Ngoc);
            g.FillRectangle(a, 0, y, chia, cao);
            g.FillRectangle(b, chia, y, rong - chia, cao);
        }

        private static readonly Icon IconTrong = TaoIcon(false), IconApp = TaoIcon(true);

        // Icon app: o vuong xanh, so 25 trang cat tu logo
        private static Icon TaoIcon(bool coHinh)
        {
            using Bitmap bmp = new Bitmap(coHinh ? 32 : 16, coHinh ? 32 : 16);
            using Bitmap? logo = coHinh ? Logo(19, trang: true) : null;
            if (logo != null)
                using (Graphics g = Graphics.FromImage(bmp))
                using (GraphicsPath p = BoGoc(new RectangleF(0, 0, 31, 31), 7))
                using (SolidBrush br = new SolidBrush(Xanh))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.FillPath(br, p);
                    int x = (int)(logo.Width * 0.53);
                    g.DrawImage(logo, new Rectangle(3, 7, 26, 19), new Rectangle(x, 0, logo.Width - x, logo.Height), GraphicsUnit.Pixel);
                }
            return Icon.FromHandle(bmp.GetHicon());
        }

        public static Bitmap? Logo(int cao, bool trang)
        {
            using Stream? s = typeof(GiaoDien).Assembly.GetManifestResourceStream("GS25_Logo.png");
            if (s == null) return null;
            using Image goc = Image.FromStream(s);
            Bitmap bmp = new Bitmap(goc.Width * cao / goc.Height, cao);
            using Graphics g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using ImageAttributes ia = new ImageAttributes();
            if (trang) ia.SetColorMatrix(new ColorMatrix { Matrix00 = 0, Matrix11 = 0, Matrix22 = 0, Matrix40 = 1, Matrix41 = 1, Matrix42 = 1 });
            g.DrawImage(goc, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, goc.Width, goc.Height, GraphicsUnit.Pixel, ia);
            return bmp;
        }

        // Them dai bien hieu co logo trang tren dau form dang nhap, day cac control xuong
        public static void BienHieu(Form f, Label tieuDe)
        {
            tieuDe.Text = "Đăng nhập";     // logo o tren da co chu GS25
            int cao = f.LogicalToDeviceUnits(96), vach = f.LogicalToDeviceUnits(6);
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + cao);
            foreach (Control c in f.Controls) c.Top += cao;
            Bitmap? logo = Logo(f.LogicalToDeviceUnits(46), trang: true);
            f.Paint += (s, e) =>
            {
                using SolidBrush br = new SolidBrush(Xanh);
                e.Graphics.FillRectangle(br, 0, 0, f.ClientSize.Width, cao - vach);
                DaiMau(e.Graphics, cao - vach, f.ClientSize.Width, vach);
                if (logo != null) e.Graphics.DrawImage(logo, (f.ClientSize.Width - logo.Width) / 2, (cao - vach - logo.Height) / 2, logo.Width, logo.Height);
            };
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        // Windows 11: thanh tieu de cua so mau xanh GS25, Windows 10 bo qua
        private static void ToMauTieuDeCuaSo(Form f)
        {
            int nen = ColorTranslator.ToWin32(Xanh), chu = ColorTranslator.ToWin32(Color.White);
            DwmSetWindowAttribute(f.Handle, 35, ref nen, sizeof(int));
            DwmSetWindowAttribute(f.Handle, 36, ref chu, sizeof(int));
        }

        private class VeMenu : ToolStripProfessionalRenderer
        {
            public VeMenu() : base(new MauMenu()) { RoundedEdges = false; }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is MenuStrip or StatusStrip) e.Graphics.Clear(e.ToolStrip.BackColor);
                else base.OnRenderToolStripBackground(e);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                if (e.ToolStrip is StatusStrip) return;
                int cao = e.ToolStrip.LogicalToDeviceUnits(5);
                if (e.ToolStrip is MenuStrip) DaiMau(e.Graphics, e.ToolStrip.Height - cao, e.ToolStrip.Width, cao);
                else base.OnRenderToolStripBorder(e);
            }
        }

        private class MauMenu : ProfessionalColorTable
        {
            public override Color MenuItemSelected => XanhNhat;
            public override Color MenuItemBorder => XanhNhat;
            public override Color MenuItemSelectedGradientBegin => XanhNhat;
            public override Color MenuItemSelectedGradientEnd => XanhNhat;
            public override Color MenuItemPressedGradientBegin => XanhNhat;
            public override Color MenuItemPressedGradientEnd => XanhNhat;
            public override Color MenuBorder => Color.FromArgb(176, 212, 250);
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
            public override Color SeparatorDark => XanhNhat;
        }
    }
}
