namespace LastTermC_.GUI
{
    partial class frmPhieuNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtMaPN = new TextBox();
            cboNhaCungCap = new ComboBox();
            txtMaNV = new TextBox();
            txtGhiChu = new TextBox();
            cboSanPham = new ComboBox();
            nudSoLuong = new NumericUpDown();
            txtDonGiaNhap = new TextBox();
            btnThemHang = new Button();
            btnXoaDong = new Button();
            dgvChiTietNhap = new DataGridView();
            label1 = new Label();
            lblSoPhieu = new Label();
            txtTimKiem = new TextBox();
            dgvPhieuNhap = new DataGridView();
            lblChiTietLichSu = new Label();
            dgvLichSuChiTiet = new DataGridView();
            lblTongTien = new Label();
            btnLamMoi = new Button();
            btnLuuPhieu = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuChiTiet).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top;
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(521, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(306, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ NHẬP HÀNG VÀO KHO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 54);
            label2.Name = "label2";
            label2.Size = new Size(99, 17);
            label2.TabIndex = 1;
            label2.Text = "Mã phiếu nhập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(297, 54);
            label3.Name = "label3";
            label3.Size = new Size(92, 17);
            label3.TabIndex = 2;
            label3.Text = "Nhà cung cấp:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 100);
            label4.Name = "label4";
            label4.Size = new Size(89, 17);
            label4.TabIndex = 3;
            label4.Text = "Mã nhân viên:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(297, 100);
            label5.Name = "label5";
            label5.Size = new Size(54, 17);
            label5.TabIndex = 4;
            label5.Text = "Ghi chú:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 148);
            label6.Name = "label6";
            label6.Size = new Size(102, 17);
            label6.TabIndex = 5;
            label6.Text = "Sản phẩm nhập:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(297, 148);
            label7.Name = "label7";
            label7.Size = new Size(64, 17);
            label7.TabIndex = 6;
            label7.Text = "Số lượng:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(10, 196);
            label8.Name = "label8";
            label8.Size = new Size(90, 17);
            label8.TabIndex = 7;
            label8.Text = "Đơn giá nhập:";
            // 
            // txtMaPN
            // 
            txtMaPN.Location = new Point(130, 46);
            txtMaPN.Name = "txtMaPN";
            txtMaPN.ReadOnly = true;
            txtMaPN.Size = new Size(124, 25);
            txtMaPN.TabIndex = 8;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(412, 46);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(124, 25);
            cboNhaCungCap.TabIndex = 9;
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(130, 92);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(124, 25);
            txtMaNV.TabIndex = 10;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(412, 92);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(124, 25);
            txtGhiChu.TabIndex = 11;
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(130, 140);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(124, 25);
            cboSanPham.TabIndex = 12;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(412, 140);
            nudSoLuong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(124, 25);
            nudSoLuong.TabIndex = 13;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.Location = new Point(130, 188);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(124, 25);
            txtDonGiaNhap.TabIndex = 14;
            // 
            // btnThemHang
            // 
            btnThemHang.Location = new Point(294, 182);
            btnThemHang.Name = "btnThemHang";
            btnThemHang.Size = new Size(86, 31);
            btnThemHang.TabIndex = 15;
            btnThemHang.Text = "Thêm hàng";
            btnThemHang.UseVisualStyleBackColor = true;
            btnThemHang.Click += btnThemHang_Click;
            // 
            // btnXoaDong
            // 
            btnXoaDong.Location = new Point(426, 182);
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.Size = new Size(86, 31);
            btnXoaDong.TabIndex = 16;
            btnXoaDong.Text = "Xóa dòng";
            btnXoaDong.UseVisualStyleBackColor = true;
            btnXoaDong.Click += btnXoaDong_Click;
            // 
            // dgvChiTietNhap
            // 
            dgvChiTietNhap.AllowUserToAddRows = false;
            dgvChiTietNhap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvChiTietNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietNhap.Location = new Point(3, 219);
            dgvChiTietNhap.Name = "dgvChiTietNhap";
            dgvChiTietNhap.ReadOnly = true;
            dgvChiTietNhap.RowTemplate.Height = 28;
            dgvChiTietNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietNhap.Size = new Size(660, 542);
            dgvChiTietNhap.TabIndex = 17;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(680, 45);
            label1.Name = "label1";
            label1.Size = new Size(63, 17);
            label1.TabIndex = 18;
            label1.Text = "Tìm kiếm:";
            // 
            // lblSoPhieu
            // 
            lblSoPhieu.AutoSize = true;
            lblSoPhieu.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoPhieu.Location = new Point(680, 71);
            lblSoPhieu.Name = "lblSoPhieu";
            lblSoPhieu.Size = new Size(89, 17);
            lblSoPhieu.TabIndex = 19;
            lblSoPhieu.Text = "0 phiếu nhập";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(749, 37);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(134, 25);
            txtTimKiem.TabIndex = 20;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvPhieuNhap
            // 
            dgvPhieuNhap.AllowUserToAddRows = false;
            dgvPhieuNhap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuNhap.Location = new Point(681, 100);
            dgvPhieuNhap.Name = "dgvPhieuNhap";
            dgvPhieuNhap.ReadOnly = true;
            dgvPhieuNhap.RowTemplate.Height = 28;
            dgvPhieuNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuNhap.Size = new Size(669, 312);
            dgvPhieuNhap.TabIndex = 21;
            dgvPhieuNhap.CellClick += dgvPhieuNhap_CellClick;
            // 
            // lblChiTietLichSu
            // 
            lblChiTietLichSu.AutoSize = true;
            lblChiTietLichSu.Location = new Point(680, 415);
            lblChiTietLichSu.Name = "lblChiTietLichSu";
            lblChiTietLichSu.Size = new Size(186, 17);
            lblChiTietLichSu.TabIndex = 22;
            lblChiTietLichSu.Text = "Chi tiết phiếu nhập đang chọn:";
            // 
            // dgvLichSuChiTiet
            // 
            dgvLichSuChiTiet.AllowUserToAddRows = false;
            dgvLichSuChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLichSuChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSuChiTiet.Location = new Point(680, 446);
            dgvLichSuChiTiet.Name = "dgvLichSuChiTiet";
            dgvLichSuChiTiet.ReadOnly = true;
            dgvLichSuChiTiet.RowTemplate.Height = 28;
            dgvLichSuChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSuChiTiet.Size = new Size(669, 352);
            dgvLichSuChiTiet.TabIndex = 23;
            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.Red;
            lblTongTien.Location = new Point(10, 776);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(116, 17);
            lblTongTien.TabIndex = 24;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLamMoi.Location = new Point(588, 767);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(81, 30);
            btnLamMoi.TabIndex = 25;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnLuuPhieu
            // 
            btnLuuPhieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuuPhieu.Location = new Point(440, 768);
            btnLuuPhieu.Name = "btnLuuPhieu";
            btnLuuPhieu.Size = new Size(126, 30);
            btnLuuPhieu.TabIndex = 26;
            btnLuuPhieu.Text = "Lưu phiếu nhập";
            btnLuuPhieu.UseVisualStyleBackColor = true;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            // 
            // frmPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1362, 802);
            Controls.Add(btnLuuPhieu);
            Controls.Add(btnLamMoi);
            Controls.Add(lblTongTien);
            Controls.Add(dgvLichSuChiTiet);
            Controls.Add(lblChiTietLichSu);
            Controls.Add(dgvPhieuNhap);
            Controls.Add(txtTimKiem);
            Controls.Add(lblSoPhieu);
            Controls.Add(label1);
            Controls.Add(dgvChiTietNhap);
            Controls.Add(btnXoaDong);
            Controls.Add(btnThemHang);
            Controls.Add(txtDonGiaNhap);
            Controls.Add(nudSoLuong);
            Controls.Add(cboSanPham);
            Controls.Add(txtGhiChu);
            Controls.Add(txtMaNV);
            Controls.Add(cboNhaCungCap);
            Controls.Add(txtMaPN);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmPhieuNhap";
            Text = "frmPhieuNhap";
            Load += frmPhieuNhap_Load;
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSuChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtMaPN;
        private ComboBox cboNhaCungCap;
        private TextBox txtMaNV;
        private TextBox txtGhiChu;
        private ComboBox cboSanPham;
        private NumericUpDown nudSoLuong;
        private TextBox txtDonGiaNhap;
        private Button btnThemHang;
        private Button btnXoaDong;
        private DataGridView dgvChiTietNhap;
        private Label label1;
        private Label lblSoPhieu;
        private TextBox txtTimKiem;
        private DataGridView dgvPhieuNhap;
        private Label lblChiTietLichSu;
        private DataGridView dgvLichSuChiTiet;
        private Label lblTongTien;
        private Button btnLamMoi;
        private Button btnLuuPhieu;
    }
}