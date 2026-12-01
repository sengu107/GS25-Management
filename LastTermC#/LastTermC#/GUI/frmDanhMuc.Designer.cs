namespace LastTermC_.GUI
{
    partial class frmDanhMuc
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMaDM = new TextBox();
            txtTenDM = new TextBox();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            label5 = new Label();
            txtTimKiem = new TextBox();
            dgvDanhMuc = new DataGridView();
            bindingSource1 = new BindingSource(components);
            errorProvider1 = new ErrorProvider(components);
            lblSoDanhMuc = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(506, 20);
            label1.Name = "label1";
            label1.Size = new Size(312, 25);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ DANH MỤC SẢN PHẨM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(27, 123);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 17);
            label2.TabIndex = 1;
            label2.Text = "Mã danh mục:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 165);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(92, 17);
            label3.TabIndex = 2;
            label3.Text = "Tên danh mục:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 207);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(46, 17);
            label4.TabIndex = 3;
            label4.Text = "Mô tả:";
            // 
            // txtMaDM
            // 
            txtMaDM.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMaDM.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaDM.Location = new Point(138, 115);
            txtMaDM.Margin = new Padding(2);
            txtMaDM.Name = "txtMaDM";
            txtMaDM.ReadOnly = true;
            txtMaDM.Size = new Size(159, 25);
            txtMaDM.TabIndex = 4;
            txtMaDM.TextChanged += txtMaDM_TextChanged;
            // 
            // txtTenDM
            // 
            txtTenDM.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenDM.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDM.Location = new Point(138, 157);
            txtTenDM.Margin = new Padding(2);
            txtTenDM.Name = "txtTenDM";
            txtTenDM.Size = new Size(159, 25);
            txtTenDM.TabIndex = 5;
            txtTenDM.TextChanged += txtTenDM_TextChanged;
            // 
            // txtMoTa
            // 
            txtMoTa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMoTa.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMoTa.Location = new Point(138, 205);
            txtMoTa.Margin = new Padding(2);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(159, 26);
            txtMoTa.TabIndex = 6;
            txtMoTa.TextChanged += txtMoTa_TextChanged;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9.75F);
            btnThem.Location = new Point(43, 249);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 26);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9.75F);
            btnSua.Location = new Point(211, 249);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 26);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9.75F);
            btnXoa.Location = new Point(43, 301);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 26);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Font = new Font("Segoe UI", 9.75F);
            btnLamMoi.Location = new Point(211, 301);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 26);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(368, 65);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 11;
            label5.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Location = new Point(447, 57);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(191, 25);
            txtTimKiem.TabIndex = 12;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvDanhMuc
            // 
            dgvDanhMuc.AllowUserToAddRows = false;
            dgvDanhMuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDanhMuc.AutoGenerateColumns = false;
            dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhMuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDanhMuc.DataSource = bindingSource1;
            dgvDanhMuc.Location = new Point(372, 97);
            dgvDanhMuc.MultiSelect = false;
            dgvDanhMuc.Name = "dgvDanhMuc";
            dgvDanhMuc.ReadOnly = true;
            dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhMuc.Size = new Size(973, 492);
            dgvDanhMuc.TabIndex = 13;
            dgvDanhMuc.CellClick += dgvDanhMuc_CellClick;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblSoDanhMuc
            // 
            lblSoDanhMuc.AutoSize = true;
            lblSoDanhMuc.Location = new Point(657, 65);
            lblSoDanhMuc.Name = "lblSoDanhMuc";
            lblSoDanhMuc.Size = new Size(76, 17);
            lblSoDanhMuc.TabIndex = 14;
            lblSoDanhMuc.Text = "0 danh mục";
            lblSoDanhMuc.Click += lblSoDanhMuc_Click;
            // 
            // frmDanhMuc
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1357, 601);
            Controls.Add(lblSoDanhMuc);
            Controls.Add(dgvDanhMuc);
            Controls.Add(txtTimKiem);
            Controls.Add(label5);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtMoTa);
            Controls.Add(txtTenDM);
            Controls.Add(txtMaDM);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmDanhMuc";
            Text = "frmDanhMuc";
            Load += frmDanhMuc_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMaDM;
        private TextBox txtTenDM;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label label5;
        private TextBox txtTimKiem;
        private DataGridView dgvDanhMuc;
        private BindingSource bindingSource1;
        private ErrorProvider errorProvider1;
        private Label lblSoDanhMuc;
    }
}