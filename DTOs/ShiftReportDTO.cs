using System;
using System.Collections.Generic;

namespace QuanLiCoffeeShop.DTOs
{
    public class TopSellingItemDTO
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
    }

    public class ShiftReportDTO
    {
        public DateTime ReportDate { get; set; }
        public string ShiftStart { get; set; }
        public string ShiftEnd { get; set; }
        public string CashierName { get; set; }

        // Tổng quan
        public int TotalOrders { get; set; }
        public int SuccessfulOrders { get; set; }
        public int CancelledOrders { get; set; }

        // Doanh thu
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetRevenue { get; set; }

        // Top bán chạy
        public List<TopSellingItemDTO> TopSellingItems { get; set; }

        // Thời gian in
        public DateTime PrintedAt { get; set; }
    }
}
