using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLiCoffeeShop.MVVM.View.Admin.HomePage
{
    public partial class HomeAdminUserControl : UserControl
    {
        public HomeAdminUserControl()
        {
            InitializeComponent();
        }

        // Nhấn Enter trong chat box → gửi
        private void ChatInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (DataContext is QuanLiCoffeeShop.MVVM.ViewModel.Admin.AdminHomeViewModel vm
                    && vm.SendChatCM?.CanExecute(null) == true)
                {
                    vm.SendChatCM.Execute(null);
                }
            }
        }
    }
}
