using System.Windows.Forms;
using FloristStudio.SharedUI.Design;
using QuanLiCuaHangHoa.GUI;

namespace FloristStudio.SharedUI
{
    public class MainShellForm : BaseForm
    {
        public MainShellForm()
        {
            RegisterPage(MenuPageKey.TrangChu, () => new HomePage());
            RegisterPage(MenuPageKey.HoSoCaiDat, () => new ProfilePage());
            NavigateTo(MenuPageKey.TrangChu);
        }
    }
}