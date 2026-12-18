
using System.Drawing;
using System.Windows.Forms;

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

        private TableLayoutPanel layoutCard;
        private TableLayoutPanel layoutThongTin;
        private Panel pnlThongTin;
        private Panel pnlNut;
        private FlowLayoutPanel layoutNut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            if (disposing)
                picAnhHoa?.Image?.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            layoutCard = new TableLayoutPanel();
            layoutThongTin = new TableLayoutPanel();
            pnlThongTin = new Panel();
            pnlNut = new Panel();
            layoutNut = new FlowLayoutPanel();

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

            // CARD
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(8);
            MinimumSize = new Size(210, 310);
            Size = new Size(245, 350);
            Name = "ucSanPhamCard";

            // BỐ CỤC CHÍNH
            layoutCard.Dock = DockStyle.Fill;
            layoutCard.BackColor = Color.White;
            layoutCard.Padding = new Padding(10);
            layoutCard.ColumnCount = 1;
            layoutCard.RowCount = 3;

            layoutCard.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutCard.RowStyles.Add(
                new RowStyle(SizeType.Percent, 52F));

            layoutCard.RowStyles.Add(
                new RowStyle(SizeType.Percent, 35F));

            layoutCard.RowStyles.Add(
                new RowStyle(SizeType.Percent, 13F));

            // ẢNH SẢN PHẨM
            picAnhHoa.Dock = DockStyle.Fill;
            picAnhHoa.BackColor = Color.FromArgb(234, 228, 220);
            picAnhHoa.SizeMode = PictureBoxSizeMode.Zoom;
            picAnhHoa.Margin = new Padding(0, 0, 0, 8);
            picAnhHoa.TabStop = false;
            picAnhHoa.Name = "picAnhHoa";

            // VÙNG THÔNG TIN
            layoutThongTin.Dock = DockStyle.Fill;
            layoutThongTin.ColumnCount = 1;
            layoutThongTin.RowCount = 4;
            layoutThongTin.Margin = new Padding(0);

            layoutThongTin.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layoutThongTin.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 25F));

            layoutThongTin.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            layoutThongTin.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            layoutThongTin.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50F));

            // DÒNG MÃ + TỒN KHO
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Margin = new Padding(0);

            lblMaVaDanhMuc.Dock = DockStyle.Fill;
            lblMaVaDanhMuc.Font = new Font("Segoe UI", 8F);
            lblMaVaDanhMuc.ForeColor = Color.FromArgb(110, 102, 95);
            lblMaVaDanhMuc.AutoEllipsis = true;
            lblMaVaDanhMuc.Text = "SP01 - Hoa bó";
            lblMaVaDanhMuc.TextAlign = ContentAlignment.MiddleLeft;

            lblTonKho.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;
            lblTonKho.Size = new Size(76, 22);
            lblTonKho.Location = new Point(140, 1);
            lblTonKho.BackColor = Color.FromArgb(232, 245, 233);
            lblTonKho.ForeColor = Color.FromArgb(46, 125, 50);
            lblTonKho.Font = new Font(
                "Segoe UI", 8F, FontStyle.Bold);
            lblTonKho.Text = "Tồn: 14";
            lblTonKho.TextAlign = ContentAlignment.MiddleCenter;

            pnlThongTin.Controls.Add(lblMaVaDanhMuc);
            pnlThongTin.Controls.Add(lblTonKho);

            // TÊN SẢN PHẨM
            lblTenSP.Dock = DockStyle.Fill;
            lblTenSP.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            lblTenSP.ForeColor = Color.FromArgb(35, 31, 30);
            lblTenSP.AutoEllipsis = true;
            lblTenSP.Text = "Bó Hoa Hồng Đỏ";
            lblTenSP.TextAlign = ContentAlignment.MiddleLeft;

            // GIÁ NHẬP
            lblGiaNhap.Dock = DockStyle.Fill;
            lblGiaNhap.Font = new Font("Segoe UI", 8.5F);
            lblGiaNhap.ForeColor = Color.FromArgb(110, 102, 95);
            lblGiaNhap.Text = "Nhập: 140.000 đ";
            lblGiaNhap.TextAlign = ContentAlignment.MiddleLeft;

            // GIÁ BÁN
            lblGiaBan.Dock = DockStyle.Fill;
            lblGiaBan.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
            lblGiaBan.ForeColor = Color.FromArgb(156, 115, 43);
            lblGiaBan.Text = "Bán: 250.000 đ";
            lblGiaBan.TextAlign = ContentAlignment.MiddleLeft;

            layoutThongTin.Controls.Add(pnlThongTin, 0, 0);
            layoutThongTin.Controls.Add(lblTenSP, 0, 1);
            layoutThongTin.Controls.Add(lblGiaNhap, 0, 2);
            layoutThongTin.Controls.Add(lblGiaBan, 0, 3);

            // KHU VỰC NÚT
            pnlNut.Dock = DockStyle.Fill;
            pnlNut.Margin = new Padding(0, 5, 0, 0);

            layoutNut.Dock = DockStyle.Fill;
            layoutNut.FlowDirection = FlowDirection.LeftToRight;
            layoutNut.WrapContents = false;
            layoutNut.Margin = new Padding(0);
            layoutNut.Padding = new Padding(0);

            btnSua.Text = "Sửa";
            btnSua.Height = 34;
            btnSua.Width = 95;
            btnSua.Margin = new Padding(0, 0, 8, 0);
            btnSua.BackColor = Color.White;
            btnSua.ForeColor = Color.FromArgb(35, 31, 30);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.FlatAppearance.BorderColor =
                Color.FromArgb(118, 158, 102);
            btnSua.FlatAppearance.BorderSize = 1;
            btnSua.Font = new Font(
                "Segoe UI", 8.5F, FontStyle.Bold);
            btnSua.Cursor = Cursors.Hand;
            btnSua.Name = "btnSua";

            btnXoa.Text = "Xóa";
            btnXoa.Height = 34;
            btnXoa.Width = 95;
            btnXoa.Margin = new Padding(0);
            btnXoa.BackColor = Color.FromArgb(228, 134, 128);
            btnXoa.ForeColor = Color.White;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.Font = new Font(
                "Segoe UI", 8.5F, FontStyle.Bold);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.Name = "btnXoa";

            layoutNut.Controls.Add(btnSua);
            layoutNut.Controls.Add(btnXoa);
            pnlNut.Controls.Add(layoutNut);

            // GHÉP CÁC VÙNG
            layoutCard.Controls.Add(picAnhHoa, 0, 0);
            layoutCard.Controls.Add(layoutThongTin, 0, 1);
            layoutCard.Controls.Add(pnlNut, 0, 2);

            Controls.Add(layoutCard);

            ((System.ComponentModel.ISupportInitialize)picAnhHoa).EndInit();
            ResumeLayout(false);
        }
    }
}
