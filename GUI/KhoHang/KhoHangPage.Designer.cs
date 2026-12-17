namespace QuanLiCuaHangHoa.GUI.KhoHang
{
    partial class KhoHangPage
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnXuatKho;
        private Button btnNhapKho;
        private Panel pnlCanhBao;
        private Label lblCanhBaoTitle;
        private Label lblSoMatHangThieu;
        private DataGridView dgvCanhBao;
        private Panel pnlFilterKho;
        private Label lblLoaiPhieu;
        private ComboBox cboLoaiPhieu;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnLocPhieu;
        private Button btnLamMoiKho;
        private Panel pnlPhieuKho;
        private Label lblPhieuKhoTitle;
        private DataGridView dgvPhieuKho;
        private Panel pnlChiTietPhieu;
        private Label lblChiTietPhieuTitle;
        private DataGridView dgvChiTietPhieuKho;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnXuatKho = new Button();
            btnNhapKho = new Button();
            pnlCanhBao = new Panel();
            lblCanhBaoTitle = new Label();
            lblSoMatHangThieu = new Label();
            dgvCanhBao = new DataGridView();
            pnlFilterKho = new Panel();
            lblLoaiPhieu = new Label();
            cboLoaiPhieu = new ComboBox();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnLocPhieu = new Button();
            btnLamMoiKho = new Button();
            pnlPhieuKho = new Panel();
            lblPhieuKhoTitle = new Label();
            dgvPhieuKho = new DataGridView();
            pnlChiTietPhieu = new Panel();
            lblChiTietPhieuTitle = new Label();
            dgvChiTietPhieuKho = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBao).BeginInit();
            pnlFilterKho.SuspendLayout();
            pnlPhieuKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuKho).BeginInit();
            pnlChiTietPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuKho).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnXuatKho);
            pnlHeader.Controls.Add(btnNhapKho);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1483, 62);
            pnlHeader.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 31, 30);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(243, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý Kho hàng";
            // 
            // btnXuatKho
            // 
            btnXuatKho.BackColor = Color.FromArgb(254, 243, 199);
            btnXuatKho.FlatAppearance.BorderColor = Color.FromArgb(217, 119, 6);
            btnXuatKho.FlatStyle = FlatStyle.Flat;
            btnXuatKho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXuatKho.ForeColor = Color.FromArgb(180, 83, 9);
            btnXuatKho.Location = new Point(652, 14);
            btnXuatKho.Name = "btnXuatKho";
            btnXuatKho.Size = new Size(183, 36);
            btnXuatKho.TabIndex = 1;
            btnXuatKho.Text = "+ Lập phiếu xuất kho";
            btnXuatKho.UseVisualStyleBackColor = false;
            // 
            // btnNhapKho
            // 
            btnNhapKho.BackColor = Color.FromArgb(200, 155, 66);
            btnNhapKho.FlatAppearance.BorderSize = 0;
            btnNhapKho.FlatStyle = FlatStyle.Flat;
            btnNhapKho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNhapKho.ForeColor = Color.White;
            btnNhapKho.Location = new Point(855, 14);
            btnNhapKho.Name = "btnNhapKho";
            btnNhapKho.Size = new Size(187, 36);
            btnNhapKho.TabIndex = 2;
            btnNhapKho.Text = "+ Lập phiếu nhập kho";
            btnNhapKho.UseVisualStyleBackColor = false;
            // 
            // pnlCanhBao
            // 
            pnlCanhBao.BackColor = Color.FromArgb(255, 235, 238);
            pnlCanhBao.BorderStyle = BorderStyle.FixedSingle;
            pnlCanhBao.Controls.Add(lblCanhBaoTitle);
            pnlCanhBao.Controls.Add(lblSoMatHangThieu);
            pnlCanhBao.Controls.Add(dgvCanhBao);
            pnlCanhBao.Location = new Point(20, 66);
            pnlCanhBao.Name = "pnlCanhBao";
            pnlCanhBao.Size = new Size(1022, 175);
            pnlCanhBao.TabIndex = 3;
            // 
            // lblCanhBaoTitle
            // 
            lblCanhBaoTitle.AutoSize = true;
            lblCanhBaoTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCanhBaoTitle.ForeColor = Color.FromArgb(198, 40, 40);
            lblCanhBaoTitle.Location = new Point(12, 8);
            lblCanhBaoTitle.Name = "lblCanhBaoTitle";
            lblCanhBaoTitle.Size = new Size(630, 21);
            lblCanhBaoTitle.TabIndex = 0;
            lblCanhBaoTitle.Text = "CẢNH BÁO ĐỎ — MẶT HÀNG SẮP HẾT / HẾT HÀNG (SoLuongTon <= TonToiThieu)";
            // 
            // lblSoMatHangThieu
            // 
            lblSoMatHangThieu.AutoSize = true;
            lblSoMatHangThieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoMatHangThieu.ForeColor = Color.FromArgb(198, 40, 40);
            lblSoMatHangThieu.Location = new Point(850, 8);
            lblSoMatHangThieu.Name = "lblSoMatHangThieu";
            lblSoMatHangThieu.Size = new Size(156, 20);
            lblSoMatHangThieu.TabIndex = 1;
            lblSoMatHangThieu.Text = "0 mặt hàng cần nhập";
            // 
            // dgvCanhBao
            // 
            dgvCanhBao.AllowUserToAddRows = false;
            dgvCanhBao.AllowUserToDeleteRows = false;
            dgvCanhBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCanhBao.BackgroundColor = Color.White;
            dgvCanhBao.BorderStyle = BorderStyle.None;
            dgvCanhBao.ColumnHeadersHeight = 30;
            dgvCanhBao.Location = new Point(12, 32);
            dgvCanhBao.Name = "dgvCanhBao";
            dgvCanhBao.ReadOnly = true;
            dgvCanhBao.RowHeadersVisible = false;
            dgvCanhBao.RowHeadersWidth = 51;
            dgvCanhBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCanhBao.Size = new Size(994, 130);
            dgvCanhBao.TabIndex = 2;
            // 
            // pnlFilterKho
            // 
            pnlFilterKho.Controls.Add(lblLoaiPhieu);
            pnlFilterKho.Controls.Add(cboLoaiPhieu);
            pnlFilterKho.Controls.Add(lblTuNgay);
            pnlFilterKho.Controls.Add(dtpTuNgay);
            pnlFilterKho.Controls.Add(lblDenNgay);
            pnlFilterKho.Controls.Add(dtpDenNgay);
            pnlFilterKho.Controls.Add(btnLocPhieu);
            pnlFilterKho.Controls.Add(btnLamMoiKho);
            pnlFilterKho.Location = new Point(20, 248);
            pnlFilterKho.Name = "pnlFilterKho";
            pnlFilterKho.Size = new Size(1022, 40);
            pnlFilterKho.TabIndex = 2;
            // 
            // lblLoaiPhieu
            // 
            lblLoaiPhieu.AutoSize = true;
            lblLoaiPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLoaiPhieu.Location = new Point(0, 10);
            lblLoaiPhieu.Name = "lblLoaiPhieu";
            lblLoaiPhieu.Size = new Size(85, 20);
            lblLoaiPhieu.TabIndex = 0;
            lblLoaiPhieu.Text = "Loại phiếu:";
            // 
            // cboLoaiPhieu
            // 
            cboLoaiPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhieu.Items.AddRange(new object[] { "Tất cả", "Nhập", "Xuất" });
            cboLoaiPhieu.Location = new Point(89, 5);
            cboLoaiPhieu.Name = "cboLoaiPhieu";
            cboLoaiPhieu.Size = new Size(120, 31);
            cboLoaiPhieu.TabIndex = 1;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTuNgay.Location = new Point(215, 10);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(70, 20);
            lblTuNgay.TabIndex = 2;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(289, 7);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(125, 30);
            dtpTuNgay.TabIndex = 3;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDenNgay.Location = new Point(420, 10);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(79, 20);
            lblDenNgay.TabIndex = 4;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(501, 6);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(125, 30);
            dtpDenNgay.TabIndex = 5;
            // 
            // btnLocPhieu
            // 
            btnLocPhieu.BackColor = Color.FromArgb(239, 226, 200);
            btnLocPhieu.FlatAppearance.BorderSize = 0;
            btnLocPhieu.FlatStyle = FlatStyle.Flat;
            btnLocPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLocPhieu.Location = new Point(632, 5);
            btnLocPhieu.Name = "btnLocPhieu";
            btnLocPhieu.Size = new Size(90, 29);
            btnLocPhieu.TabIndex = 6;
            btnLocPhieu.Text = "Lọc phiếu";
            btnLocPhieu.UseVisualStyleBackColor = false;
            // 
            // btnLamMoiKho
            // 
            btnLamMoiKho.BackColor = Color.White;
            btnLamMoiKho.FlatAppearance.BorderColor = Color.Silver;
            btnLamMoiKho.FlatStyle = FlatStyle.Flat;
            btnLamMoiKho.Font = new Font("Segoe UI", 9F);
            btnLamMoiKho.Location = new Point(730, 5);
            btnLamMoiKho.Name = "btnLamMoiKho";
            btnLamMoiKho.Size = new Size(85, 29);
            btnLamMoiKho.TabIndex = 7;
            btnLamMoiKho.Text = "Làm mới";
            btnLamMoiKho.UseVisualStyleBackColor = false;
            // 
            // pnlPhieuKho
            // 
            pnlPhieuKho.BackColor = Color.White;
            pnlPhieuKho.BorderStyle = BorderStyle.FixedSingle;
            pnlPhieuKho.Controls.Add(lblPhieuKhoTitle);
            pnlPhieuKho.Controls.Add(dgvPhieuKho);
            pnlPhieuKho.Location = new Point(20, 295);
            pnlPhieuKho.Name = "pnlPhieuKho";
            pnlPhieuKho.Size = new Size(600, 405);
            pnlPhieuKho.TabIndex = 1;
            // 
            // lblPhieuKhoTitle
            // 
            lblPhieuKhoTitle.AutoSize = true;
            lblPhieuKhoTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhieuKhoTitle.Location = new Point(12, 10);
            lblPhieuKhoTitle.Name = "lblPhieuKhoTitle";
            lblPhieuKhoTitle.Size = new Size(366, 23);
            lblPhieuKhoTitle.TabIndex = 0;
            lblPhieuKhoTitle.Text = "Danh sách phiếu nhập / xuất kho (PhieuKho)";
            // 
            // dgvPhieuKho
            // 
            dgvPhieuKho.AllowUserToAddRows = false;
            dgvPhieuKho.AllowUserToDeleteRows = false;
            dgvPhieuKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuKho.BackgroundColor = Color.White;
            dgvPhieuKho.BorderStyle = BorderStyle.None;
            dgvPhieuKho.ColumnHeadersHeight = 32;
            dgvPhieuKho.Location = new Point(12, 38);
            dgvPhieuKho.Name = "dgvPhieuKho";
            dgvPhieuKho.ReadOnly = true;
            dgvPhieuKho.RowHeadersVisible = false;
            dgvPhieuKho.RowHeadersWidth = 51;
            dgvPhieuKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuKho.Size = new Size(574, 353);
            dgvPhieuKho.TabIndex = 1;
            // 
            // pnlChiTietPhieu
            // 
            pnlChiTietPhieu.BackColor = Color.White;
            pnlChiTietPhieu.BorderStyle = BorderStyle.FixedSingle;
            pnlChiTietPhieu.Controls.Add(lblChiTietPhieuTitle);
            pnlChiTietPhieu.Controls.Add(dgvChiTietPhieuKho);
            pnlChiTietPhieu.Location = new Point(635, 295);
            pnlChiTietPhieu.Name = "pnlChiTietPhieu";
            pnlChiTietPhieu.Size = new Size(407, 405);
            pnlChiTietPhieu.TabIndex = 0;
            // 
            // lblChiTietPhieuTitle
            // 
            lblChiTietPhieuTitle.AutoSize = true;
            lblChiTietPhieuTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChiTietPhieuTitle.ForeColor = Color.FromArgb(140, 100, 30);
            lblChiTietPhieuTitle.Location = new Point(12, 10);
            lblChiTietPhieuTitle.Name = "lblChiTietPhieuTitle";
            lblChiTietPhieuTitle.Size = new Size(303, 23);
            lblChiTietPhieuTitle.TabIndex = 0;
            lblChiTietPhieuTitle.Text = "Chi tiết phiếu kho (ChiTietPhieuKho)";
            // 
            // dgvChiTietPhieuKho
            // 
            dgvChiTietPhieuKho.AllowUserToAddRows = false;
            dgvChiTietPhieuKho.AllowUserToDeleteRows = false;
            dgvChiTietPhieuKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietPhieuKho.BackgroundColor = Color.White;
            dgvChiTietPhieuKho.BorderStyle = BorderStyle.None;
            dgvChiTietPhieuKho.ColumnHeadersHeight = 32;
            dgvChiTietPhieuKho.Location = new Point(12, 38);
            dgvChiTietPhieuKho.Name = "dgvChiTietPhieuKho";
            dgvChiTietPhieuKho.ReadOnly = true;
            dgvChiTietPhieuKho.RowHeadersVisible = false;
            dgvChiTietPhieuKho.RowHeadersWidth = 51;
            dgvChiTietPhieuKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietPhieuKho.Size = new Size(359, 353);
            dgvChiTietPhieuKho.TabIndex = 1;
            // 
            // KhoHangPage
            // 
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(pnlChiTietPhieu);
            Controls.Add(pnlPhieuKho);
            Controls.Add(pnlFilterKho);
            Controls.Add(pnlCanhBao);
            Controls.Add(pnlHeader);
            Name = "KhoHangPage";
            Size = new Size(1483, 719);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCanhBao.ResumeLayout(false);
            pnlCanhBao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBao).EndInit();
            pnlFilterKho.ResumeLayout(false);
            pnlFilterKho.PerformLayout();
            pnlPhieuKho.ResumeLayout(false);
            pnlPhieuKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuKho).EndInit();
            pnlChiTietPhieu.ResumeLayout(false);
            pnlChiTietPhieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuKho).EndInit();
            ResumeLayout(false);
        }
    }
}