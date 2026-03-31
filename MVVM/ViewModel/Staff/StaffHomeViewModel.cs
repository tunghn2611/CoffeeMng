using QuanLiCoffeeShop.Core;
using QuanLiCoffeeShop.MVVM.Model.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using QuanLiCoffeeShop.DTOs;

namespace QuanLiCoffeeShop.MVVM.ViewModel.Staff
{
    internal class StaffHomeViewModel : ObservableObject
    {
        private ObservableCollection<List<string>> _GeneralResList;
        public ObservableCollection<List<string>> GeneralResList
        {
            get { return _GeneralResList; }
            set { _GeneralResList = value; OnPropertyChanged(); }
        }

        private ObservableCollection<List<string>> _GeneralRequestList;
        public ObservableCollection<List<string>> GeneralRequestList
        {
            get { return _GeneralRequestList; }
            set { _GeneralRequestList = value; OnPropertyChanged(); }
        }

        private ObservableCollection<BillDTO> CoreBillEmpList;
        private ObservableCollection<BillDTO> _BillEmpList;
        public ObservableCollection<BillDTO> BillEmpList
        {
            get { return _BillEmpList; }
            set { _BillEmpList = value; OnPropertyChanged(); }
        }

        private DateTime _FilterBillDate;
        public DateTime FilterBillDate
        {
            get { return _FilterBillDate; }
            set { _FilterBillDate = value; OnPropertyChanged(); }
        }

        private bool _UseDateFilter;
        public bool UseDateFilter
        {
            get { return _UseDateFilter; }
            set { _UseDateFilter = value; OnPropertyChanged(); }
        }
        public ICommand FirstLoadcommand { get; set; }
        public ICommand SetDateFilterCommand { get; set; }
        public ICommand FilterReservationCommand { get; set; }
        public ICommand SendChatCM { get; set; }
        public ICommand ToggleChatExpandCM { get; set; }

        private string _chatInput;
        public string ChatInput
        {
            get => _chatInput;
            set { _chatInput = value; OnPropertyChanged(); }
        }

        private ObservableCollection<string> _chatMessages = new ObservableCollection<string>();
        public ObservableCollection<string> ChatMessages
        {
            get => _chatMessages;
            set { _chatMessages = value; OnPropertyChanged(); }
        }

        private bool _isChatExpanded;
        public bool IsChatExpanded
        {
            get => _isChatExpanded;
            set { _isChatExpanded = value; OnPropertyChanged(); }
        }

        public StaffHomeViewModel()
        {
            FirstLoadcommand = new RelayCommand<object>((p) => { return true; }, async (p) =>
            {
                GenerateGeneralResList();
                GenerateGeneralRequestList();
                CoreBillEmpList = new ObservableCollection<BillDTO>(await BillService.Ins.GetBillByEmp(MainViewModel.currentEmp.EMP_ID));
                BillEmpList = new ObservableCollection<BillDTO>(CoreBillEmpList);
                UseDateFilter = false;
            });

            SetDateFilterCommand = new RelayCommand<DatePicker>((p) => { return true; }, (p) =>
            {
                if (p.Visibility == Visibility.Visible)
                {
                    p.Visibility = Visibility.Collapsed;
                }
                else
                {
                    p.Visibility = Visibility.Visible;
                    FilterBillDate = DateTime.Today;
                }
                FilterBill(FilterBillDate);
            });

            FilterReservationCommand = new RelayCommand<object>((p) => { return true; }, (p) =>
            {
                FilterBill(FilterBillDate);
            });

            // Tích hợp Google Gemini AI trực tiếp
            SendChatCM = new RelayCommand<object>((p) => true, async (p) =>
            {
                string userMsg = ChatInput?.Trim() ?? "";
                if (string.IsNullOrEmpty(userMsg)) return;

                ChatMessages.Add("🧑 Bạn: " + userMsg);
                ChatInput = string.Empty;
                ChatMessages.Add("🤖 AI: Đang suy nghĩ...");

                string aiReply;
                try
                {
                    string dbSnapshot = await DatabaseContextProvider.Ins.GetDatabaseSnapshotAsync();
                    aiReply = await GeminiService.Ins.AskAsync(userMsg, dbSnapshot);
                }
                catch (Exception ex)
                {
                    aiReply = "Lỗi khi lấy dữ liệu: " + ex.Message;
                }

                if (ChatMessages.Count > 0 && ChatMessages[ChatMessages.Count - 1] == "🤖 AI: Đang suy nghĩ...")
                    ChatMessages.RemoveAt(ChatMessages.Count - 1);

                ChatMessages.Add("🤖 AI: " + aiReply);
            });

            ToggleChatExpandCM = new RelayCommand<object>((p) => true, (p) =>
            {
                IsChatExpanded = !IsChatExpanded;
            });
        }

        private void FilterBill(DateTime filterBillDate)
        {
            if(UseDateFilter)
            {
                BillEmpList = new ObservableCollection<BillDTO>();
                foreach(BillDTO item in CoreBillEmpList)
                {
                    if(item.CREATE_AT.Value.Date ==  filterBillDate.Date)
                        BillEmpList.Add(item);
                }
                BillEmpList = new ObservableCollection<BillDTO>(BillEmpList);
            }
            else
            {
                BillEmpList = CoreBillEmpList;
            }
        }

        private async void GenerateGeneralRequestList()
        {
            GeneralRequestList = new ObservableCollection<List<string>>();
            List<List<string>> temp = await RequestService.Ins.GetGenralRequestStaffList(MainViewModel.currentEmp.EMP_ID);
            if (temp == null) return;
            foreach(List<string> i in temp)
            {
                i.Add("pack://application:,,,/Images/Home/request.png");
                GeneralRequestList.Add(i);
            }
        }

        private async void GenerateGeneralResList()
        {
            GeneralResList = new ObservableCollection<List<string>>();
            List<List<string>> temp = await ReservationService.Ins.GetGenralResList();
            if (temp == null) return;

            foreach (var item in temp)
            {
                item.Add("pack://application:,,,/Images/Home/Reservation.png");
                GeneralResList.Add(item);
            }
        }

    }
}
