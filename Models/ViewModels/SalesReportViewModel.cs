using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStoresManagement.Models.ViewModels
{
    public class SalesReportViewModel
    {
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string StaffName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime OrderDate { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
    }

}