
#nullable enable

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.KhachHang
{
    public partial class UcKhachHang : BasePage
    {
        // =========================================================
        // 1. BLL VÀ TRẠNG THÁI
        // =========================================================

        private readonly KhachHangBLL _bll = new();

        private string _loaiKhach = "Tất cả";
        private bool _dangCapNhatGiaoDien;

        // =========================================================
        // 2. KHỞI TẠO
        // =========================================================

        public UcKhachHang()
        {
            InitializeComponent();
            CapNhatDuLieu();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible &&
                IsHandleCreated &&
                !IsDisposed &&
                dgvKhachHang != null &&
                txtTimKhach != null)
            {
                CapNhatDuLieu();
            }
        }

        // =========================================================
        // 3. CẬP NHẬT DỮ LIỆU
        // =========================================================

        private void CapNhatDuLieu()
        {
            if (_dangCapNhatGiaoDien || IsDisposed)
                return;

            if (dgvKhachHang == null || txtTimKhach == null)
                return;

            try
            {
                _dangCapNhatGiaoDien = true;

                CapNhatThongKe();
                CapNhatNutHang();
                RenderDanhSachKhach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu khách hàng.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                _dangCapNhatGiaoDien = false;
            }
        }

        // =========================================================
        // 4. THỐNG KÊ KHÁCH HÀNG
        // =========================================================

        private void CapNhatThongKe()
        {
            var thongKe = _bll.LayThongKe();

            lblTongKhach.Text = thongKe.tongKhach.ToString("N0");
            lblKhachMoi.Text = thongKe.khachMoi.ToString("N0");
            lblKhachCu.Text = thongKe.khachCu.ToString("N0");
        }

        // =========================================================
        // 5. BỘ LỌC KHÁCH HÀNG
        // =========================================================

        private void BtnLocKhach_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn)
                return;

            _loaiKhach = btn.Text.Trim();

            CapNhatNutHang();
            RenderDanhSachKhach();
        }

        // =========================================================
        // 6. HIỂN THỊ DANH SÁCH
        // =========================================================

        private void RenderDanhSachKhach()
        {
            if (dgvKhachHang == null ||
                txtTimKhach == null ||
                dgvKhachHang.IsDisposed)
            {
                return;
            }

            dgvKhachHang.Rows.Clear();

            var danhSach = _bll.LocKhachHang(
                _loaiKhach,
                txtTimKhach.Text.Trim());

            foreach (var kh in danhSach)
            {
                string loaiKhach = kh.SoDon >= 2
     ? "Khách cũ"
     : "Khách mới";

                int rowIndex = dgvKhachHang.Rows.Add(
                    kh.MaKH,
                    kh.HoTen,
                    kh.SoDienThoai,
                    loaiKhach,
                    kh.SoDon,
                    FormatTien(kh.TongChiTieu),
                    string.IsNullOrWhiteSpace(kh.GhiChuDiaChi)
                        ? "Chưa có địa chỉ"
                        : kh.GhiChuDiaChi,
                    "");

                dgvKhachHang.Rows[rowIndex].Tag = kh;
            }

            if (lblSoLuong != null)
            {
                lblSoLuong.Text =
                    $"Hiển thị {dgvKhachHang.Rows.Count:N0} khách hàng";
            }
        }

        // =========================================================
        // 7. XỬ LÝ CLICK BẢNG
        // =========================================================

        private void DgvKhachHang_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.RowIndex >= dgvKhachHang.Rows.Count)
            {
                return;
            }

            if (dgvKhachHang.Columns[e.ColumnIndex].Name != "ThaoTac")
                return;

            var row = dgvKhachHang.Rows[e.RowIndex];

            if (row.Tag is not KhachHangItem kh)
                return;

            Rectangle cellRect =
                dgvKhachHang.GetCellDisplayRectangle(
                    e.ColumnIndex,
                    e.RowIndex,
                    false);

            Point clickPoint =
                dgvKhachHang.PointToClient(Cursor.Position);

            int relativeX = clickPoint.X - cellRect.X;
            int gap = 6;

            int historyWidth = Math.Max(
                68,
                (cellRect.Width - gap * 3) * 58 / 100);

            int splitX = gap + historyWidth + gap / 2;

            if (relativeX <= splitX)
            {
                using var popup =
                    new LichSuMuaPopupForm(kh, _bll);

                popup.ShowDialog(FindForm());

                CapNhatDuLieu();
            }
            else
            {
                SuaKhachHang(kh);
            }
        }

        // =========================================================
        // 8. THÊM KHÁCH HÀNG
        // =========================================================

        private void BtnThemKhach_Click(object? sender, EventArgs e)
        {
            using var form = new ThongTinKhachHangForm();

            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                var kh = _bll.TimHoacTaoKhachHang(
                    form.HoTen,
                    form.SoDienThoai,
                    form.DiaChi);

                kh.HoTen = form.HoTen;
                kh.SoDienThoai = form.SoDienThoai;
                kh.GhiChuDiaChi = form.DiaChi;

                _bll.CapNhatKhachHang(kh);

                CapNhatDuLieu();

                MessageBox.Show(
                    "Đã lưu thông tin khách hàng thành công.",
                    "Khách hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu khách hàng.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // =========================================================
        // 9. SỬA KHÁCH HÀNG
        // =========================================================

        private void SuaKhachHang(KhachHangItem kh)
        {
            using var form = new ThongTinKhachHangForm(kh);

            if (form.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            try
            {
                var khTrung = _bll.TimKhachHangTheoSDT(
                    form.SoDienThoai);

                if (khTrung != null &&
                    khTrung.MaKH != kh.MaKH)
                {
                    MessageBox.Show(
                        "Số điện thoại này đã được sử dụng bởi khách hàng khác.",
                        "Trùng số điện thoại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                kh.HoTen = form.HoTen;
                kh.SoDienThoai = form.SoDienThoai;
                kh.GhiChuDiaChi = form.DiaChi;

                _bll.CapNhatKhachHang(kh);

                CapNhatDuLieu();

                MessageBox.Show(
                    "Cập nhật thông tin khách hàng thành công.",
                    "Khách hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật khách hàng.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // =========================================================
        // 10. FORM THÊM / SỬA KHÁCH HÀNG
        // =========================================================

        private sealed class ThongTinKhachHangForm : Form
        {
            private readonly TextBox txtHoTen;
            private readonly TextBox txtSDT;
            private readonly TextBox txtDiaChi;

            public string HoTen => txtHoTen.Text.Trim();

            public string SoDienThoai =>
                new string(txtSDT.Text.Where(char.IsDigit).ToArray());

            public string DiaChi => txtDiaChi.Text.Trim();

            public ThongTinKhachHangForm(KhachHangItem? kh = null)
            {
                bool isEdit = kh != null;

                Text = isEdit
                    ? "Chỉnh sửa khách hàng"
                    : "Thêm khách hàng";

                Size = new Size(480, 390);
                MinimumSize = new Size(480, 390);
                MaximumSize = new Size(480, 390);

                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;

                MaximizeBox = false;
                MinimizeBox = false;

                // Đã sửa BgOuterCard: dùng màu nền trực tiếp.
                BackColor = Color.FromArgb(251, 249, 244);
                Font = new Font("Segoe UI", 9F);

                var lblTitle = new Label
                {
                    Text = isEdit
                        ? "Thông tin khách hàng"
                        : "Thêm khách hàng mới",
                    Location = new Point(22, 18),
                    Size = new Size(420, 30),
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 76, 59)
                };

                var lblHoTen = TaoLabel("Họ và tên", 24, 68);
                txtHoTen = TaoTextBox(24, 91, 414, 32);

                var lblSDT = TaoLabel("Số điện thoại", 24, 135);
                txtSDT = TaoTextBox(24, 158, 414, 32);

                var lblDiaChi = TaoLabel("Địa chỉ mặc định", 24, 202);

                txtDiaChi = new TextBox
                {
                    Location = new Point(24, 225),
                    Size = new Size(414, 55),
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(55, 55, 55),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                if (kh != null)
                {
                    txtHoTen.Text = kh.HoTen;
                    txtSDT.Text = kh.SoDienThoai;
                    txtDiaChi.Text = kh.GhiChuDiaChi;
                }

                var btnLuu = new Button
                {
                    Text = "Lưu thông tin",
                    Location = new Point(270, 305),
                    Size = new Size(168, 36),
                    BackColor = Color.FromArgb(83, 119, 83),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };

                btnLuu.FlatAppearance.BorderSize = 0;

                btnLuu.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(HoTen))
                    {
                        MessageBox.Show(
                            "Vui lòng nhập họ tên.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtHoTen.Focus();
                        return;
                    }

                    if (SoDienThoai.Length < 9 ||
                        SoDienThoai.Length > 11)
                    {
                        MessageBox.Show(
                            "Số điện thoại phải có từ 9 đến 11 chữ số.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtSDT.Focus();
                        return;
                    }

                    DialogResult = DialogResult.OK;
                    Close();
                };

                var btnHuy = new Button
                {
                    Text = "Hủy",
                    Location = new Point(170, 305),
                    Size = new Size(85, 36),
                    BackColor = Color.FromArgb(235, 232, 225),
                    ForeColor = Color.FromArgb(65, 76, 59),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };

                btnHuy.FlatAppearance.BorderSize = 0;

                btnHuy.Click += (s, e) =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                };

                Controls.AddRange(new Control[]
                {
                    lblTitle,
                    lblHoTen,
                    txtHoTen,
                    lblSDT,
                    txtSDT,
                    lblDiaChi,
                    txtDiaChi,
                    btnHuy,
                    btnLuu
                });

                AcceptButton = btnLuu;
                CancelButton = btnHuy;
            }

            private static Label TaoLabel(string text, int x, int y)
            {
                return new Label
                {
                    Text = text,
                    Location = new Point(x, y),
                    Size = new Size(250, 21),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(65, 76, 59)
                };
            }

            private static TextBox TaoTextBox(
                int x,
                int y,
                int w,
                int h)
            {
                return new TextBox
                {
                    Location = new Point(x, y),
                    Size = new Size(w, h),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(55, 55, 55),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };
            }
        }

        // =========================================================
        // 11. ĐỊNH DẠNG TIỀN
        // =========================================================

        private static string FormatTien(decimal soTien)
        {
            return string.Format(
                new System.Globalization.CultureInfo("vi-VN"),
                "{0:N0}đ",
                soTien);
        }
    }
}
