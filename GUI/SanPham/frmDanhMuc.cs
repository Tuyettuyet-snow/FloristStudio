using QuanLiCuaHangHoa.BLL;

namespace QuanLiCuaHangHoa.GUI.SanPham
{
    public partial class frmDanhMuc : Form
    {
        private readonly SanPhamBLL _bll = new();

        public frmDanhMuc()
        {
            InitializeComponent();
            LoadDanhSach();

            dgvDanhMuc.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    txtMaDM.Text = dgvDanhMuc.Rows[e.RowIndex].Cells["MaDM"].Value?.ToString();
                    txtTenDM.Text = dgvDanhMuc.Rows[e.RowIndex].Cells["TenDM"].Value?.ToString();
                }
            };

            btnThem.Click += (s, e) =>
            {
                string err = _bll.ThemDanhMuc(txtTenDM.Text);
                if (!string.IsNullOrEmpty(err)) { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                LamMoi();
            };

            btnSua.Click += (s, e) =>
            {
                if (!int.TryParse(txtMaDM.Text, out int maDM)) { MessageBox.Show("Chọn một danh mục để sửa!"); return; }
                string err = _bll.SuaDanhMuc(maDM, txtTenDM.Text);
                if (!string.IsNullOrEmpty(err)) { MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                LamMoi();
            };

            btnXoa.Click += (s, e) =>
            {
                if (!int.TryParse(txtMaDM.Text, out int maDM)) { MessageBox.Show("Chọn một danh mục để xóa!"); return; }
                if (MessageBox.Show("Xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string err = _bll.XoaDanhMuc(maDM);
                    if (!string.IsNullOrEmpty(err)) { MessageBox.Show(err, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    LamMoi();
                }
            };

            btnLamMoi.Click += (s, e) => LamMoi();
        }

        private void LoadDanhSach()
        {
            dgvDanhMuc.DataSource = null;
            dgvDanhMuc.DataSource = _bll.LayTatCaDanhMuc();
            if (dgvDanhMuc.Columns["MaDM"] != null) dgvDanhMuc.Columns["MaDM"]!.HeaderText = "Mã DM";
            if (dgvDanhMuc.Columns["TenDM"] != null) dgvDanhMuc.Columns["TenDM"]!.HeaderText = "Tên danh mục";
        }

        private void LamMoi()
        {
            txtMaDM.Clear();
            txtTenDM.Clear();
            LoadDanhSach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }
    }
}