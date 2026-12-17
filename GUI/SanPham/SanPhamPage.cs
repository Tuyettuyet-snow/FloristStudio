using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.BLL;
using QuanLiCuaHangHoa.DAL;

namespace QuanLiCuaHangHoa.GUI.SanPham
{
    public partial class SanPhamPage : BasePage
    {
        private readonly SanPhamBLL _bll = new();
        private bool _laThemMoi = true;
        private string _tenFileAnhHienTai = string.Empty;

        public SanPhamPage()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            if (cboTrangThaiTon.Items.Count > 0) cboTrangThaiTon.SelectedIndex = 0;

            NapDanhMucComboBox();
            DatTrangThaiThemMoi();
            LoadDanhSachSanPham();
            GanSuKien();
        }

        private void GanSuKien()
        {
            // Tự reload khi chuyển từ tab Kho hàng về để cập nhật SoLuongTon mới nhất
            this.ParentChanged += (s, e) => { if (this.Parent != null) LoadDanhSachSanPham(); };

            // TV3.2: Tìm kiếm và lọc tự động
            txtTimKiem.TextChanged += (s, e) => LoadDanhSachSanPham();
            cboDanhMuc.SelectedIndexChanged += (s, e) => LoadDanhSachSanPham();
            cboTrangThaiTon.SelectedIndexChanged += (s, e) => LoadDanhSachSanPham();
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                if (cboDanhMuc.Items.Count > 0) cboDanhMuc.SelectedIndex = 0;
                if (cboTrangThaiTon.Items.Count > 0) cboTrangThaiTon.SelectedIndex = 0;
                LoadDanhSachSanPham();
            };

            // TV3.3: Quản lý danh mục và  Thêm / Lưu / Chọn ảnh
            btnQuanLyDanhMuc.Click += (s, e) =>
            {
                using var f = new frmDanhMuc();
                f.ShowDialog();
                NapDanhMucComboBox();
                LoadDanhSachSanPham();
            };

            btnThemMoi.Click += (s, e) => DatTrangThaiThemMoi();
            btnHuy.Click += (s, e) => DatTrangThaiThemMoi();

            btnChonAnh.Click += (s, e) => ChonVaCopyAnh();
            btnXoaAnh.Click += (s, e) =>
            {
                _tenFileAnhHienTai = string.Empty;
                picPreview.Image?.Dispose();
                picPreview.Image = null;
            };

            btnLuu.Click += (s, e) => LuuThongTinSanPham();
        }

        private void NapDanhMucComboBox()
        {
            var dsDM = _bll.LayTatCaDanhMuc();

            // ComboBox lọc (thêm mục Tất cả ở đầu)
            var dsLoc = new List<DanhMucDTO> { new DanhMucDTO { MaDM = 0, TenDM = "Danh mục: Tất cả" } };
            dsLoc.AddRange(dsDM);
            cboDanhMuc.DataSource = dsLoc;
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";

            // ComboBox nhập liệu bên phải
            cboDanhMucChiTiet.DataSource = dsDM.ToList();
            cboDanhMucChiTiet.DisplayMember = "TenDM";
            cboDanhMucChiTiet.ValueMember = "MaDM";
        }

        private void LoadDanhSachSanPham()
        {
            int maDM = cboDanhMuc.SelectedValue is int id ? id : 0;
            string trangThai = cboTrangThaiTon.SelectedItem?.ToString() ?? "Tồn kho: Tất cả";

            var ds = _bll.TimKiemVaLoc(txtTimKiem.Text, maDM, trangThai);
            flpSanPham.Controls.Clear();

            foreach (var sp in ds)
            {
                var card = new ucSanPhamCard();
                card.lblMaVaDanhMuc.Text = $"SP{sp.MaSP:D2} - {sp.TenDM}";
                card.lblTenSP.Text = sp.TenSP;
                card.lblGiaNhap.Text = $"Nhập: {sp.GiaNhap:N0} đ";
                card.lblGiaBan.Text = $"Bán: {sp.GiaBan:N0} đ";

                // Hiển thị ảnh nếu có
                HienThiAnhLenPictureBox(card.picAnhHoa, sp.HinhAnh);

                // Tô màu nhãn tồn kho (Xanh / Vàng cam / Đỏ)
                if (sp.SoLuongTon == 0)
                {
                    card.lblTonKho.Text = "Hết: 0";
                    card.lblTonKho.BackColor = Color.FromArgb(255, 235, 238);
                    card.lblTonKho.ForeColor = Color.FromArgb(198, 40, 40);
                }
                else if (sp.SoLuongTon <= sp.TonToiThieu)
                {
                    card.lblTonKho.Text = $"Tồn: {sp.SoLuongTon}";
                    card.lblTonKho.BackColor = Color.FromArgb(254, 243, 199);
                    card.lblTonKho.ForeColor = Color.FromArgb(217, 119, 6);
                }
                else
                {
                    card.lblTonKho.Text = $"Tồn: {sp.SoLuongTon}";
                    card.lblTonKho.BackColor = Color.FromArgb(232, 245, 233);
                    card.lblTonKho.ForeColor = Color.FromArgb(46, 125, 50);
                }

                // Sự kiện Sửa & Xóa trên từng thẻ
                card.btnSua.Click += (s, e) => NapSanPhamLenFormChiTiet(sp);
                card.btnXoa.Click += (s, e) =>
                {
                    if (MessageBox.Show($"Bạn có chắc muốn xóa '{sp.TenSP}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string err = _bll.XoaSanPham(sp.MaSP);
                        if (!string.IsNullOrEmpty(err))
                        {
                            MessageBox.Show(err, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        DatTrangThaiThemMoi();
                        LoadDanhSachSanPham();
                    }
                };

                flpSanPham.Controls.Add(card);
            }
        }

        private void DatTrangThaiThemMoi()
        {
            _laThemMoi = true;
            _tenFileAnhHienTai = string.Empty;
            lblChiTietTitle.Text = "Thêm sản phẩm mới";
            txtMaSP.Text = "(Tự động tạo)";
            txtTenSP.Clear();
            if (cboDanhMucChiTiet.Items.Count > 0) cboDanhMucChiTiet.SelectedIndex = 0;
            txtGiaNhap.Text = "0";
            txtGiaBan.Clear();
            txtSoLuongTon.Text = "0";
            nudTonToiThieu.Value = 5;
            picPreview.Image?.Dispose();
            picPreview.Image = null;
        }

        private void NapSanPhamLenFormChiTiet(SanPhamDTO sp)
        {
            _laThemMoi = false;
            _tenFileAnhHienTai = sp.HinhAnh;
            lblChiTietTitle.Text = $"Sửa sản phẩm: SP{sp.MaSP:D2}";
            txtMaSP.Text = sp.MaSP.ToString();
            txtTenSP.Text = sp.TenSP;
            cboDanhMucChiTiet.SelectedValue = sp.MaDM;
            txtGiaNhap.Text = sp.GiaNhap.ToString("0");
            txtGiaBan.Text = sp.GiaBan.ToString("0");
            txtSoLuongTon.Text = sp.SoLuongTon.ToString();
            nudTonToiThieu.Value = sp.TonToiThieu;
            HienThiAnhLenPictureBox(picPreview, sp.HinhAnh);
        }

        private void ChonVaCopyAnh()
        {
            using var ofd = new OpenFileDialog { Filter = "Hình ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string thuMucAnh = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", "SanPham");
                Directory.CreateDirectory(thuMucAnh);

                string tenFileMoi = $"{DateTime.Now:yyyyMMddHHmmss}_{Path.GetFileName(ofd.FileName)}";
                string duongDanDich = Path.Combine(thuMucAnh, tenFileMoi);
                File.Copy(ofd.FileName, duongDanDich, true);

                _tenFileAnhHienTai = Path.Combine("SanPham", tenFileMoi);
                HienThiAnhLenPictureBox(picPreview, _tenFileAnhHienTai);
            }
        }

        private void HienThiAnhLenPictureBox(PictureBox pic, string tenFile)
        {
            pic.Image?.Dispose();
            pic.Image = null;
            if (string.IsNullOrWhiteSpace(tenFile)) return;

            string fullPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Images", tenFile);
            if (File.Exists(fullPath))
            {
                using var ms = new MemoryStream(File.ReadAllBytes(fullPath));
                pic.Image = Image.FromStream(ms);
            }
        }

        private void LuuThongTinSanPham()
        {
            if (!decimal.TryParse(txtGiaNhap.Text.Trim(), out decimal giaNhap)) giaNhap = 0;
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), out decimal giaBan))
            {
                MessageBox.Show("Giá bán phải là số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sp = new SanPhamDTO
            {
                MaSP = _laThemMoi ? 0 : int.Parse(txtMaSP.Text),
                TenSP = txtTenSP.Text.Trim(),
                MaDM = cboDanhMucChiTiet.SelectedValue is int id ? id : 0,
                GiaNhap = giaNhap,
                GiaBan = giaBan,
                TonToiThieu = (int)nudTonToiThieu.Value,
                HinhAnh = _tenFileAnhHienTai
            };

            string err = _bll.LuuSanPham(sp, _laThemMoi);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(_laThemMoi ? "Thêm sản phẩm thành công!" : "Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DatTrangThaiThemMoi();
            LoadDanhSachSanPham();
        }
    }
}