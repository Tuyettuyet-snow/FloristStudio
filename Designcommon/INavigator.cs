namespace FloristStudio.SharedUI.Design
{
    public enum MenuPageKey
    {
        TrangChu,
        SanPham,
        KhoHang,
        DonHang,
        KhachHang,
        HoSoCaiDat
    }

    public interface INavigator
    {
        void NavigateTo(MenuPageKey pageKey);
    }
}