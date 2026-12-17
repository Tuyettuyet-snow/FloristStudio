using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.KhoHang
{
    public partial class KhoHangPage : BasePage
    {
        private readonly KhoHangBLL _bll = new();

        public KhoHangPage()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            if (cboLoaiPhieu.Items.Count > 0) cboLoaiPhieu.SelectedIndex = 0;
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;

            GanSuKien();
            TaiLaiToanBoDuLieu();
        }

        private void GanSuKien()
        {
            this.ParentChanged += (s, e) => { if (this.Parent != null) TaiLaiToanBoDuLieu(); };

            btnNhapKho.Click += (s, e) => MoFormLapPhieu("Nhập");
            btnXuatKho.Click += (s, e) => MoFormLapPhieu("Xuất");

            btnLocPhieu.Click += (s, e) => LoadDanhSachPhieuKho();
            btnLamMoiKho.Click += (s, e) =>
            {
                cboLoaiPhieu.SelectedIndex = 0;
                dtpTuNgay.Value = DateTime.Now.AddDays(-30);
                dtpDenNgay.Value = DateTime.Now;
                TaiLaiToanBoDuLieu();
            };

            // Click 1 phiếu bên trái -> nạp chi tiết bên phải
            dgvPhieuKho.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvPhieuKho.Rows[e.RowIndex].Cells["MaPhieuGoc"].Value is int maPhieu)
                {
                    LoadChiTietPhieu(maPhieu);
                }
            };

            // TV3.6: Tô đỏ cảnh báo hàng sắp hết / hết hàng
            dgvCanhBao.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var val = dgvCanhBao.Rows[e.RowIndex].Cells["SoLuongTon"].Value;
                if (val != null && int.TryParse(val.ToString(), out int ton))
                {
                    if (ton == 0)
                    {
                        e.CellStyle!.BackColor = Color.FromArgb(255, 205, 210);
                        e.CellStyle.ForeColor = Color.DarkRed;
                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle!.ForeColor = Color.Crimson;
                        e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                }
            };
        }

        private void MoFormLapPhieu(string loai)
        {
            using var f = new frmLapPhieuKho(loai);
            if (f.ShowDialog() == DialogResult.OK)
            {
                TaiLaiToanBoDuLieu();
            }
        }

        private void TaiLaiToanBoDuLieu()
        {
            LoadCanhBaoTonKho();
            LoadDanhSachPhieuKho();
        }

        private void LoadCanhBaoTonKho()
        {
            var dsCanhBao = _bll.LayDanhSachCanhBao();
            lblSoMatHangThieu.Text = $"{dsCanhBao.Count} mặt hàng cần nhập";

            dgvCanhBao.DataSource = null;
            dgvCanhBao.DataSource = dsCanhBao.Select(sp => new
            {
                MaSP = $"SP{sp.MaSP:D2}",
                sp.TenSP,
                sp.TenDM,
                sp.SoLuongTon,
                sp.TonToiThieu,
                TrangThai = sp.SoLuongTon == 0 ? "HẾT HÀNG" : "SẮP HẾT HÀNG"
            }).ToList();

            if (dgvCanhBao.Columns["MaSP"] != null) dgvCanhBao.Columns["MaSP"]!.HeaderText = "Mã SP";
            if (dgvCanhBao.Columns["TenSP"] != null) dgvCanhBao.Columns["TenSP"]!.HeaderText = "Tên hoa / sản phẩm";
            if (dgvCanhBao.Columns["TenDM"] != null) dgvCanhBao.Columns["TenDM"]!.HeaderText = "Danh mục";
            if (dgvCanhBao.Columns["SoLuongTon"] != null) dgvCanhBao.Columns["SoLuongTon"]!.HeaderText = "Tồn hiện tại";
            if (dgvCanhBao.Columns["TonToiThieu"] != null) dgvCanhBao.Columns["TonToiThieu"]!.HeaderText = "Tồn tối thiểu";
            if (dgvCanhBao.Columns["TrangThai"] != null) dgvCanhBao.Columns["TrangThai"]!.HeaderText = "Cảnh báo";
        }

        private void LoadDanhSachPhieuKho()
        {
            string loai = cboLoaiPhieu.SelectedItem?.ToString() ?? "Tất cả";
            var dsPhieu = _bll.LayDanhSachPhieuKho(loai, dtpTuNgay.Value, dtpDenNgay.Value);

            dgvPhieuKho.DataSource = null;
            dgvPhieuKho.DataSource = dsPhieu.Select(p => new
            {
                MaPhieuGoc = p.MaPhieu,
                MaPhieu = $"PK{p.MaPhieu:D2}",
                p.Loai,
                NgayLap = p.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                p.GhiChu
            }).ToList();

            if (dgvPhieuKho.Columns["MaPhieuGoc"] != null) dgvPhieuKho.Columns["MaPhieuGoc"]!.Visible = false;
            if (dgvPhieuKho.Columns["MaPhieu"] != null) dgvPhieuKho.Columns["MaPhieu"]!.HeaderText = "Mã phiếu";
            if (dgvPhieuKho.Columns["Loai"] != null) dgvPhieuKho.Columns["Loai"]!.HeaderText = "Loại";
            if (dgvPhieuKho.Columns["NgayLap"] != null) dgvPhieuKho.Columns["NgayLap"]!.HeaderText = "Ngày lập";
            if (dgvPhieuKho.Columns["GhiChu"] != null) dgvPhieuKho.Columns["GhiChu"]!.HeaderText = "Ghi chú";

            if (dsPhieu.Count > 0)
                LoadChiTietPhieu(dsPhieu[0].MaPhieu);
            else
            {
                dgvChiTietPhieuKho.DataSource = null;
                lblChiTietPhieuTitle.Text = "Chi tiết phiếu kho";
            }
        }

        private void LoadChiTietPhieu(int maPhieu)
        {
            lblChiTietPhieuTitle.Text = $"Chi tiết phiếu: PK{maPhieu:D2}";
            var dsCT = _bll.LayChiTietPhieu(maPhieu);

            dgvChiTietPhieuKho.DataSource = null;
            dgvChiTietPhieuKho.DataSource = dsCT.Select(ct => new
            {
                MaSP = $"SP{ct.MaSP:D2}",
                ct.TenSP,
                ct.SoLuong
            }).ToList();

            if (dgvChiTietPhieuKho.Columns["MaSP"] != null) dgvChiTietPhieuKho.Columns["MaSP"]!.HeaderText = "Mã SP";
            if (dgvChiTietPhieuKho.Columns["TenSP"] != null) dgvChiTietPhieuKho.Columns["TenSP"]!.HeaderText = "Tên hoa";
            if (dgvChiTietPhieuKho.Columns["SoLuong"] != null) dgvChiTietPhieuKho.Columns["SoLuong"]!.HeaderText = "Số lượng";
        }
    }
}