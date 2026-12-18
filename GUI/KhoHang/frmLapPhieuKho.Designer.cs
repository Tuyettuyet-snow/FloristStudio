namespace QuanLiCuaHangHoa.GUI.KhoHang
{
    partial class frmLapPhieuKho
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTieuDePhieu;
        private Label lblNgayLap;
        private DateTimePicker dtpNgayLap;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblChonHoa;
        private ComboBox cboSanPham;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Button btnThemDong;
        private Button btnXoaDong;
        private DataGridView dgvChiTietTam;
        private Button btnLuuPhieu;
        private Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDePhieu = new Label();
            lblNgayLap = new Label();
            dtpNgayLap = new DateTimePicker();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            lblChonHoa = new Label();
            cboSanPham = new ComboBox();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            btnThemDong = new Button();
            btnXoaDong = new Button();
            dgvChiTietTam = new DataGridView();
            btnLuuPhieu = new Button();
            btnHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietTam).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDePhieu
            // 
            lblTieuDePhieu.AutoSize = true;
            lblTieuDePhieu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDePhieu.Location = new Point(20, 15);
            lblTieuDePhieu.Name = "lblTieuDePhieu";
            lblTieuDePhieu.Size = new Size(271, 32);
            lblTieuDePhieu.TabIndex = 0;
            lblTieuDePhieu.Text = "LẬP PHIẾU NHẬP KHO";
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayLap.Location = new Point(20, 56);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Size = new Size(75, 20);
            lblNgayLap.TabIndex = 1;
            lblNgayLap.Text = "Ngày lập:";
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.Format = DateTimePickerFormat.Short;
            dtpNgayLap.Location = new Point(20, 78);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(150, 27);
            dtpNgayLap.TabIndex = 2;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGhiChu.Location = new Point(190, 56);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(109, 20);
            lblGhiChu.TabIndex = 3;
            lblGhiChu.Text = "Ghi chú phiếu:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(190, 78);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.PlaceholderText = "Ví dụ: Nhập hoa Đà Lạt / Xuất cắm sự kiện...";
            txtGhiChu.Size = new Size(463, 27);
            txtGhiChu.TabIndex = 4;
            // 
            // lblChonHoa
            // 
            lblChonHoa.AutoSize = true;
            lblChonHoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChonHoa.Location = new Point(20, 118);
            lblChonHoa.Name = "lblChonHoa";
            lblChonHoa.Size = new Size(162, 20);
            lblChonHoa.TabIndex = 5;
            lblChonHoa.Text = "Chọn hoa / sản phẩm:";
            // 
            // cboSanPham
            // 
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(20, 140);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(290, 28);
            cboSanPham.TabIndex = 6;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoLuong.Location = new Point(325, 118);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(75, 20);
            lblSoLuong.TabIndex = 7;
            lblSoLuong.Text = "Số lượng:";
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(325, 140);
            nudSoLuong.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(90, 27);
            nudSoLuong.TabIndex = 8;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemDong
            // 
            btnThemDong.BackColor = Color.FromArgb(239, 226, 200);
            btnThemDong.FlatAppearance.BorderSize = 0;
            btnThemDong.FlatStyle = FlatStyle.Flat;
            btnThemDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemDong.Location = new Point(421, 137);
            btnThemDong.Name = "btnThemDong";
            btnThemDong.Size = new Size(135, 30);
            btnThemDong.TabIndex = 9;
            btnThemDong.Text = "+ Thêm dòng";
            btnThemDong.UseVisualStyleBackColor = false;
            btnThemDong.Click += btnThemDong_Click;
            // 
            // btnXoaDong
            // 
            btnXoaDong.BackColor = Color.White;
            btnXoaDong.FlatAppearance.BorderColor = Color.IndianRed;
            btnXoaDong.FlatStyle = FlatStyle.Flat;
            btnXoaDong.ForeColor = Color.Firebrick;
            btnXoaDong.Location = new Point(562, 137);
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.Size = new Size(91, 30);
            btnXoaDong.TabIndex = 10;
            btnXoaDong.Text = "Xóa dòng";
            btnXoaDong.UseVisualStyleBackColor = false;
            // 
            // dgvChiTietTam
            // 
            dgvChiTietTam.AllowUserToAddRows = false;
            dgvChiTietTam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietTam.BackgroundColor = Color.White;
            dgvChiTietTam.ColumnHeadersHeight = 30;
            dgvChiTietTam.Location = new Point(20, 182);
            dgvChiTietTam.Name = "dgvChiTietTam";
            dgvChiTietTam.ReadOnly = true;
            dgvChiTietTam.RowHeadersVisible = false;
            dgvChiTietTam.RowHeadersWidth = 51;
            dgvChiTietTam.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietTam.Size = new Size(600, 210);
            dgvChiTietTam.TabIndex = 11;
            // 
            // btnLuuPhieu
            // 
            btnLuuPhieu.BackColor = Color.FromArgb(118, 158, 102);
            btnLuuPhieu.FlatAppearance.BorderSize = 0;
            btnLuuPhieu.FlatStyle = FlatStyle.Flat;
            btnLuuPhieu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuuPhieu.ForeColor = Color.White;
            btnLuuPhieu.Location = new Point(360, 408);
            btnLuuPhieu.Name = "btnLuuPhieu";
            btnLuuPhieu.Size = new Size(140, 36);
            btnLuuPhieu.TabIndex = 12;
            btnLuuPhieu.Text = "Lưu phiếu kho";
            btnLuuPhieu.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.White;
            btnHuy.FlatAppearance.BorderColor = Color.Silver;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Location = new Point(510, 408);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(110, 36);
            btnHuy.TabIndex = 13;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // frmLapPhieuKho
            // 
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(675, 460);
            Controls.Add(lblTieuDePhieu);
            Controls.Add(lblNgayLap);
            Controls.Add(dtpNgayLap);
            Controls.Add(lblGhiChu);
            Controls.Add(txtGhiChu);
            Controls.Add(lblChonHoa);
            Controls.Add(cboSanPham);
            Controls.Add(lblSoLuong);
            Controls.Add(nudSoLuong);
            Controls.Add(btnThemDong);
            Controls.Add(btnXoaDong);
            Controls.Add(dgvChiTietTam);
            Controls.Add(btnLuuPhieu);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLapPhieuKho";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lập phiếu kho";
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietTam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}