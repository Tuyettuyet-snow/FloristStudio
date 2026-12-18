namespace QuanLiCuaHangHoa.GUI.SanPham
{
    partial class frmDanhMuc
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMaDM;
        private TextBox txtMaDM;
        private Label lblTenDM;
        private TextBox txtTenDM;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvDanhMuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaDM = new Label();
            txtMaDM = new TextBox();
            lblTenDM = new Label();
            txtTenDM = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvDanhMuc = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).BeginInit();
            SuspendLayout();
            // 
            // lblMaDM
            // 
            lblMaDM.AutoSize = true;
            lblMaDM.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaDM.Location = new Point(20, 18);
            lblMaDM.Name = "lblMaDM";
            lblMaDM.Size = new Size(64, 20);
            lblMaDM.TabIndex = 0;
            lblMaDM.Text = "Mã DM:";
            // 
            // txtMaDM
            // 
            txtMaDM.BackColor = Color.FromArgb(236, 232, 225);
            txtMaDM.Location = new Point(20, 40);
            txtMaDM.Name = "txtMaDM";
            txtMaDM.ReadOnly = true;
            txtMaDM.Size = new Size(90, 27);
            txtMaDM.TabIndex = 1;
            // 
            // lblTenDM
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenDM.Location = new Point(125, 18);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(164, 20);
            lblTenDM.TabIndex = 2;
            lblTenDM.Text = "Tên danh mục hoa (*):";
            // 
            // txtTenDM
            // 
            txtTenDM.Location = new Point(125, 40);
            txtTenDM.Name = "txtTenDM";
            txtTenDM.Size = new Size(335, 27);
            txtTenDM.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(118, 158, 102);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(20, 80);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 32);
            btnThem.TabIndex = 4;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(239, 226, 200);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.Location = new Point(132, 80);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 32);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(228, 134, 128);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(244, 80);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 32);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.FlatAppearance.BorderColor = Color.Silver;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Location = new Point(356, 80);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(104, 32);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // dgvDanhMuc
            // 
            dgvDanhMuc.AllowUserToAddRows = false;
            dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhMuc.BackgroundColor = Color.White;
            dgvDanhMuc.ColumnHeadersHeight = 30;
            dgvDanhMuc.Location = new Point(20, 126);
            dgvDanhMuc.Name = "dgvDanhMuc";
            dgvDanhMuc.ReadOnly = true;
            dgvDanhMuc.RowHeadersVisible = false;
            dgvDanhMuc.RowHeadersWidth = 51;
            dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhMuc.Size = new Size(440, 235);
            dgvDanhMuc.TabIndex = 8;
            // 
            // frmDanhMuc
            // 
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(480, 380);
            Controls.Add(lblMaDM);
            Controls.Add(txtMaDM);
            Controls.Add(lblTenDM);
            Controls.Add(txtTenDM);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(dgvDanhMuc);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDanhMuc";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Danh mục hoa";
            ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}