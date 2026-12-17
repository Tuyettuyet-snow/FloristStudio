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

            lblTieuDePhieu.AutoSize = true;
            lblTieuDePhieu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDePhieu.Location = new Point(20, 15);
            lblTieuDePhieu.Text = "LẬP PHIẾU NHẬP KHO";

            lblNgayLap.AutoSize = true;
            lblNgayLap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayLap.Location = new Point(20, 56);
            lblNgayLap.Text = "Ngày lập:";

            dtpNgayLap.Format = DateTimePickerFormat.Short;
            dtpNgayLap.Location = new Point(20, 78);
            dtpNgayLap.Size = new Size(150, 27);

            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGhiChu.Location = new Point(190, 56);
            lblGhiChu.Text = "Ghi chú phiếu:";

            txtGhiChu.Location = new Point(190, 78);
            txtGhiChu.PlaceholderText = "Ví dụ: Nhập hoa Đà Lạt / Xuất cắm sự kiện...";
            txtGhiChu.Size = new Size(430, 27);

            lblChonHoa.AutoSize = true;
            lblChonHoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChonHoa.Location = new Point(20, 118);
            lblChonHoa.Text = "Chọn hoa / sản phẩm:";

            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(20, 140);
            cboSanPham.Size = new Size(290, 28);

            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoLuong.Location = new Point(325, 118);
            lblSoLuong.Text = "Số lượng:";

            nudSoLuong.Location = new Point(325, 140);
            nudSoLuong.Maximum = 10000;
            nudSoLuong.Minimum = 1;
            nudSoLuong.Size = new Size(90, 27);
            nudSoLuong.Value = 1;

            btnThemDong.BackColor = Color.FromArgb(239, 226, 200);
            btnThemDong.FlatAppearance.BorderSize = 0;
            btnThemDong.FlatStyle = FlatStyle.Flat;
            btnThemDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemDong.Location = new Point(430, 138);
            btnThemDong.Size = new Size(100, 30);
            btnThemDong.Text = "+ Thêm dòng";
            btnThemDong.UseVisualStyleBackColor = false;

            btnXoaDong.BackColor = Color.White;
            btnXoaDong.FlatAppearance.BorderColor = Color.IndianRed;
            btnXoaDong.FlatStyle = FlatStyle.Flat;
            btnXoaDong.ForeColor = Color.Firebrick;
            btnXoaDong.Location = new Point(538, 138);
            btnXoaDong.Size = new Size(82, 30);
            btnXoaDong.Text = "Xóa dòng";
            btnXoaDong.UseVisualStyleBackColor = false;

            dgvChiTietTam.AllowUserToAddRows = false;
            dgvChiTietTam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietTam.BackgroundColor = Color.White;
            dgvChiTietTam.ColumnHeadersHeight = 30;
            dgvChiTietTam.Location = new Point(20, 182);
            dgvChiTietTam.ReadOnly = true;
            dgvChiTietTam.RowHeadersVisible = false;
            dgvChiTietTam.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietTam.Size = new Size(600, 210);

            btnLuuPhieu.BackColor = Color.FromArgb(200, 155, 66);
            btnLuuPhieu.FlatAppearance.BorderSize = 0;
            btnLuuPhieu.FlatStyle = FlatStyle.Flat;
            btnLuuPhieu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuuPhieu.ForeColor = Color.White;
            btnLuuPhieu.Location = new Point(360, 408);
            btnLuuPhieu.Size = new Size(140, 36);
            btnLuuPhieu.Text = "Lưu phiếu kho";
            btnLuuPhieu.UseVisualStyleBackColor = false;

            btnHuy.BackColor = Color.White;
            btnHuy.FlatAppearance.BorderColor = Color.Silver;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Location = new Point(510, 408);
            btnHuy.Size = new Size(110, 36);
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;

            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(640, 460);
            Controls.AddRange(new Control[] {
                lblTieuDePhieu, lblNgayLap, dtpNgayLap, lblGhiChu, txtGhiChu,
                lblChonHoa, cboSanPham, lblSoLuong, nudSoLuong, btnThemDong, btnXoaDong,
                dgvChiTietTam, btnLuuPhieu, btnHuy
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lập phiếu kho";
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietTam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}