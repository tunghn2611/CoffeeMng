using QuanLiCoffeeShop.MVVM.View.Admin;
using System;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows;
using QuanLiCoffeeShop.DTOs;
using QuanLiCoffeeShop.MVVM.View.Admin.ThongKeManagement.LichSuBan;
using QuanLiCoffeeShop.MVVM.View.Admin.ThongKeManagement.DoanhThu;
using QuanLiCoffeeShop.MVVM.View.Admin.ThongKeManagement.MonUaThich;
using QuanLiCoffeeShop.MVVM.View.Admin.ThongKeManagement.IngredientStat;
using QuanLiCoffeeShop.MVVM.ViewModel.Admin;
using QuanLiCoffeeShop.MVVM.View.Admin.ThongKeManagement;
using QuanLiCoffeeShop.MVVM.Model;
using QuanLiCoffeeShop.MVVM.Model.Services;
using QuanLiCoffeeShop.MVVM.View.Message;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using LiveCharts.Wpf;
using LiveCharts;
using System.Diagnostics;
using System.Xml.Linq;
using static System.Data.Entity.Infrastructure.Design.Executor;


namespace QuanLiCoffeeShop.MVVM.ViewModel.Admin
{
    public partial class ThongKeViewModel : BaseViewModel
    {
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }
        private DateTime _selectedDateFrom;
        public DateTime SelectedDateFrom
        {
            get { return _selectedDateFrom; }
            set 
            {
                _selectedDateFrom = value;
                OnPropertyChanged();
            }
        }
        private DateTime _selectedDateTo;
        public DateTime SelectedDateTo
        {
            get { return _selectedDateTo; }
            set 
            {
                _selectedDateTo = value; 
                OnPropertyChanged();
            }
        }
        
        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                _selectedYear = value;
                OnPropertyChanged();
            }
        }

        private List<int> _yearList;
        public List<int> YearList
        {
            get => _yearList;
            set { _yearList = value; OnPropertyChanged(); }
        }

        public ICommand SelectMonthCM { get; set; }
        public ICommand SelectQuarterCM { get; set; }
        public ICommand FirstLoadCM { get; set; }
        public ICommand CloseWdCM { get; set; }
        public ICommand HistoryCM { get; set; }
        public ICommand RevenueCM { get; set; }
        public ICommand FavorCM { get; set; }
        public ICommand IngredientCM { get; set; }
        public ICommand TonKhoCM { get; set; }
        public ICommand SwitchToUsageCM { get; set; }
        public ICommand SwitchToTonKhoCM { get; set; }
        public ICommand InfoBillCM { get; set; }
        public ICommand DeleteBillCM { get; set; }
        public ICommand DateChange { get; set; }

        private ObservableCollection<IngredientStatDTO> _ingredientStatList;
        public ObservableCollection<IngredientStatDTO> IngredientStatList
        {
            get => _ingredientStatList;
            set { _ingredientStatList = value; OnPropertyChanged(); }
        }

        private int _ingredientStatCount;
        public int IngredientStatCount
        {
            get => _ingredientStatCount;
            set { _ingredientStatCount = value; OnPropertyChanged(); }
        }

        private bool _isIngredientTabActive;

        private bool _isUsageView = true;
        public bool IsUsageView
        {
            get => _isUsageView;
            set { _isUsageView = value; OnPropertyChanged(); }
        }

        private bool _isTonKhoView;
        public bool IsTonKhoView
        {
            get => _isTonKhoView;
            set { _isTonKhoView = value; OnPropertyChanged(); }
        }

        private ObservableCollection<IngredientDTO> _tonKhoList;
        public ObservableCollection<IngredientDTO> TonKhoList
        {
            get => _tonKhoList;
            set { _tonKhoList = value; OnPropertyChanged(); }
        }

        private int _tonKhoCount;
        public int TonKhoCount
        {
            get => _tonKhoCount;
            set { _tonKhoCount = value; OnPropertyChanged(); }
        }

        private int _tonKhoHetHang;
        public int TonKhoHetHang
        {
            get => _tonKhoHetHang;
            set { _tonKhoHetHang = value; OnPropertyChanged(); }
        }

        public ThongKeViewModel()
        {
            SelectedDateFrom = DateTime.Today.AddDays(-2);
            SelectedDateTo = DateTime.Today;
            
            int currentYear = DateTime.Now.Year;
            SelectedYear = currentYear;
            YearList = new List<int>();
            for (int i = 2020; i <= currentYear; i++)
            {
                YearList.Add(i);
            }

            FirstLoadCM = new RelayCommand<Frame>((p) => { return true; }, async (p) =>
            {
                try
                {
                    IsBusy = true;
                    SelectedDateTo = DateTime.Today;
                    SelectedDateFrom = DateTime.Today.AddDays(-2);
                    SumBillTotal = 0;
                    var bills = await Task.Run(() => BillService.Ins.GetAllBill());
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        BillList = new ObservableCollection<BillDTO>(bills);
                        billList = new List<BillDTO>(BillList);
                        BillList = new ObservableCollection<BillDTO>(billList.FindAll(x => x.CREATE_AT.GetValueOrDefault().Date >= SelectedDateFrom.Date 
                                                                                        && x.CREATE_AT.GetValueOrDefault().Date <= SelectedDateTo.Date));
                        p.Content = new LichSuTable();
                    });

                    FavorList = new ObservableCollection<ProductDTO>(await Task.Run(() => ThongKeService.Ins.GetTop10SalerBetween(SelectedDateFrom, SelectedDateTo)));
                }
                finally
                {
                    IsBusy = false;
                }
            });
            DateChange = new RelayCommand<object>((p) => {
                if (SelectedDateFrom > SelectedDateTo)
                {
                    MessageBoxCustom.Show(MessageBoxCustom.Error, "Khoảng thời gian không hợp lệ.");
                    return false;
                }
                return true;
            }, async (p) =>
            {
                try
                {
                    IsBusy = true;
                    await Task.Run(() =>
                    {
                        BillList = new ObservableCollection<BillDTO>(billList.FindAll(x => x.CREATE_AT.GetValueOrDefault().Date >= SelectedDateFrom.Date
                                                                                        && x.CREATE_AT.GetValueOrDefault().Date <= SelectedDateTo.Date));
                    });

                    await LoadRevenueDataAsync();

                    // Món ưa thích
                    FavorList = new ObservableCollection<ProductDTO>(await Task.Run(() => ThongKeService.Ins.GetTop10SalerBetween(SelectedDateFrom, SelectedDateTo)));

                    // Nguyên liệu (chỉ refresh nếu tab đang active)
                    if (_isIngredientTabActive)
                        await LoadIngredientStatAsync();
                }
                finally
                {
                    IsBusy = false;
                }
            });
            HistoryCM = new RelayCommand<Frame>((p) => { return true; }, (p) =>
            {
                _isIngredientTabActive = false;
                p.Content = new LichSuTable();

                BillList = new ObservableCollection<BillDTO>(billList.FindAll(x => x.CREATE_AT.GetValueOrDefault().Date >= SelectedDateFrom.Date
                                                                                        && x.CREATE_AT.GetValueOrDefault().Date <= SelectedDateTo.Date));
            });

            CloseWdCM = new RelayCommand<Window>((p) => { return true; }, (p) =>
            {
                p.Close();
            });
            DeleteBillCM = new RelayCommand<object>((p) => { return true; }, async (p) =>
            {
                DeleteMessage wd = new DeleteMessage();
                wd.ShowDialog();
                if (wd.DialogResult == true)
                {
                    (bool sucess, string messageDelete) = await BillService.Ins.DeleteBill(SelectedItem);
                    if (sucess)
                    {
                        BillList.Remove(SelectedItem);
                        billList = new List<BillDTO>(BillList);
                        MessageBoxCustom.Show(MessageBoxCustom.Success, "Xóa thành công");
                    }
                    else
                    {
                        MessageBoxCustom.Show(MessageBoxCustom.Error, messageDelete);
                    }
                }
            });
            #region DoanhThu
            RevenueCM = new RelayCommand<Frame>((p) => { return true; }, async (p) =>
            {
                _isIngredientTabActive = false;
                await LoadRevenueDataAsync(p);
            });
            #endregion

            FavorCM = new RelayCommand<Frame>((p) => { return true; }, async (p) =>
            {
                _isIngredientTabActive = false;
                p.Content = new MonUaThichTable();
                FavorList = new ObservableCollection<ProductDTO>(await Task.Run(() => ThongKeService.Ins.GetTop10SalerBetween(SelectedDateFrom, SelectedDateTo)));
            });

            IngredientCM = new RelayCommand<Frame>((p) => { return true; }, async (p) =>
            {
                _isIngredientTabActive = true;
                // Reset về tab Tiêu thụ mỗi khi vào tab Nguyên liệu
                IsUsageView = true;
                IsTonKhoView = false;
                
                IngredientStatTable page = new IngredientStatTable();
                page.DataContext = this;
                p.Content = page;
                
                await LoadIngredientStatAsync();
                await LoadTonKhoAsync();
            });

            // Sub-tab: chuyển sang view Tiêu thụ (trong tab Nguyên liệu)
            SwitchToUsageCM = new RelayCommand<object>((p) => { return true; }, async (p) =>
            {
                IsUsageView  = true;
                IsTonKhoView = false;
                await LoadIngredientStatAsync();
            });

            // Sub-tab: chuyển sang view Tồn kho (trong tab Nguyên liệu)
            SwitchToTonKhoCM = new RelayCommand<object>((p) => { return true; }, async (p) =>
            {
                IsUsageView  = false;
                IsTonKhoView = true;
                await LoadTonKhoAsync();
            });

            InfoBillCM = new RelayCommand<BillDTO>((p) => { return true; }, (p) =>
            {
                if (SelectedItem == null)
                {
                    System.Windows.MessageBox.Show("SelectedItem null???");
                }
                else
                {
                    BillDTO a = SelectedItem;
                    if (SelectedItem.CUS_ID != null) CusName = SelectedItem.CUSTOMER.CUS_NAME;
                    else CusName = "Khách vãng lai";
                    EmpName = SelectedItem.EMPLOYEE.EMP_NAME;
                    BillDate = SelectedItem.CREATE_AT.ToString();
                    BillValue = SelectedItem.TOTAL_COST ?? 0;
                    BillDiscount = SelectedItem.DISCOUNT ?? 0;
                    ProductList = new ObservableCollection<Bill_InfoDTO>(SelectedItem.BillInfo);
                    ChiTietHoaDon wd = new ChiTietHoaDon();
                    wd.ShowDialog();
                }
            });

            SelectMonthCM = new RelayCommand<string>((p) => { return true; }, (p) =>
            {
                if (int.TryParse(p, out int month))
                {
                    // Set backing fields directly to avoid intermediate DatePicker events
                    _selectedDateFrom = new DateTime(SelectedYear, month, 1);
                    _selectedDateTo = new DateTime(SelectedYear, month, DateTime.DaysInMonth(SelectedYear, month));
                    OnPropertyChanged(nameof(SelectedDateFrom));
                    OnPropertyChanged(nameof(SelectedDateTo));
                    
                    if (DateChange.CanExecute(null))
                        DateChange.Execute(null);
                }
            });

            SelectQuarterCM = new RelayCommand<string>((p) => { return true; }, (p) =>
            {
                if (int.TryParse(p, out int quarter))
                {
                    int startMonth = (quarter - 1) * 3 + 1;
                    int endMonth = startMonth + 2;
                    // Set backing fields directly to avoid intermediate DatePicker events
                    _selectedDateFrom = new DateTime(SelectedYear, startMonth, 1);
                    _selectedDateTo = new DateTime(SelectedYear, endMonth, DateTime.DaysInMonth(SelectedYear, endMonth));
                    OnPropertyChanged(nameof(SelectedDateFrom));
                    OnPropertyChanged(nameof(SelectedDateTo));
                    
                    if (DateChange.CanExecute(null))
                        DateChange.Execute(null);
                }
            });
        }

        private async Task LoadRevenueDataAsync(Frame p = null)
        {
            SumBillTotal = 0;

            if (p != null)
                p.Content = new DoanhThuTable();

            var revenueValues = new List<int>();
            var dates = new List<DateTime>();
            var currentDate = SelectedDateFrom;
            var endDate = SelectedDateTo.AddDays(1);

            while (currentDate <= endDate)
            {
                int dailyRevenue = await Task.Run(() => BillService.Ins.getBillByDate(currentDate));
                revenueValues.Add(dailyRevenue);
                SumBillTotal += dailyRevenue;
                dates.Add(currentDate);
                currentDate = currentDate.AddDays(1);
            }

            Labels = dates.Select(date => date.ToString("dd/MM/yyyy")).ToArray();
            RevenueSeries = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Doanh thu",
                    Values = new ChartValues<int>(revenueValues),
                }
            };
            YFormatter = value => value.ToString("N");
        }

        // FIX: Bỏ Task.Run vì GetIngredientUsageByDateRange đã là async Task.
        // Task.Run bọc async method không unwrap đúng và gây lỗi STA khi
        // MessageBoxCustom.Show() bị gọi từ background thread pool.
        private async Task LoadIngredientStatAsync()
        {
            try
            {
                var stats = await ThongKeService.Ins.GetIngredientUsageByDateRange(
                    SelectedDateFrom,
                    SelectedDateTo.Date.AddDays(1).AddSeconds(-1));

                if (stats != null)
                {
                    IngredientStatList = new ObservableCollection<IngredientStatDTO>(stats);
                    IngredientStatCount = stats.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBoxCustom.Show(MessageBoxCustom.Error, $"Lỗi tải thống kê nguyên liệu: {ex.Message}");
            }
        }

        // Tải tồn kho thực tế (IMPORT - EXPORT)
        private async Task LoadTonKhoAsync()
        {
            try
            {
                var list = await IngredientService.Ins.GetAllIngredients();
                if (list != null)
                {
                    TonKhoList    = new ObservableCollection<IngredientDTO>(list);
                    TonKhoCount   = list.Count;
                    TonKhoHetHang = list.Count(x => x.Quantity <= 0);
                }
            }
            catch (Exception ex)
            {
                MessageBoxCustom.Show(MessageBoxCustom.Error, $"Lỗi tải tồn kho: {ex.Message}");
            }
        }

    }
}
