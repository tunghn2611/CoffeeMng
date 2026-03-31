using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace QuanLiCoffeeShop.Converters
{
    public class IndexConverter : IValueConverter
    {
        public object Convert(object value, Type TargetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value is ListViewItem listViewItem)
                {
                    ListView listView = ItemsControl.ItemsControlFromItemContainer(listViewItem) as ListView;
                    if (listView != null)
                    {
                        int index = listView.ItemContainerGenerator.IndexFromContainer(listViewItem) + 1;
                        return index.ToString();
                    }
                }
                else if (value is DataGridRow dataGridRow)
                {
                    return (dataGridRow.GetIndex() + 1).ToString();
                }
            }
            catch { }
            
            return "1";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
