namespace QuanLiCuaHangHoa.GUI.SanPham
{
    partial class ucSanPhamCard
    {
        private System.ComponentModel.IContainer components = null;
        public PictureBox picAnhHoa;
        public Label lblMaVaDanhMuc;
        public Label lblTonKho;
        public Label lblTenSP;
        public Label lblGiaNhap;
        public Label lblGiaBan;
        public Button btnSua;
        public Button btnXoa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picAnhHoa = new PictureBox();
            lblMaVaDanhMuc = new Label();
            lblTonKho = new Label();
            lblTenSP = new Label();
            lblGiaNhap = new Label();
            lblGiaBan = new Label();
            btnSua = new Button();
            btnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)picAnhHoa).BeginInit();
            SuspendLayout();

            // picAnhHoa
            picAnhHoa.BackColor = Color.FromArgb(234, 228, 220);
            picAnhHoa.Location = new Point(10, 10);
            picAnhHoa.Name = "picAnhHoa";
            picAnhHoa.Size = new Size(195, 145);
            picAnhHoa.SizeMode = PictureBoxSizeMode.Zoom;
            picAnhHoa.TabStop = false;

            // lblMaVaDanhMuc
            lblMaVaDanhMuc.AutoSize = true;
            lblMaVaDanhMuc.Font = new Font("Segoe UI", 8F);
            lblMaVaDanhMuc.ForeColor = Color.FromArgb(110, 102, 95);
            lblMaVaDanhMuc.Location = new Point(10, 163);
            lblMaVaDanhMuc.Name = "lblMaVaDanhMuc";
            lblMaVaDanhMuc.Text = "SP01 - Hoa bó";

            // lblTonKho
            lblTonKho.BackColor = Color.FromArgb(232, 245, 233);
            lblTonKho.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTonKho.ForeColor = Color.FromArgb(46, 125, 50);
            lblTonKho.Location = new Point(135, 160);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(70, 21);
            lblTonKho.Text = "Tồn: 14";
            lblTonKho.TextAlign = ContentAlignment.MiddleCenter;

            // lblTenSP
            lblTenSP.AutoEllipsis = true;
            lblTenSP.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTenSP.ForeColor = Color.FromArgb(35, 31, 30);
            lblTenSP.Location = new Point(10, 185);
            lblTenSP.Name = "lblTenSP";
            lblTenSP.Size = new Size(195, 22);
            lblTenSP.Text = "Bó Hoa Hồng Đỏ";

            // lblGiaNhap
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Font = new Font("Segoe UI", 8.5F);
            lblGiaNhap.ForeColor = Color.FromArgb(110, 102, 95);
            lblGiaNhap.Location = new Point(10, 208);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Text = "Nhập: 140.000 đ";

            // lblGiaBan
            lblGiaBan.AutoSize = true;
            lblGiaBan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGiaBan.ForeColor = Color.FromArgb(156, 115, 43);
            lblGiaBan.Location = new Point(10, 227);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Text = "Bán: 250.000 đ";

            // btnSua
            btnSua.BackColor = Color.FromArgb(239, 226, 200);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.FromArgb(35, 31, 30);
            btnSua.Location = new Point(10, 252);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(93, 27);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;

            // btnXoa
            btnXoa.BackColor = Color.FromArgb(198, 40, 40);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(112, 252);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(93, 27);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;

            // ucSanPhamCard
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(picAnhHoa);
            Controls.Add(lblMaVaDanhMuc);
            Controls.Add(lblTonKho);
            Controls.Add(lblTenSP);
            Controls.Add(lblGiaNhap);
            Controls.Add(lblGiaBan);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Margin = new Padding(8);
            Name = "ucSanPhamCard";
            Size = new Size(215, 288);
            ((System.ComponentModel.ISupportInitialize)picAnhHoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}