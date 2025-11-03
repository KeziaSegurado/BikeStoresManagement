using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BikeStoresManagement.Models.ViewModels
{
    public class ReportHomeViewModel
    {
        public string ReportType { get; set; }

        [Display(Name = "File Name")]
        public string FileName { get; set; }

        [Display(Name = "File Type")]
        public string FileType { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }


        public List<PopularProductViewModel> PopularProducts { get; set; }
        public List<SalesReportViewModel> SalesData { get; set; }
        public List<StockReportViewModel> StockData { get; set; }
        public List<StaffPerformanceViewModel> StaffPerformance { get; set; }
        public List<CustomerRankingViewModel> CustomerRanking { get; set; }
        public List<OrderHistoryViewModel> OrderHistory { get; set; }

        
        public List<SavedReport> SavedReports { get; set; }
    }

    public class PopularProductViewModel
    {
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public int SalesCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class StockReportViewModel
    {
        public string StoreName { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class StaffPerformanceViewModel
    {
        public string StaffName { get; set; }
        public decimal TotalSales { get; set; }
        public int OrderCount { get; set; }
        public decimal AverageSale { get; set; }
    }

    public class CustomerRankingViewModel
    {
        public string CustomerName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class OrderHistoryViewModel
    {
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime RequiredDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public string OrderStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public int ProductCount { get; set; }
    }

    public class SavedReport
    {
        public string ReportId { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string Description { get; set; }
        public string ReportType { get; set; }
        public DateTime GeneratedDate { get; set; }
        public ReportHomeViewModel ReportData { get; set; }
    }
}