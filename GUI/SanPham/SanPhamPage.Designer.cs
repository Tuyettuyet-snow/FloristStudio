
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLiCuaHangHoa.GUI.SanPham
{
    partial class SanPhamPage
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Panel pnlHeader;
        private Panel pnlFilter;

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
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            pnlTop = new Panel();
            pnlHeader = new Panel();
            pnlFilter = new Panel();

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
            pnlHeader.SuspendLayout();
            pnlFilter.SuspendLayout();
            pnlChiTiet.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTonToiThieu).BeginInit();

            SuspendLayout();

            // =================================================
            // PAGE
            // =================================================

            Name = "SanPhamPage";
            BackColor = Color.FromArgb(248, 246, 241);
            MinimumSize = new Size(900, 600);
            Size = new Size(1280, 720);
            AutoScaleMode = AutoScaleMode.Font;

            // =================================================
            // TOP AREA
            // =================================================

            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 112;
            pnlTop.Padding = new Padding(18, 8, 18, 8);
            pnlTop.BackColor = Color.FromArgb(248, 246, 241);
            pnlTop.Name = "pnlTop";

            // Header row
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 48;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.BackColor = Color.Transparent;

            lblTieuDe.Text = "Hoa và sản phẩm";
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(0, 8);
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(47, 53, 43);

            btnThemMoi.Text = "+ Thêm mới";
            btnThemMoi.Size = new Size(126, 36);
            btnThemMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemMoi.BackColor = Color.FromArgb(104, 151, 96);
            btnThemMoi.ForeColor = Color.White;
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.FlatAppearance.BorderSize = 0;
            btnThemMoi.Cursor = Cursors.Hand;
            btnThemMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnQuanLyDanhMuc.Text = "Quản lý danh mục";
            btnQuanLyDanhMuc.Size = new Size(155, 36);
            btnQuanLyDanhMuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuanLyDanhMuc.BackColor = Color.White;
            btnQuanLyDanhMuc.ForeColor = Color.FromArgb(77, 119, 72);
            btnQuanLyDanhMuc.FlatStyle = FlatStyle.Flat;
            btnQuanLyDanhMuc.FlatAppearance.BorderColor =
                Color.FromArgb(104, 151, 96);
            btnQuanLyDanhMuc.Cursor = Cursors.Hand;
            btnQuanLyDanhMuc.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Controls.Add(btnQuanLyDanhMuc);
            pnlHeader.Controls.Add(btnThemMoi);

            // Filter row
            pnlFilter.Dock = DockStyle.Fill;
            pnlFilter.Name = "pnlFilter";
            pnlFilter.BackColor = Color.Transparent;

            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.PlaceholderText = "Tìm theo tên hoặc mã sản phẩm...";
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;

            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMuc.Font = new Font("Segoe UI", 9.5F);

            cboTrangThaiTon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiTon.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiTon.Items.AddRange(new object[]
            {
                "Tồn kho: Tất cả",
                "Còn hàng",
                "Sắp hết hàng",
                "Hết hàng"
            });
            cboTrangThaiTon.SelectedIndex = 0;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.BackColor = Color.FromArgb(239, 226, 200);
            btnLamMoi.ForeColor = Color.FromArgb(75, 67, 52);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.Cursor = Cursors.Hand;

            pnlFilter.Controls.Add(txtTimKiem);
            pnlFilter.Controls.Add(cboDanhMuc);
            pnlFilter.Controls.Add(cboTrangThaiTon);
            pnlFilter.Controls.Add(btnLamMoi);

            pnlTop.Controls.Add(pnlFilter);
            pnlTop.Controls.Add(pnlHeader);

            pnlTop.Resize += (s, e) => CanChinhThanhCongCu();
            pnlHeader.Resize += (s, e) => CanChinhThanhCongCu();
            pnlFilter.Resize += (s, e) => CanChinhThanhCongCu();

            // =================================================
            // DETAIL PANEL
            // =================================================

            pnlChiTiet.Dock = DockStyle.Right;
            pnlChiTiet.Width = 340;
            pnlChiTiet.MinimumSize = new Size(320, 0);
            pnlChiTiet.BackColor = Color.White;
            pnlChiTiet.Padding = new Padding(16);
            pnlChiTiet.AutoScroll = true;
            pnlChiTiet.Name = "pnlChiTiet";

            lblChiTietTitle.Text = "Chi tiết sản phẩm";
            lblChiTietTitle.AutoSize = true;
            lblChiTietTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChiTietTitle.ForeColor = Color.FromArgb(47, 53, 43);

            picPreview.Size = new Size(104, 112);
            picPreview.BackColor = Color.FromArgb(239, 235, 228);
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;

            btnChonAnh.Text = "Chọn ảnh...";
            btnChonAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh.BackColor = Color.White;
            btnChonAnh.ForeColor = Color.FromArgb(77, 119, 72);
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.FlatAppearance.BorderColor =
                Color.FromArgb(104, 151, 96);

            btnXoaAnh.Text = "Xóa ảnh";
            btnXoaAnh.Font = new Font("Segoe UI", 9F);
            btnXoaAnh.BackColor = Color.White;
            btnXoaAnh.FlatStyle = FlatStyle.Flat;
            btnXoaAnh.FlatAppearance.BorderColor = Color.Silver;

            // Labels
            lblMaSP.Text = "Mã sản phẩm (Tự tăng)";
            lblTenSP.Text = "Tên hoa / sản phẩm (*)";
            lblDanhMuc.Text = "Danh mục (*)";
            lblGiaNhap.Text = "Giá nhập (VNĐ)";
            lblGiaBan.Text = "Giá bán (VNĐ) (*)";
            lblSoLuongTon.Text = "Số lượng tồn (Kho cập nhật)";
            lblTonToiThieu.Text = "Tồn tối thiểu cảnh báo";

            Label[] labels =
            {
                lblMaSP, lblTenSP, lblDanhMuc,
                lblGiaNhap, lblGiaBan, lblSoLuongTon,
                lblTonToiThieu
            };

            foreach (Label label in labels)
            {
                label.AutoSize = true;
                label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(76, 72, 65);
            }

            TextBox[] textBoxes =
            {
                txtMaSP, txtTenSP, txtGiaNhap,
                txtGiaBan, txtSoLuongTon
            };

            foreach (TextBox box in textBoxes)
            {
                box.Font = new Font("Segoe UI", 9.5F);
                box.BorderStyle = BorderStyle.FixedSingle;
            }

            txtMaSP.ReadOnly = true;
            txtMaSP.BackColor = Color.FromArgb(241, 239, 234);

            txtSoLuongTon.ReadOnly = true;
            txtSoLuongTon.Text = "0";
            txtSoLuongTon.BackColor = Color.FromArgb(241, 239, 234);

            cboDanhMucChiTiet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMucChiTiet.Font = new Font("Segoe UI", 9.5F);

            nudTonToiThieu.Minimum = 0;
            nudTonToiThieu.Maximum = 1000;
            nudTonToiThieu.Value = 5;
            nudTonToiThieu.Font = new Font("Segoe UI", 9.5F);

            // Save / cancel
            btnLuu.Text = "Lưu thông tin";
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.BackColor = Color.FromArgb(104, 151, 96);
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Cursor = Cursors.Hand;

            btnHuy.Text = "Hủy thao tác";
            btnHuy.Font = new Font("Segoe UI", 9.5F);
            btnHuy.BackColor = Color.White;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.FlatAppearance.BorderColor = Color.Silver;
            btnHuy.Cursor = Cursors.Hand;

            pnlChiTiet.Controls.AddRange(new Control[]
            {
                lblChiTietTitle,
                picPreview,
                btnChonAnh,
                btnXoaAnh,

                lblMaSP, txtMaSP,
                lblTenSP, txtTenSP,
                lblDanhMuc, cboDanhMucChiTiet,
                lblGiaNhap, txtGiaNhap,
                lblGiaBan, txtGiaBan,
                lblSoLuongTon, txtSoLuongTon,
                lblTonToiThieu, nudTonToiThieu,

                btnLuu, btnHuy
            });

            pnlChiTiet.Resize += (s, e) => CanChinhFormChiTiet();

            // =================================================
            // PRODUCT LIST
            // =================================================

            flpSanPham.Dock = DockStyle.Fill;
            flpSanPham.AutoScroll = true;
            flpSanPham.WrapContents = true;
            flpSanPham.FlowDirection = FlowDirection.LeftToRight;
            flpSanPham.Padding = new Padding(12);
            flpSanPham.BackColor = Color.FromArgb(244, 240, 233);
            flpSanPham.Name = "flpSanPham";

            // =================================================
            // ADD CONTROLS
            // =================================================

            Controls.Add(flpSanPham);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlTop);

            pnlTop.ResumeLayout(true);
            pnlHeader.ResumeLayout(true);
            pnlFilter.ResumeLayout(true);
            pnlChiTiet.ResumeLayout(true);

            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTonToiThieu).EndInit();

            ResumeLayout(true);

            CanChinhThanhCongCu();
            CanChinhFormChiTiet();
        }

        // =====================================================
        // RESPONSIVE TOOLBAR
        // =====================================================

        private void CanChinhThanhCongCu()
        {
            if (pnlHeader == null || pnlFilter == null)
                return;

            int headerWidth = pnlHeader.ClientSize.Width;

            btnThemMoi.Location = new Point(
                Math.Max(0, headerWidth - btnThemMoi.Width),
                4
            );

            btnQuanLyDanhMuc.Location = new Point(
                Math.Max(0, btnThemMoi.Left - 10 - btnQuanLyDanhMuc.Width),
                4
            );

            int width = pnlFilter.ClientSize.Width;
            if (width <= 0)
                return;

            int gap = 10;
            int buttonWidth = 82;
            int searchWidth;
            int categoryWidth;
            int statusWidth;

            int remaining = width - buttonWidth - gap * 3;

            if (remaining >= 650)
            {
                searchWidth = (int)(remaining * 0.43);
                categoryWidth = (int)(remaining * 0.27);
                statusWidth = remaining - searchWidth - categoryWidth;
            }
            else
            {
                searchWidth = Math.Max(145, (int)(remaining * 0.40));
                categoryWidth = Math.Max(120, (int)(remaining * 0.29));
                statusWidth = Math.Max(120, remaining - searchWidth - categoryWidth);
            }

            int x = 0;
            int y = 9;

            txtTimKiem.SetBounds(x, y, searchWidth, 30);
            x += searchWidth + gap;

            cboDanhMuc.SetBounds(x, y, categoryWidth, 30);
            x += categoryWidth + gap;

            cboTrangThaiTon.SetBounds(x, y, statusWidth, 30);
            x += statusWidth + gap;

            btnLamMoi.SetBounds(x, y, buttonWidth, 30);
        }

        // =====================================================
        // RESPONSIVE DETAIL FORM
        // =====================================================

        private void CanChinhFormChiTiet()
        {
            if (pnlChiTiet == null)
                return;

            int left = 16;
            int width = Math.Max(230, pnlChiTiet.ClientSize.Width - 32);
            int y = 172;
            int labelHeight = 20;
            int fieldHeight = 30;
            int gap = 52;

            lblChiTietTitle.Location = new Point(left, 12);

            picPreview.SetBounds(left, 45, 104, 112);

            int imageButtonX = 132;
            int imageButtonWidth = Math.Max(100, width - 116);

            btnChonAnh.SetBounds(imageButtonX, 57, imageButtonWidth, 34);
            btnXoaAnh.SetBounds(imageButtonX, 101, imageButtonWidth, 32);

            DatViTriTruong(lblMaSP, txtMaSP, left, y,
                width, labelHeight, fieldHeight);
            y += gap;

            DatViTriTruong(lblTenSP, txtTenSP, left, y,
                width, labelHeight, fieldHeight);
            y += gap;

            lblDanhMuc.Location = new Point(left, y);
            cboDanhMucChiTiet.SetBounds(
                left, y + labelHeight, width, 31);
            y += gap;

            DatViTriTruong(lblGiaNhap, txtGiaNhap, left, y,
                width, labelHeight, fieldHeight);
            y += gap;

            DatViTriTruong(lblGiaBan, txtGiaBan, left, y,
                width, labelHeight, fieldHeight);
            y += gap;

            DatViTriTruong(lblSoLuongTon, txtSoLuongTon, left, y,
                width, labelHeight, fieldHeight);
            y += gap;

            lblTonToiThieu.Location = new Point(left, y);
            nudTonToiThieu.SetBounds(
                left, y + labelHeight, width, 30);

            int buttonY = y + 66;
            int buttonWidth = (width - 10) / 2;

            btnLuu.SetBounds(left, buttonY, buttonWidth, 38);
            btnHuy.SetBounds(
                left + buttonWidth + 10,
                buttonY,
                buttonWidth,
                38
            );
        }

        private static void DatViTriTruong(
            Label label,
            TextBox box,
            int left,
            int top,
            int width,
            int labelHeight,
            int fieldHeight)
        {
            label.Location = new Point(left, top);
            box.SetBounds(
                left,
                top + labelHeight,
                width,
                fieldHeight
            );
        }
    }
}
