using System.Windows;
using System.Windows.Input;

namespace QuanLiCoffeeShop.MVVM.View.Admin.HomePage
{
    public partial class ShiftReportWindow : Window
    {
        public ShiftReportWindow()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
