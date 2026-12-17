namespace QuanLiCuaHangHoa.GUI.SanPham
{
    partial class SanPhamPage
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblTieuDe;
        private Button btnQuanLyDanhMuc;
        private Button btnThemMoi;
        private TextBox txtTimKiem;
        private ComboBox cboDanhMuc;
        private ComboBox cboTrangThaiTon;
        private Button btnLamMoi;
        private Panel pnlChiTiet;
        private Label lblChiTietTitle;
        private PictureBox picPreview;
        private Button btnChonAnh;
        private Button btnXoaAnh;
        private Label lblMaSP;
        private TextBox txtMaSP;
        private Label lblTenSP;
        private TextBox txtTenSP;
        private Label lblDanhMuc;
        private ComboBox cboDanhMucChiTiet;
        private Label lblGiaNhap;
        private TextBox txtGiaNhap;
        private Label lblGiaBan;
        private TextBox txtGiaBan;
        private Label lblSoLuongTon;
        private TextBox txtSoLuongTon;
        private Label lblTonToiThieu;
        private NumericUpDown nudTonToiThieu;
        private Button btnLuu;
        private Button btnHuy;
        private FlowLayoutPanel flpSanPham;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTieuDe = new Label();
            btnQuanLyDanhMuc = new Button();
            btnThemMoi = new Button();
            txtTimKiem = new TextBox();
            cboDanhMuc = new ComboBox();
            cboTrangThaiTon = new ComboBox();
            btnLamMoi = new Button();
            pnlChiTiet = new Panel();
            lblChiTietTitle = new Label();
            picPreview = new PictureBox();
            btnChonAnh = new Button();
            btnXoaAnh = new Button();
            lblMaSP = new Label();
            txtMaSP = new TextBox();
            lblTenSP = new Label();
            txtTenSP = new TextBox();
            lblDanhMuc = new Label();
            cboDanhMucChiTiet = new ComboBox();
            lblGiaNhap = new Label();
            txtGiaNhap = new TextBox();
            lblGiaBan = new Label();
            txtGiaBan = new TextBox();
            lblSoLuongTon = new Label();
            txtSoLuongTon = new TextBox();
            lblTonToiThieu = new Label();
            nudTonToiThieu = new NumericUpDown();
            btnLuu = new Button();
            btnHuy = new Button();
            flpSanPham = new FlowLayoutPanel();
            pnlTop.SuspendLayout();
            pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTonToiThieu).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(250, 247, 242);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Controls.Add(btnQuanLyDanhMuc);
            pnlTop.Controls.Add(btnThemMoi);
            pnlTop.Controls.Add(txtTimKiem);
            pnlTop.Controls.Add(cboDanhMuc);
            pnlTop.Controls.Add(cboTrangThaiTon);
            pnlTop.Controls.Add(btnLamMoi);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1499, 105);
            pnlTop.TabIndex = 2;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 31, 30);
            lblTieuDe.Location = new Point(20, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(237, 37);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Hoa và sản phẩm";
            // 
            // btnQuanLyDanhMuc
            // 
            btnQuanLyDanhMuc.BackColor = Color.White;
            btnQuanLyDanhMuc.FlatAppearance.BorderColor = Color.FromArgb(200, 155, 66);
            btnQuanLyDanhMuc.FlatStyle = FlatStyle.Flat;
            btnQuanLyDanhMuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuanLyDanhMuc.ForeColor = Color.FromArgb(140, 100, 30);
            btnQuanLyDanhMuc.Location = new Point(705, 15);
            btnQuanLyDanhMuc.Name = "btnQuanLyDanhMuc";
            btnQuanLyDanhMuc.Size = new Size(169, 36);
            btnQuanLyDanhMuc.TabIndex = 1;
            btnQuanLyDanhMuc.Text = "Quản lý danh mục";
            btnQuanLyDanhMuc.UseVisualStyleBackColor = false;
            // 
            // btnThemMoi
            // 
            btnThemMoi.BackColor = Color.FromArgb(200, 155, 66);
            btnThemMoi.FlatAppearance.BorderSize = 0;
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemMoi.ForeColor = Color.White;
            btnThemMoi.Location = new Point(880, 15);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(140, 36);
            btnThemMoi.TabIndex = 2;
            btnThemMoi.Text = "+ Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(20, 62);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập tên hoa hoặc mã SP...";
            txtTimKiem.Size = new Size(260, 29);
            txtTimKiem.TabIndex = 3;
            // 
            // cboDanhMuc
            // 
            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMuc.Font = new Font("Segoe UI", 9.5F);
            cboDanhMuc.Location = new Point(292, 62);
            cboDanhMuc.Name = "cboDanhMuc";
            cboDanhMuc.Size = new Size(175, 29);
            cboDanhMuc.TabIndex = 4;
            // 
            // cboTrangThaiTon
            // 
            cboTrangThaiTon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiTon.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiTon.Items.AddRange(new object[] { "Tồn kho: Tất cả", "Còn hàng", "Sắp hết hàng", "Hết hàng" });
            cboTrangThaiTon.Location = new Point(479, 62);
            cboTrangThaiTon.Name = "cboTrangThaiTon";
            cboTrangThaiTon.Size = new Size(165, 29);
            cboTrangThaiTon.TabIndex = 5;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(239, 226, 200);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.Location = new Point(656, 62);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(80, 28);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.BackColor = Color.White;
            pnlChiTiet.Controls.Add(lblChiTietTitle);
            pnlChiTiet.Controls.Add(picPreview);
            pnlChiTiet.Controls.Add(btnChonAnh);
            pnlChiTiet.Controls.Add(btnXoaAnh);
            pnlChiTiet.Controls.Add(lblMaSP);
            pnlChiTiet.Controls.Add(txtMaSP);
            pnlChiTiet.Controls.Add(lblTenSP);
            pnlChiTiet.Controls.Add(txtTenSP);
            pnlChiTiet.Controls.Add(lblDanhMuc);
            pnlChiTiet.Controls.Add(cboDanhMucChiTiet);
            pnlChiTiet.Controls.Add(lblGiaNhap);
            pnlChiTiet.Controls.Add(txtGiaNhap);
            pnlChiTiet.Controls.Add(lblGiaBan);
            pnlChiTiet.Controls.Add(txtGiaBan);
            pnlChiTiet.Controls.Add(lblSoLuongTon);
            pnlChiTiet.Controls.Add(txtSoLuongTon);
            pnlChiTiet.Controls.Add(lblTonToiThieu);
            pnlChiTiet.Controls.Add(nudTonToiThieu);
            pnlChiTiet.Controls.Add(btnLuu);
            pnlChiTiet.Controls.Add(btnHuy);
            pnlChiTiet.Dock = DockStyle.Right;
            pnlChiTiet.Location = new Point(1184, 105);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Padding = new Padding(15);
            pnlChiTiet.Size = new Size(315, 656);
            pnlChiTiet.TabIndex = 1;
            // 
            // lblChiTietTitle
            // 
            lblChiTietTitle.AutoSize = true;
            lblChiTietTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChiTietTitle.ForeColor = Color.FromArgb(35, 31, 30);
            lblChiTietTitle.Location = new Point(16, 12);
            lblChiTietTitle.Name = "lblChiTietTitle";
            lblChiTietTitle.Size = new Size(178, 28);
            lblChiTietTitle.TabIndex = 0;
            lblChiTietTitle.Text = "Chi tiết sản phẩm";
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.FromArgb(234, 228, 220);
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(16, 44);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(115, 120);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;
            // 
            // btnChonAnh
            // 
            btnChonAnh.BackColor = Color.White;
            btnChonAnh.FlatAppearance.BorderColor = Color.FromArgb(200, 155, 66);
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh.ForeColor = Color.FromArgb(140, 100, 30);
            btnChonAnh.Location = new Point(145, 58);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(148, 34);
            btnChonAnh.TabIndex = 2;
            btnChonAnh.Text = "Chọn ảnh...";
            btnChonAnh.UseVisualStyleBackColor = false;
            // 
            // btnXoaAnh
            // 
            btnXoaAnh.BackColor = Color.White;
            btnXoaAnh.FlatAppearance.BorderColor = Color.Silver;
            btnXoaAnh.FlatStyle = FlatStyle.Flat;
            btnXoaAnh.Font = new Font("Segoe UI", 9F);
            btnXoaAnh.Location = new Point(145, 102);
            btnXoaAnh.Name = "btnXoaAnh";
            btnXoaAnh.Size = new Size(148, 32);
            btnXoaAnh.TabIndex = 3;
            btnXoaAnh.Text = "Xóa ảnh";
            btnXoaAnh.UseVisualStyleBackColor = false;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblMaSP.Location = new Point(16, 174);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(127, 20);
            lblMaSP.TabIndex = 4;
            lblMaSP.Text = "Mã SP (Tự tăng):";
            // 
            // txtMaSP
            // 
            txtMaSP.BackColor = Color.FromArgb(236, 232, 225);
            txtMaSP.Location = new Point(16, 193);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.ReadOnly = true;
            txtMaSP.Size = new Size(277, 30);
            txtMaSP.TabIndex = 5;
            // 
            // lblTenSP
            // 
            lblTenSP.AutoSize = true;
            lblTenSP.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTenSP.Location = new Point(16, 226);
            lblTenSP.Name = "lblTenSP";
            lblTenSP.Size = new Size(174, 20);
            lblTenSP.TabIndex = 6;
            lblTenSP.Text = "Tên hoa / sản phẩm (*):";
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(16, 245);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(277, 30);
            txtTenSP.TabIndex = 7;
            // 
            // lblDanhMuc
            // 
            lblDanhMuc.AutoSize = true;
            lblDanhMuc.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDanhMuc.Location = new Point(16, 278);
            lblDanhMuc.Name = "lblDanhMuc";
            lblDanhMuc.Size = new Size(107, 20);
            lblDanhMuc.TabIndex = 8;
            lblDanhMuc.Text = "Danh mục (*):";
            // 
            // cboDanhMucChiTiet
            // 
            cboDanhMucChiTiet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMucChiTiet.Location = new Point(16, 297);
            cboDanhMucChiTiet.Name = "cboDanhMucChiTiet";
            cboDanhMucChiTiet.Size = new Size(277, 31);
            cboDanhMucChiTiet.TabIndex = 9;
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblGiaNhap.Location = new Point(16, 330);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(124, 20);
            lblGiaNhap.TabIndex = 10;
            lblGiaNhap.Text = "Giá nhập (VNĐ):";
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.Location = new Point(16, 349);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(277, 30);
            txtGiaNhap.TabIndex = 11;
            // 
            // lblGiaBan
            // 
            lblGiaBan.AutoSize = true;
            lblGiaBan.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblGiaBan.Location = new Point(16, 382);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(126, 20);
            lblGiaBan.TabIndex = 12;
            lblGiaBan.Text = "Giá bán (VNĐ *):";
            // 
            // txtGiaBan
            // 
            txtGiaBan.Location = new Point(16, 401);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Size = new Size(277, 30);
            txtGiaBan.TabIndex = 13;
            // 
            // lblSoLuongTon
            // 
            lblSoLuongTon.AutoSize = true;
            lblSoLuongTon.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSoLuongTon.Location = new Point(16, 434);
            lblSoLuongTon.Name = "lblSoLuongTon";
            lblSoLuongTon.Size = new Size(211, 20);
            lblSoLuongTon.TabIndex = 14;
            lblSoLuongTon.Text = "Số lượng tồn (Kho cập nhật):";
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.BackColor = Color.FromArgb(236, 232, 225);
            txtSoLuongTon.Location = new Point(16, 453);
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.ReadOnly = true;
            txtSoLuongTon.Size = new Size(277, 30);
            txtSoLuongTon.TabIndex = 15;
            // 
            // lblTonToiThieu
            // 
            lblTonToiThieu.AutoSize = true;
            lblTonToiThieu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTonToiThieu.Location = new Point(16, 486);
            lblTonToiThieu.Name = "lblTonToiThieu";
            lblTonToiThieu.Size = new Size(192, 20);
            lblTonToiThieu.TabIndex = 16;
            lblTonToiThieu.Text = "Tồn tối thiểu cảnh báo đỏ:";
            // 
            // nudTonToiThieu
            // 
            nudTonToiThieu.Location = new Point(16, 505);
            nudTonToiThieu.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudTonToiThieu.Name = "nudTonToiThieu";
            nudTonToiThieu.Size = new Size(277, 30);
            nudTonToiThieu.TabIndex = 17;
            nudTonToiThieu.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(200, 155, 66);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(16, 552);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(134, 38);
            btnLuu.TabIndex = 18;
            btnLuu.Text = "Lưu thông tin";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.White;
            btnHuy.FlatAppearance.BorderColor = Color.Silver;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9.5F);
            btnHuy.Location = new Point(159, 552);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(134, 38);
            btnHuy.TabIndex = 19;
            btnHuy.Text = "Hủy thao tác";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // flpSanPham
            // 
            flpSanPham.AutoScroll = true;
            flpSanPham.BackColor = Color.FromArgb(245, 240, 232);
            flpSanPham.Dock = DockStyle.Fill;
            flpSanPham.Location = new Point(0, 105);
            flpSanPham.Name = "flpSanPham";
            flpSanPham.Padding = new Padding(12);
            flpSanPham.Size = new Size(1184, 656);
            flpSanPham.TabIndex = 0;
            // 
            // SanPhamPage
            // 
            BackColor = Color.FromArgb(250, 247, 242);
            Controls.Add(flpSanPham);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlTop);
            Name = "SanPhamPage";
            Size = new Size(1499, 761);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlChiTiet.ResumeLayout(false);
            pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTonToiThieu).EndInit();
            ResumeLayout(false);
        }
    }
}