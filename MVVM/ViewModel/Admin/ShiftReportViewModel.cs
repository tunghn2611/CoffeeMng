using QuanLiCoffeeShop.Core;
using QuanLiCoffeeShop.DTOs;
using QuanLiCoffeeShop.MVVM.Model.Services;
using System;
using System.Collections.Generic;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace QuanLiCoffeeShop.MVVM.ViewModel.Admin
{
    class ShiftReportViewModel : ObservableObject
    {
        #region Properties
        private ShiftReportDTO _shiftReport;
        public ShiftReportDTO ShiftReport
        {
            get => _shiftReport;
            set { _shiftReport = value; OnPropertyChanged(); }
        }

        private DateTime _selectedDate = DateTime.Today;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(); LoadReport(); }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        private bool _hasData;
        public bool HasData
        {
            get => _hasData;
            set { _hasData = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public ICommand LoadReportCommand { get; set; }
        public ICommand PrintReportCommand { get; set; }
        public ICommand CloseCommand { get; set; }
        #endregion

        public ShiftReportViewModel()
        {
            LoadReportCommand = new RelayCommand<object>((p) => true, (p) => LoadReport());
            PrintReportCommand = new RelayCommand<object>((p) => HasData, (p) => PrintReport(p));
            CloseCommand = new RelayCommand<Window>((p) => true, (p) => { if (p != null) p.Close(); });
        }

        private async void LoadReport()
        {
            IsLoading = true;
            HasData = false;
            try
            {
                var report = await BillService.Ins.GetShiftReportData(SelectedDate);
                if (report != null)
                {
                    ShiftReport = report;
                    HasData = true;
                }
            }
            catch { }
            finally
            {
                IsLoading = false;
            }
        }

        private void PrintReport(object parameter)
        {
            if (ShiftReport == null) return;

            // Tìm FlowDocument từ Window
            FlowDocument doc = null;
            if (parameter is Window window)
            {
                doc = FindFlowDocument(window);
            }

            if (doc == null)
            {
                // Tạo FlowDocument thủ công nếu không tìm được từ UI
                doc = CreateFlowDocument();
            }

            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                // Clone FlowDocument để in
                FlowDocument printDoc = CreateFlowDocument();
                printDoc.PageWidth = printDialog.PrintableAreaWidth;
                printDoc.PageHeight = printDialog.PrintableAreaHeight;
                printDoc.PagePadding = new Thickness(40);
                printDoc.ColumnWidth = double.PositiveInfinity;

                IDocumentPaginatorSource paginatorSource = printDoc;
                printDialog.PrintDocument(paginatorSource.DocumentPaginator, "Báo Cáo Chốt Ca - " + ShiftReport.ReportDate.ToString("dd/MM/yyyy"));
            }
        }

        private FlowDocument FindFlowDocument(DependencyObject parent)
        {
            if (parent == null) return null;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is FlowDocumentScrollViewer viewer)
                    return viewer.Document;
                var result = FindFlowDocument(child);
                if (result != null) return result;
            }
            return null;
        }

        private FlowDocument CreateFlowDocument()
        {
            FlowDocument doc = new FlowDocument();
            doc.FontFamily = new FontFamily("Consolas");
            doc.FontSize = 12;
            doc.PagePadding = new Thickness(30);

            var brown = new SolidColorBrush(Color.FromRgb(96, 49, 39)); // #603127

            // === HEADER ===
            var headerParagraph = new Paragraph();
            headerParagraph.TextAlignment = TextAlignment.Center;
            headerParagraph.Margin = new Thickness(0, 0, 0, 5);
            headerParagraph.Inlines.Add(new Run("ENERGY COFFEE") { FontSize = 20, FontWeight = FontWeights.Bold });
            doc.Blocks.Add(headerParagraph);

            var titleParagraph = new Paragraph();
            titleParagraph.TextAlignment = TextAlignment.Center;
            titleParagraph.Margin = new Thickness(0, 0, 0, 5);
            titleParagraph.Inlines.Add(new Run("☕ BÁO CÁO CHỐT CA") { FontSize = 16, FontWeight = FontWeights.Bold });
            doc.Blocks.Add(titleParagraph);

            doc.Blocks.Add(CreateSeparator());

            // === THÔNG TIN CA ===
            var infoParagraph = new Paragraph();
            infoParagraph.Margin = new Thickness(0, 5, 0, 5);
            infoParagraph.Inlines.Add(new Run($"Ngày:            {ShiftReport.ReportDate:dd/MM/yyyy}\n"));
            infoParagraph.Inlines.Add(new Run($"Ca làm việc:     {ShiftReport.ShiftStart} - {ShiftReport.ShiftEnd}\n"));
            infoParagraph.Inlines.Add(new Run($"Người chốt ca:   {ShiftReport.CashierName ?? "Admin"}"));
            doc.Blocks.Add(infoParagraph);

            doc.Blocks.Add(CreateSeparator());

            // === TỔNG QUAN ===
            doc.Blocks.Add(CreateSectionHeader("TỔNG QUAN"));
            var overviewParagraph = new Paragraph();
            overviewParagraph.Margin = new Thickness(0, 3, 0, 5);
            overviewParagraph.Inlines.Add(new Run($"Tổng số đơn:        {ShiftReport.TotalOrders,8}\n"));
            overviewParagraph.Inlines.Add(new Run($"Đơn thành công:     {ShiftReport.SuccessfulOrders,8}\n"));
            overviewParagraph.Inlines.Add(new Run($"Đơn hủy:            {ShiftReport.CancelledOrders,8}"));
            doc.Blocks.Add(overviewParagraph);

            doc.Blocks.Add(CreateSeparator());

            // === DOANH THU ===
            doc.Blocks.Add(CreateSectionHeader("DOANH THU"));
            var revenueParagraph = new Paragraph();
            revenueParagraph.Margin = new Thickness(0, 3, 0, 5);
            revenueParagraph.Inlines.Add(new Run($"Tổng doanh thu:   {ShiftReport.TotalRevenue,12:N0}đ\n"));
            revenueParagraph.Inlines.Add(new Run($"Giảm giá:         {ShiftReport.TotalDiscount,12:N0}đ\n"));
            revenueParagraph.Inlines.Add(new Run($"Doanh thu thực:   {ShiftReport.NetRevenue,12:N0}đ") { FontWeight = FontWeights.Bold });
            doc.Blocks.Add(revenueParagraph);

            doc.Blocks.Add(CreateSeparator());

            // === TOP 5 BÁN CHẠY ===
            doc.Blocks.Add(CreateSectionHeader("TOP 5 MÓN BÁN CHẠY"));
            if (ShiftReport.TopSellingItems != null && ShiftReport.TopSellingItems.Count > 0)
            {
                for (int i = 0; i < ShiftReport.TopSellingItems.Count; i++)
                {
                    var item = ShiftReport.TopSellingItems[i];
                    var itemParagraph = new Paragraph();
                    itemParagraph.Margin = new Thickness(0, 1, 0, 1);
                    string name = item.ProductName.Length > 20
                        ? item.ProductName.Substring(0, 20)
                        : item.ProductName;
                    itemParagraph.Inlines.Add(new Run($" {i + 1}. {name,-22} {item.Quantity,4} ly"));
                    doc.Blocks.Add(itemParagraph);
                }
            }
            else
            {
                var noParagraph = new Paragraph(new Run("  (Không có dữ liệu)"));
                noParagraph.Margin = new Thickness(0, 3, 0, 3);
                noParagraph.Foreground = Brushes.Gray;
                doc.Blocks.Add(noParagraph);
            }

            doc.Blocks.Add(CreateSeparator());

            // === FOOTER ===
            var signParagraph = new Paragraph();
            signParagraph.Margin = new Thickness(0, 15, 0, 5);
            signParagraph.TextAlignment = TextAlignment.Center;
            signParagraph.Inlines.Add(new Run("Xác nhận chốt ca\n\n"));
            signParagraph.Inlines.Add(new Run("Ký tên: ___________________\n\n"));
            doc.Blocks.Add(signParagraph);

            var footerParagraph = new Paragraph();
            footerParagraph.TextAlignment = TextAlignment.Center;
            footerParagraph.Margin = new Thickness(0, 10, 0, 0);
            footerParagraph.Inlines.Add(new Run("--- Energy Coffee ---\n") { FontStyle = FontStyles.Italic, Foreground = Brushes.Gray });
            footerParagraph.Inlines.Add(new Run($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}") { FontSize = 10, Foreground = Brushes.Gray });
            doc.Blocks.Add(footerParagraph);

            return doc;
        }

        private Paragraph CreateSectionHeader(string title)
        {
            var p = new Paragraph(new Run($"─── {title} ───")
            {
                FontWeight = FontWeights.Bold,
                FontSize = 13
            });
            p.TextAlignment = TextAlignment.Center;
            p.Margin = new Thickness(0, 5, 0, 3);
            return p;
        }

        private Paragraph CreateSeparator()
        {
            var p = new Paragraph(new Run("─────────────────────────────────"))
            {
                Foreground = Brushes.DarkGray
            };
            p.TextAlignment = TextAlignment.Center;
            p.Margin = new Thickness(0, 3, 0, 3);
            return p;
        }
    }
}
