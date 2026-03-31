using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QuanLiCoffeeShop.MVVM.View.Admin.ThongKeManagement
{
    public partial class ThongKeTable : UserControl
    {
        public ThongKeTable()
        {
            InitializeComponent();
            HistoryBd.Background = new SolidColorBrush(Color.FromArgb(255, 255, 195, 161));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                string borderName = button.Tag.ToString();
                ResetBorders();
                HighlightBorder(borderName);
            }
        }

        private void ResetBorders()
        {
            HistoryBd.Background    = new SolidColorBrush(Colors.White);
            RevenueBd.Background    = new SolidColorBrush(Colors.White);
            FavorBd.Background      = new SolidColorBrush(Colors.White);
            IngredientBd.Background = new SolidColorBrush(Colors.White);
        }

        private void HighlightBorder(string borderName)
        {
            var highlight = new SolidColorBrush(Color.FromArgb(255, 255, 195, 161));
            switch (borderName)
            {
                case "HistoryBd":    HistoryBd.Background    = highlight; break;
                case "RevenueBd":    RevenueBd.Background    = highlight; break;
                case "FavorBd":      FavorBd.Background      = highlight; break;
                case "IngredientBd": IngredientBd.Background = highlight; break;
            }
        }
    }
}
