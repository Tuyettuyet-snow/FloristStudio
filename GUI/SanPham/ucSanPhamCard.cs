
using System;
using System.Windows.Forms;

namespace QuanLiCuaHangHoa.GUI.SanPham
{
    public partial class ucSanPhamCard : UserControl
    {
        public ucSanPhamCard()
        {
            InitializeComponent();

            DoubleBuffered = true;
            MinimumSize = new System.Drawing.Size(210, 310);
            Size = new System.Drawing.Size(245, 350);

            Resize += (s, e) => CanChinhNoiDung();
            CanChinhNoiDung();
        }

        public void DatChieuRong(int width)
        {
            Width = Math.Max(MinimumSize.Width, width);
            CanChinhNoiDung();
        }

        private void CanChinhNoiDung()
        {
            if (pnlThongTin == null || layoutNut == null)
                return;

            int width = pnlThongTin.ClientSize.Width;

            lblTonKho.Location = new System.Drawing.Point(
                Math.Max(0, width - lblTonKho.Width), 1);

            int buttonGap = 8;
            int buttonWidth = Math.Max(
                70, (layoutNut.ClientSize.Width - buttonGap) / 2);

            btnSua.Width = buttonWidth;
            btnXoa.Width = buttonWidth;
        }
    }
}
