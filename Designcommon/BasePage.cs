using System.Windows.Forms;

namespace FloristStudio.SharedUI.Design
{
    // Mỗi thành viên tạo 1 UserControl kế thừa BasePage để hiển thị vào vùng trống bên phải
    public class BasePage : UserControl
    {
        protected INavigator? Navigator { get; private set; }

        public BasePage()
        {
            Dock = DockStyle.Fill; // Tự co giãn theo vùng nội dung chính
            BackColor = AppTheme.MainContentBg;
            Font = AppTheme.FontBody;
            DoubleBuffered = true;
        }

        internal void SetNavigator(INavigator navigator)
        {
            Navigator = navigator;
        }
    }
}