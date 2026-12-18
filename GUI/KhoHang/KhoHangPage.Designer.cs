
#nullable enable

namespace QuanLiCuaHangHoa.GUI.KhoHang
{
    partial class KhoHangPage
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlHeader;
        private Panel pnlContent;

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
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            pnlContent = new Panel();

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
            pnlContent.SuspendLayout();

            pnlCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBao).BeginInit();

            pnlFilterKho.SuspendLayout();

            pnlPhieuKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuKho).BeginInit();

            pnlChiTietPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuKho).BeginInit();

            SuspendLayout();

            // =================================================
            // HEADER
            // =================================================

            pnlHeader.BackColor = Color.White;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 66;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font(
                "Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(45, 48, 40);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Quản lý Kho hàng";

            btnXuatKho.BackColor = Color.White;
            btnXuatKho.FlatStyle = FlatStyle.Flat;
            btnXuatKho.FlatAppearance.BorderColor =
                Color.FromArgb(108, 158, 102);
            btnXuatKho.FlatAppearance.BorderSize = 1;
            btnXuatKho.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            btnXuatKho.ForeColor = Color.FromArgb(65, 100, 60);
            btnXuatKho.Size = new Size(180, 38);
            btnXuatKho.Text = "+ Lập phiếu xuất kho";
            btnXuatKho.Cursor = Cursors.Hand;
            btnXuatKho.UseVisualStyleBackColor = false;
            btnXuatKho.Name = "btnXuatKho";

            btnNhapKho.BackColor = Color.FromArgb(108, 158, 102);
            btnNhapKho.FlatStyle = FlatStyle.Flat;
            btnNhapKho.FlatAppearance.BorderSize = 0;
            btnNhapKho.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            btnNhapKho.ForeColor = Color.White;
            btnNhapKho.Size = new Size(185, 38);
            btnNhapKho.Text = "+ Lập phiếu nhập kho";
            btnNhapKho.Cursor = Cursors.Hand;
            btnNhapKho.UseVisualStyleBackColor = false;
            btnNhapKho.Name = "btnNhapKho";

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnXuatKho);
            pnlHeader.Controls.Add(btnNhapKho);

            // =================================================
            // CONTENT
            // =================================================

            pnlContent.Dock = DockStyle.Fill;
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = Color.FromArgb(250, 247, 242);
            pnlContent.Name = "pnlContent";
            pnlContent.TabIndex = 1;

            // =================================================
            // PANEL CẢNH BÁO
            // =================================================

            pnlCanhBao.BackColor = Color.FromArgb(230, 238, 227);
            pnlCanhBao.BorderStyle = BorderStyle.FixedSingle;
            pnlCanhBao.Name = "pnlCanhBao";
            pnlCanhBao.TabIndex = 0;

            lblCanhBaoTitle.AutoSize = true;
            lblCanhBaoTitle.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
            lblCanhBaoTitle.ForeColor = Color.FromArgb(180, 55, 45);
            lblCanhBaoTitle.Location = new Point(12, 9);
            lblCanhBaoTitle.Text =
                "MẶT HÀNG SẮP HẾT / HẾT HÀNG";
            lblCanhBaoTitle.Name = "lblCanhBaoTitle";

            lblSoMatHangThieu.AutoSize = true;
            lblSoMatHangThieu.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            lblSoMatHangThieu.ForeColor =
                Color.FromArgb(180, 55, 45);
            lblSoMatHangThieu.Text = "0 mặt hàng cần nhập";
            lblSoMatHangThieu.Name = "lblSoMatHangThieu";

            ConfigureGrid(dgvCanhBao);
            dgvCanhBao.Name = "dgvCanhBao";

            pnlCanhBao.Controls.Add(lblCanhBaoTitle);
            pnlCanhBao.Controls.Add(lblSoMatHangThieu);
            pnlCanhBao.Controls.Add(dgvCanhBao);

            // =================================================
            // PANEL BỘ LỌC
            // =================================================

            pnlFilterKho.BackColor = Color.Transparent;
            pnlFilterKho.Name = "pnlFilterKho";
            pnlFilterKho.TabIndex = 1;

            lblLoaiPhieu.AutoSize = true;
            lblLoaiPhieu.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            lblLoaiPhieu.Text = "Loại phiếu:";
            lblLoaiPhieu.Name = "lblLoaiPhieu";

            cboLoaiPhieu.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cboLoaiPhieu.Font = new Font(
                "Segoe UI", 9F);
            cboLoaiPhieu.Items.AddRange(
                new object[] { "Tất cả", "Nhập", "Xuất" });
            cboLoaiPhieu.Name = "cboLoaiPhieu";

            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            lblTuNgay.Text = "Từ ngày:";
            lblTuNgay.Name = "lblTuNgay";

            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Font = new Font("Segoe UI", 9F);
            dtpTuNgay.Name = "dtpTuNgay";

            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            lblDenNgay.Text = "Đến ngày:";
            lblDenNgay.Name = "lblDenNgay";

            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Font = new Font("Segoe UI", 9F);
            dtpDenNgay.Name = "dtpDenNgay";

            btnLocPhieu.BackColor = Color.FromArgb(239, 226, 200);
            btnLocPhieu.FlatStyle = FlatStyle.Flat;
            btnLocPhieu.FlatAppearance.BorderSize = 0;
            btnLocPhieu.Font = new Font(
                "Segoe UI", 9F, FontStyle.Bold);
            btnLocPhieu.Text = "Lọc phiếu";
            btnLocPhieu.Cursor = Cursors.Hand;
            btnLocPhieu.UseVisualStyleBackColor = false;
            btnLocPhieu.Name = "btnLocPhieu";

            btnLamMoiKho.BackColor = Color.White;
            btnLamMoiKho.FlatStyle = FlatStyle.Flat;
            btnLamMoiKho.FlatAppearance.BorderColor =
                Color.FromArgb(200, 195, 185);
            btnLamMoiKho.Font = new Font("Segoe UI", 9F);
            btnLamMoiKho.Text = "Làm mới";
            btnLamMoiKho.Cursor = Cursors.Hand;
            btnLamMoiKho.UseVisualStyleBackColor = false;
            btnLamMoiKho.Name = "btnLamMoiKho";

            pnlFilterKho.Controls.Add(lblLoaiPhieu);
            pnlFilterKho.Controls.Add(cboLoaiPhieu);
            pnlFilterKho.Controls.Add(lblTuNgay);
            pnlFilterKho.Controls.Add(dtpTuNgay);
            pnlFilterKho.Controls.Add(lblDenNgay);
            pnlFilterKho.Controls.Add(dtpDenNgay);
            pnlFilterKho.Controls.Add(btnLocPhieu);
            pnlFilterKho.Controls.Add(btnLamMoiKho);

            // =================================================
            // PANEL DANH SÁCH PHIẾU
            // =================================================

            pnlPhieuKho.BackColor = Color.White;
            pnlPhieuKho.BorderStyle = BorderStyle.FixedSingle;
            pnlPhieuKho.Name = "pnlPhieuKho";
            pnlPhieuKho.TabIndex = 2;

            lblPhieuKhoTitle.AutoSize = true;
            lblPhieuKhoTitle.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            lblPhieuKhoTitle.ForeColor =
                Color.FromArgb(55, 55, 50);
            lblPhieuKhoTitle.Text =
                "Danh sách phiếu nhập / xuất kho";
            lblPhieuKhoTitle.Name = "lblPhieuKhoTitle";

            ConfigureGrid(dgvPhieuKho);
            dgvPhieuKho.Name = "dgvPhieuKho";

            pnlPhieuKho.Controls.Add(lblPhieuKhoTitle);
            pnlPhieuKho.Controls.Add(dgvPhieuKho);

            // =================================================
            // PANEL CHI TIẾT PHIẾU
            // =================================================

            pnlChiTietPhieu.BackColor = Color.White;
            pnlChiTietPhieu.BorderStyle = BorderStyle.FixedSingle;
            pnlChiTietPhieu.Name = "pnlChiTietPhieu";
            pnlChiTietPhieu.TabIndex = 3;

            lblChiTietPhieuTitle.AutoSize = true;
            lblChiTietPhieuTitle.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);
            lblChiTietPhieuTitle.ForeColor =
                Color.FromArgb(140, 100, 30);
            lblChiTietPhieuTitle.Text = "Chi tiết phiếu kho";
            lblChiTietPhieuTitle.Name = "lblChiTietPhieuTitle";

            ConfigureGrid(dgvChiTietPhieuKho);
            dgvChiTietPhieuKho.Name = "dgvChiTietPhieuKho";

            pnlChiTietPhieu.Controls.Add(lblChiTietPhieuTitle);
            pnlChiTietPhieu.Controls.Add(dgvChiTietPhieuKho);

            // =================================================
            // ĐƯA CÁC PANEL VÀO CONTENT
            // =================================================

            pnlContent.Controls.Add(pnlCanhBao);
            pnlContent.Controls.Add(pnlFilterKho);
            pnlContent.Controls.Add(pnlPhieuKho);
            pnlContent.Controls.Add(pnlChiTietPhieu);

            // =================================================
            // FORM
            // =================================================

            BackColor = Color.FromArgb(250, 247, 242);
            MinimumSize = new Size(500, 450);
            Name = "KhoHangPage";
            Size = new Size(1200, 750);

            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();

            pnlContent.ResumeLayout(false);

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

        // =====================================================
        // CẤU HÌNH CHUNG CHO DATAGRIDVIEW
        // =====================================================

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 241, 232);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(65, 65, 55);

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F);

            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(55, 55, 55);

            grid.DefaultCellStyle.BackColor = Color.White;

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(232, 240, 225);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(45, 65, 40);

            grid.RowTemplate.Height = 34;

            grid.GridColor = Color.FromArgb(235, 232, 225);
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;

            grid.Dock = DockStyle.None;
            grid.TabStop = true;
        }
    }
}
