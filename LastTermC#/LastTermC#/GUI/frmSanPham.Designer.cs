namespace LastTermC_.GUI
{
    partial class frmSanPham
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
            label9 = new Label();
            label10 = new Label();
            txtMaSP = new TextBox();
            txtMaVach = new TextBox();
            txtTenSP = new TextBox();
            cboDanhMuc = new ComboBox();
            cboDonViTinh = new ComboBox();
            numGiaNhap = new NumericUpDown();
            numGiaBan = new NumericUpDown();
            numSoLuongTon = new NumericUpDown();
            dtpHanSuDung = new DateTimePicker();
            label1 = new Label();
            chkTrangThai = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            label11 = new Label();
            label12 = new Label();
            lblSoSanPham = new Label();
            txtTimKiem = new TextBox();
            cboLocDanhMuc = new ComboBox();
            dgvSanPham = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongTon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Anchor = AnchorStyles.Top;
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.Location = new Point(532, 23);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(201, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ SẢN PHẨM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 70);
            label2.Name = "label2";
            label2.Size = new Size(91, 17);
            label2.TabIndex = 1;
            label2.Text = "Mã sản phẩm:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 116);
            label3.Name = "label3";
            label3.Size = new Size(60, 17);
            label3.TabIndex = 2;
            label3.Text = "Mã vạch:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 162);
            label4.Name = "label4";
            label4.Size = new Size(92, 17);
            label4.TabIndex = 3;
            label4.Text = "Tên sản phẩm:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 208);
            label5.Name = "label5";
            label5.Size = new Size(69, 17);
            label5.TabIndex = 4;
            label5.Text = "Danh mục:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 254);
            label6.Name = "label6";
            label6.Size = new Size(73, 17);
            label6.TabIndex = 5;
            label6.Text = "Đơn vị tính:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(19, 300);
            label7.Name = "label7";
            label7.Size = new Size(63, 17);
            label7.TabIndex = 6;
            label7.Text = "Giá nhập:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(19, 346);
            label8.Name = "label8";
            label8.Size = new Size(56, 17);
            label8.TabIndex = 7;
            label8.Text = "Giá bán:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(19, 392);
            label9.Name = "label9";
            label9.Size = new Size(87, 17);
            label9.TabIndex = 8;
            label9.Text = "Số lượng tồn:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(19, 438);
            label10.Name = "label10";
            label10.Size = new Size(86, 17);
            label10.TabIndex = 9;
            label10.Text = "Hạn sử dụng:";
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(127, 62);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.ReadOnly = true;
            txtMaSP.Size = new Size(200, 25);
            txtMaSP.TabIndex = 10;
            // 
            // txtMaVach
            // 
            txtMaVach.Location = new Point(127, 108);
            txtMaVach.Name = "txtMaVach";
            txtMaVach.Size = new Size(200, 25);
            txtMaVach.TabIndex = 11;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(127, 154);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(200, 25);
            txtTenSP.TabIndex = 12;
            // 
            // cboDanhMuc
            // 
            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMuc.FormattingEnabled = true;
            cboDanhMuc.Location = new Point(126, 200);
            cboDanhMuc.Name = "cboDanhMuc";
            cboDanhMuc.Size = new Size(201, 25);
            cboDanhMuc.TabIndex = 13;
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Items.AddRange(new object[] { "Cái", "Lon", "Chai", "Hộp", "Gói", "Thùng", "Kg" });
            cboDonViTinh.Location = new Point(126, 246);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(201, 25);
            cboDonViTinh.TabIndex = 14;
            // 
            // numGiaNhap
            // 
            numGiaNhap.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numGiaNhap.Location = new Point(127, 292);
            numGiaNhap.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaNhap.Name = "numGiaNhap";
            numGiaNhap.Size = new Size(200, 25);
            numGiaNhap.TabIndex = 15;
            numGiaNhap.ThousandsSeparator = true;
            // 
            // numGiaBan
            // 
            numGiaBan.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numGiaBan.Location = new Point(127, 338);
            numGiaBan.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaBan.Name = "numGiaBan";
            numGiaBan.Size = new Size(200, 25);
            numGiaBan.TabIndex = 16;
            numGiaBan.ThousandsSeparator = true;
            // 
            // numSoLuongTon
            // 
            numSoLuongTon.Location = new Point(127, 384);
            numSoLuongTon.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numSoLuongTon.Name = "numSoLuongTon";
            numSoLuongTon.Size = new Size(200, 25);
            numSoLuongTon.TabIndex = 17;
            // 
            // dtpHanSuDung
            // 
            dtpHanSuDung.Format = DateTimePickerFormat.Short;
            dtpHanSuDung.Location = new Point(127, 430);
            dtpHanSuDung.Name = "dtpHanSuDung";
            dtpHanSuDung.ShowCheckBox = true;
            dtpHanSuDung.Size = new Size(200, 25);
            dtpHanSuDung.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 484);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 19;
            label1.Text = "Trạng thái:";
            // 
            // chkTrangThai
            // 
            chkTrangThai.AutoSize = true;
            chkTrangThai.Location = new Point(127, 480);
            chkTrangThai.Name = "chkTrangThai";
            chkTrangThai.Size = new Size(126, 21);
            chkTrangThai.TabIndex = 20;
            chkTrangThai.Text = "Đang kinh doanh";
            chkTrangThai.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(29, 523);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 32);
            btnThem.TabIndex = 21;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(213, 523);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 32);
            btnSua.TabIndex = 22;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(29, 573);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 32);
            btnXoa.TabIndex = 23;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(213, 573);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 32);
            btnLamMoi.TabIndex = 24;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(355, 70);
            label11.Name = "label11";
            label11.Size = new Size(63, 17);
            label11.TabIndex = 25;
            label11.Text = "Tìm kiếm:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(704, 75);
            label12.Name = "label12";
            label12.Size = new Size(92, 17);
            label12.TabIndex = 26;
            label12.Text = "Lọc danh mục:";
            // 
            // lblSoSanPham
            // 
            lblSoSanPham.AutoSize = true;
            lblSoSanPham.Location = new Point(355, 98);
            lblSoSanPham.Name = "lblSoSanPham";
            lblSoSanPham.Size = new Size(76, 17);
            lblSoSanPham.TabIndex = 27;
            lblSoSanPham.Text = "0 sản phẩm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(434, 62);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(200, 25);
            txtTimKiem.TabIndex = 28;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // cboLocDanhMuc
            // 
            cboLocDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocDanhMuc.FormattingEnabled = true;
            cboLocDanhMuc.Location = new Point(802, 67);
            cboLocDanhMuc.Name = "cboLocDanhMuc";
            cboLocDanhMuc.Size = new Size(200, 25);
            cboLocDanhMuc.TabIndex = 29;
            cboLocDanhMuc.SelectedIndexChanged += cboLocDanhMuc_SelectedIndexChanged;
            // 
            // dgvSanPham
            // 
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanPham.Location = new Point(355, 121);
            dgvSanPham.MultiSelect = false;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.ReadOnly = true;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.Size = new Size(994, 495);
            dgvSanPham.TabIndex = 30;
            dgvSanPham.CellClick += dgvSanPham_CellClick;
            // 
            // frmSanPham
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1361, 628);
            Controls.Add(dgvSanPham);
            Controls.Add(cboLocDanhMuc);
            Controls.Add(txtTimKiem);
            Controls.Add(lblSoSanPham);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(chkTrangThai);
            Controls.Add(label1);
            Controls.Add(dtpHanSuDung);
            Controls.Add(numSoLuongTon);
            Controls.Add(numGiaBan);
            Controls.Add(numGiaNhap);
            Controls.Add(cboDonViTinh);
            Controls.Add(cboDanhMuc);
            Controls.Add(txtTenSP);
            Controls.Add(txtMaVach);
            Controls.Add(txtMaSP);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmSanPham";
            Text = "frmSanPham";
            Load += frmSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)numGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongTon).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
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
        private Label label9;
        private Label label10;
        private TextBox txtMaSP;
        private TextBox txtMaVach;
        private TextBox txtTenSP;
        private ComboBox cboDanhMuc;
        private ComboBox cboDonViTinh;
        private NumericUpDown numGiaNhap;
        private NumericUpDown numGiaBan;
        private NumericUpDown numSoLuongTon;
        private DateTimePicker dtpHanSuDung;
        private Label label1;
        private CheckBox chkTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label label11;
        private Label label12;
        private Label lblSoSanPham;
        private TextBox txtTimKiem;
        private ComboBox cboLocDanhMuc;
        private DataGridView dgvSanPham;
    }
}