using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStoresManagement.Models.ViewModels
{
        public class HomeViewModel
        {
            public List<staff> Staffs { get; set; }
            public List<customer> Customers { get; set; }
            public List<product> Products { get; set; }
            public List<brand> Brands { get; set; }
            public List<category> Categories { get; set; }
            public List<store> Stores { get; set; }

        public Dictionary<int, List<string>> StaffSoldItems { get; set; } 
        public Dictionary<int, List<string>> CustomerPurchasedItems { get; set; } 
    }

}