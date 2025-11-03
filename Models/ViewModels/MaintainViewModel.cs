using System.Collections.Generic;

namespace BikeStoresManagement.Models.ViewModels
{
    public class MaintainViewModel
    {
        public List<staff> Staffs { get; set; }
        public List<customer> Customers { get; set; }
        public List<product> Products { get; set; }
        public List<store> Stores { get; set; }
        public List<brand> Brands { get; set; }
        public List<category> Categories { get; set; }
    }
}