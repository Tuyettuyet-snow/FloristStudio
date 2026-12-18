using QuanLiCuaHangHoa.BLL;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.GUI.KhoHang
{
    public partial class frmLapPhieuKho : Form
    {
        private readonly string _loaiPhieu; // "Nhập" hoặc "Xuất"
        private readonly KhoHangBLL _khoBll = new();
        private readonly List<ChiTietPhieuKhoDTO> _dsTam = new();

        public frmLapPhieuKho(string loaiPhieu)
        {
            InitializeComponent();
            _loaiPhieu = loaiPhieu;

            lblTieuDePhieu.Text = _loaiPhieu == "Nhập" ? "LẬP PHIẾU NHẬP KHO" : "LẬP PHIẾU XUẤT KHO";
            lblTieuDePhieu.ForeColor = _loaiPhieu == "Nhập" ? Color.FromArgb(46, 125, 50) : Color.FromArgb(180, 83, 9);

            // Nạp danh sách hoa kèm số lượng tồn hiện tại để dễ theo dõi
            var dsSP = KhoDuLieuTam.SanPhams
                .Select(sp => new { sp.MaSP, HienThi = $"SP{sp.MaSP:D2} - {sp.TenSP} (Tồn: {sp.SoLuongTon})" })
                .ToList();
            cboSanPham.DataSource = dsSP;
            cboSanPham.DisplayMember = "HienThi";
            cboSanPham.ValueMember = "MaSP";

            btnThemDong.Click += (s, e) => ThemDongVaoPhieu();
            btnXoaDong.Click += (s, e) =>
            {
                if (dgvChiTietTam.CurrentRow != null)
                {
                    int idx = dgvChiTietTam.CurrentRow.Index;
                    if (idx >= 0 && idx < _dsTam.Count) { _dsTam.RemoveAt(idx); CapNhatLuoiTam(); }
                }
            };

            btnLuuPhieu.Click += (s, e) =>
            {
                string err = _khoBll.LapPhieuKho(_loaiPhieu, dtpNgayLap.Value, txtGhiChu.Text, _dsTam);
                if (!string.IsNullOrEmpty(err))
                {
                    MessageBox.Show(err, "Lỗi lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show($"Đã lưu phiếu {_loaiPhieu} kho và cập nhật tồn kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            };

            btnHuy.Click += (s, e) => Close();
        }

        private void ThemDongVaoPhieu()
        {
            if (cboSanPham.SelectedValue == null) return;
            int maSP = (int)cboSanPham.SelectedValue;
            int soLuong = (int)nudSoLuong.Value;

            var sp = KhoDuLieuTam.SanPhams.First(x => x.MaSP == maSP);
            var daCo = _dsTam.FirstOrDefault(x => x.MaSP == maSP);
            if (daCo != null)
                daCo.SoLuong += soLuong;
            else
                _dsTam.Add(new ChiTietPhieuKhoDTO { MaSP = maSP, TenSP = sp.TenSP, SoLuong = soLuong });

            CapNhatLuoiTam();
        }

        private void CapNhatLuoiTam()
        {
            dgvChiTietTam.DataSource = null;
            dgvChiTietTam.DataSource = _dsTam.Select(x => new
            {
                MaSP = $"SP{x.MaSP:D2}",
                TenSP = x.TenSP,
                SoLuong = x.SoLuong
            }).ToList();
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {

        }
    }
}