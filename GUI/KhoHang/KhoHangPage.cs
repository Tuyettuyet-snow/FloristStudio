
#nullable enable

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.KhoHang
{
    public partial class KhoHangPage : BasePage
    {
        private readonly KhoHangBLL _bll = new();

        private const int Le = 20;
        private const int KhoangCach = 14;
        private const int ChieuCaoCanhBao = 205;
        private const int ChieuCaoBang = 390;
        private const int NguongChiaCot = 1050;

        private bool _dangCanChinh;
        private bool _dangNapDuLieu;

        public KhoHangPage()
        {
            InitializeComponent();

            DoubleBuffered = true;

            if (cboLoaiPhieu.Items.Count > 0)
                cboLoaiPhieu.SelectedIndex = 0;

            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;

            GanSuKien();
            CanChinhHeader();
            CanChinhBoCuc();

            TaiLaiToanBoDuLieu();
        }

        // =====================================================
        // SỰ KIỆN
        // =====================================================

        private void GanSuKien()
        {
            Resize += (s, e) =>
            {
                CanChinhHeader();
                CanChinhBoCuc();
            };

            pnlHeader.Resize += (s, e) => CanChinhHeader();
            pnlContent.Resize += (s, e) => CanChinhBoCuc();

            ParentChanged += (s, e) =>
            {
                if (Parent != null)
                    TaiLaiToanBoDuLieu();
            };

            btnNhapKho.Click += (s, e) => MoFormLapPhieu("Nhập");
            btnXuatKho.Click += (s, e) => MoFormLapPhieu("Xuất");

            btnLocPhieu.Click += (s, e) =>
            {
                if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
                {
                    MessageBox.Show(
                        "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                LoadDanhSachPhieuKho();
            };

            btnLamMoiKho.Click += (s, e) =>
            {
                cboLoaiPhieu.SelectedIndex = 0;
                dtpTuNgay.Value = DateTime.Now.AddDays(-30);
                dtpDenNgay.Value = DateTime.Now;

                TaiLaiToanBoDuLieu();
            };

            dgvPhieuKho.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0)
                    return;

                object? value = dgvPhieuKho.Rows[e.RowIndex]
                    .Cells["MaPhieuGoc"].Value;

                if (value != null && int.TryParse(value.ToString(), out int maPhieu))
                    LoadChiTietPhieu(maPhieu);
            };

            dgvCanhBao.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 ||
                    !dgvCanhBao.Columns.Contains("SoLuongTon"))
                    return;

                object? value = dgvCanhBao.Rows[e.RowIndex]
                    .Cells["SoLuongTon"].Value;

                if (value == null ||
                    !int.TryParse(value.ToString(), out int ton))
                    return;

                if (ton == 0)
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 220, 220);
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.Font = new Font(
                        "Segoe UI", 9F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Crimson;
                    e.CellStyle.Font = new Font(
                        "Segoe UI", 9F, FontStyle.Bold);
                }
            };
        }

        // =====================================================
        // CĂN CHỈNH HEADER
        // =====================================================

        private void CanChinhHeader()
        {
            if (pnlHeader == null || lblTitle == null)
                return;

            int width = pnlHeader.ClientSize.Width;

            lblTitle.Location = new Point(Le, 14);

            if (width >= 800)
            {
                pnlHeader.Height = 66;

                btnNhapKho.Size = new Size(185, 38);
                btnXuatKho.Size = new Size(180, 38);

                btnNhapKho.Location = new Point(
                    width - Le - btnNhapKho.Width, 13);

                btnXuatKho.Location = new Point(
                    btnNhapKho.Left - 10 - btnXuatKho.Width, 13);
            }
            else
            {
                pnlHeader.Height = 105;

                int buttonWidth = Math.Max(125, (width - Le * 2 - 10) / 2);

                btnXuatKho.Size = new Size(buttonWidth, 36);
                btnNhapKho.Size = new Size(buttonWidth, 36);

                btnXuatKho.Location = new Point(Le, 57);
                btnNhapKho.Location = new Point(
                    btnXuatKho.Right + 10, 57);
            }
        }

        // =====================================================
        // CĂN CHỈNH BỐ CỤC CHÍNH
        // =====================================================

        private void CanChinhBoCuc()
        {
            if (_dangCanChinh || pnlContent == null)
                return;

            _dangCanChinh = true;

            try
            {
                int width = Math.Max(
                    300,
                    pnlContent.ClientSize.Width - 2 * Le);

                int y = Le;

                // 1. CẢNH BÁO TỒN KHO
                pnlCanhBao.SetBounds(
                    Le, y, width, ChieuCaoCanhBao);

                CanChinhPanelCanhBao(width);
                y += ChieuCaoCanhBao + KhoangCach;

                // 2. BỘ LỌC
                int filterHeight = CanChinhBoLoc(width, y);
                y += filterHeight + KhoangCach;

                // 3. DANH SÁCH VÀ CHI TIẾT PHIẾU
                if (width >= NguongChiaCot)
                {
                    int leftWidth = (width - KhoangCach) * 57 / 100;
                    int rightWidth = width - leftWidth - KhoangCach;

                    pnlPhieuKho.SetBounds(
                        Le, y, leftWidth, ChieuCaoBang);

                    pnlChiTietPhieu.SetBounds(
                        Le + leftWidth + KhoangCach,
                        y,
                        rightWidth,
                        ChieuCaoBang);

                    CanChinhBangTrongPanel(
                        pnlPhieuKho,
                        lblPhieuKhoTitle,
                        dgvPhieuKho);

                    CanChinhBangTrongPanel(
                        pnlChiTietPhieu,
                        lblChiTietPhieuTitle,
                        dgvChiTietPhieuKho);

                    y += ChieuCaoBang;
                }
                else
                {
                    int height = Math.Max(300, ChieuCaoBang - 30);

                    pnlPhieuKho.SetBounds(
                        Le, y, width, height);

                    CanChinhBangTrongPanel(
                        pnlPhieuKho,
                        lblPhieuKhoTitle,
                        dgvPhieuKho);

                    y += height + KhoangCach;

                    pnlChiTietPhieu.SetBounds(
                        Le, y, width, height);

                    CanChinhBangTrongPanel(
                        pnlChiTietPhieu,
                        lblChiTietPhieuTitle,
                        dgvChiTietPhieuKho);

                    y += height;
                }

                pnlContent.AutoScrollMinSize = new Size(
                    0, y + Le);
            }
            finally
            {
                _dangCanChinh = false;
            }
        }

        // =====================================================
        // CĂN CHỈNH PANEL CẢNH BÁO
        // =====================================================

        private void CanChinhPanelCanhBao(int width)
        {
            lblCanhBaoTitle.Location = new Point(12, 9);

            lblSoMatHangThieu.Location = new Point(
                Math.Max(12, width - lblSoMatHangThieu.Width - 28),
                9);

            dgvCanhBao.SetBounds(
                12,
                36,
                Math.Max(100, width - 26),
                ChieuCaoCanhBao - 48);
        }

        // =====================================================
        // CĂN CHỈNH BỘ LỌC
        // =====================================================

        private int CanChinhBoLoc(int width, int top)
        {
            pnlFilterKho.Location = new Point(Le, top);
            pnlFilterKho.Width = width;

            int y = 0;

            if (width >= 950)
            {
                pnlFilterKho.Height = 48;

                lblLoaiPhieu.Location = new Point(0, 13);
                cboLoaiPhieu.SetBounds(88, 7, 120, 32);

                lblTuNgay.Location = new Point(220, 13);
                dtpTuNgay.SetBounds(292, 7, 125, 32);

                lblDenNgay.Location = new Point(430, 13);
                dtpDenNgay.SetBounds(510, 7, 125, 32);

                btnLocPhieu.SetBounds(650, 7, 100, 32);
                btnLamMoiKho.SetBounds(762, 7, 95, 32);
            }
            else if (width >= 650)
            {
                pnlFilterKho.Height = 88;

                lblLoaiPhieu.Location = new Point(0, 10);
                cboLoaiPhieu.SetBounds(88, 5, 120, 32);

                lblTuNgay.Location = new Point(225, 10);
                dtpTuNgay.SetBounds(300, 5, 125, 32);

                lblDenNgay.Location = new Point(0, 53);
                dtpDenNgay.SetBounds(88, 48, 125, 32);

                btnLocPhieu.SetBounds(235, 48, 100, 32);
                btnLamMoiKho.SetBounds(347, 48, 95, 32);
            }
            else
            {
                pnlFilterKho.Height = 155;

                lblLoaiPhieu.Location = new Point(0, 9);
                cboLoaiPhieu.SetBounds(95, 4, 150, 32);

                lblTuNgay.Location = new Point(0, 48);
                dtpTuNgay.SetBounds(95, 43, 150, 32);

                lblDenNgay.Location = new Point(0, 87);
                dtpDenNgay.SetBounds(95, 82, 150, 32);

                btnLocPhieu.SetBounds(0, 120, 110, 32);
                btnLamMoiKho.SetBounds(120, 120, 105, 32);
            }

            return pnlFilterKho.Height;
        }

        // =====================================================
        // CĂN CHỈNH BẢNG
        // =====================================================

        private void CanChinhBangTrongPanel(
            Panel panel,
            Label title,
            DataGridView grid)
        {
            int width = panel.ClientSize.Width;
            int height = panel.ClientSize.Height;

            title.Location = new Point(12, 10);

            grid.SetBounds(
                12,
                40,
                Math.Max(80, width - 26),
                Math.Max(100, height - 52));
        }

        // =====================================================
        // NHẬP / XUẤT KHO
        // =====================================================

        private void MoFormLapPhieu(string loai)
        {
            using var f = new frmLapPhieuKho(loai);

            Form? owner = FindForm();

            DialogResult result = owner != null
                ? f.ShowDialog(owner)
                : f.ShowDialog();

            if (result == DialogResult.OK)
                TaiLaiToanBoDuLieu();
        }

        // =====================================================
        // TẢI DỮ LIỆU
        // =====================================================

        private void TaiLaiToanBoDuLieu()
        {
            if (_dangNapDuLieu || IsDisposed)
                return;

            _dangNapDuLieu = true;

            try
            {
                LoadCanhBaoTonKho();
                LoadDanhSachPhieuKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu kho hàng.\n\n" + ex.Message,
                    "Lỗi dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _dangNapDuLieu = false;
            }
        }

        private void LoadCanhBaoTonKho()
        {
            var dsCanhBao = _bll.LayDanhSachCanhBao();

            lblSoMatHangThieu.Text =
                $"{dsCanhBao.Count} mặt hàng cần nhập";

            dgvCanhBao.DataSource = null;

            dgvCanhBao.DataSource = dsCanhBao.Select(sp => new
            {
                MaSP = $"SP{sp.MaSP:D2}",
                sp.TenSP,
                sp.TenDM,
                sp.SoLuongTon,
                sp.TonToiThieu,
                TrangThai = sp.SoLuongTon == 0
                    ? "HẾT HÀNG"
                    : "SẮP HẾT HÀNG"
            }).ToList();

            DatTieuDeCot(dgvCanhBao, "MaSP", "Mã SP");
            DatTieuDeCot(dgvCanhBao, "TenSP", "Tên hoa / sản phẩm");
            DatTieuDeCot(dgvCanhBao, "TenDM", "Danh mục");
            DatTieuDeCot(dgvCanhBao, "SoLuongTon", "Tồn hiện tại");
            DatTieuDeCot(dgvCanhBao, "TonToiThieu", "Tồn tối thiểu");
            DatTieuDeCot(dgvCanhBao, "TrangThai", "Cảnh báo");
        }

        private void LoadDanhSachPhieuKho()
        {
            string loai =
                cboLoaiPhieu.SelectedItem?.ToString() ?? "Tất cả";

            var dsPhieu = _bll.LayDanhSachPhieuKho(
                loai,
                dtpTuNgay.Value,
                dtpDenNgay.Value);

            dgvPhieuKho.DataSource = null;

            dgvPhieuKho.DataSource = dsPhieu.Select(p => new
            {
                MaPhieuGoc = p.MaPhieu,
                MaPhieu = $"PK{p.MaPhieu:D2}",
                p.Loai,
                NgayLap = p.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                p.GhiChu
            }).ToList();

            if (dgvPhieuKho.Columns["MaPhieuGoc"] != null)
                dgvPhieuKho.Columns["MaPhieuGoc"]!.Visible = false;

            DatTieuDeCot(dgvPhieuKho, "MaPhieu", "Mã phiếu");
            DatTieuDeCot(dgvPhieuKho, "Loai", "Loại");
            DatTieuDeCot(dgvPhieuKho, "NgayLap", "Ngày lập");
            DatTieuDeCot(dgvPhieuKho, "GhiChu", "Ghi chú");

            if (dsPhieu.Count > 0)
            {
                LoadChiTietPhieu(dsPhieu[0].MaPhieu);
            }
            else
            {
                dgvChiTietPhieuKho.DataSource = null;
                lblChiTietPhieuTitle.Text = "Chi tiết phiếu kho";
            }
        }

        private void LoadChiTietPhieu(int maPhieu)
        {
            lblChiTietPhieuTitle.Text =
                $"Chi tiết phiếu: PK{maPhieu:D2}";

            var dsCT = _bll.LayChiTietPhieu(maPhieu);

            dgvChiTietPhieuKho.DataSource = null;

            dgvChiTietPhieuKho.DataSource = dsCT.Select(ct => new
            {
                MaSP = $"SP{ct.MaSP:D2}",
                ct.TenSP,
                ct.SoLuong
            }).ToList();

            DatTieuDeCot(dgvChiTietPhieuKho, "MaSP", "Mã SP");
            DatTieuDeCot(dgvChiTietPhieuKho, "TenSP", "Tên hoa");
            DatTieuDeCot(dgvChiTietPhieuKho, "SoLuong", "Số lượng");
        }

        private static void DatTieuDeCot(
            DataGridView grid,
            string tenCot,
            string tieuDe)
        {
            if (grid.Columns.Contains(tenCot))
                grid.Columns[tenCot]!.HeaderText = tieuDe;
        }
    }
}
