using BikeStoresManagement.Models;
using BikeStoresManagement.Models.ViewModels;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStoresManagement.Controllers
{
    public class MaintainController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

      

        public async Task<ActionResult> Home()
        {
            var viewModel = new MaintainViewModel
            {
                Staffs = await db.staffs
                    .Include(s => s.store)
                    .Include(s => s.staff1)
                    .ToListAsync(),
                Customers = await db.customers.ToListAsync(),
                Products = await db.products
                    .Include(p => p.brand)
                    .Include(p => p.category)
                    .ToListAsync(),
                Stores = await db.stores.ToListAsync(),
                Brands = await db.brands.ToListAsync(),
                Categories = await db.categories.ToListAsync()
            };

           
            ViewBag.Stores = viewModel.Stores;
            ViewBag.Managers = viewModel.Staffs;

            
            ViewBag.Brands = viewModel.Brands;
            ViewBag.Categories = viewModel.Categories;

           

            return View(viewModel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveStaff(staff staff, bool IsActive)
        {
            
            staff.active = IsActive ? (byte)1 : (byte)0;

            if (ModelState.IsValid)
            {
                if (staff.staff_id == 0)
                {
                    db.staffs.Add(staff);
                    TempData["SuccessMessage"] = "Staff member created successfully.";
                }
                else
                {
                    db.Entry(staff).State = EntityState.Modified;
                    TempData["SuccessMessage"] = "Staff member updated successfully.";
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Home");
            }

            ViewBag.Stores = db.stores.ToList();
            ViewBag.Managers = db.staffs.ToList();
            TempData["ErrorMessage"] = "Please correct the errors and try again.";
            return View("StaffForm", staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff != null)
            {
                var subordinates = await db.staffs.Where(s => s.manager_id == id).ToListAsync();
                foreach (var subordinate in subordinates)
                {
                    subordinate.manager_id = null;
                }

                db.staffs.Remove(staff);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Staff member deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Staff member not found.";
            }
            return RedirectToAction("Home");
        }

        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveCustomer(customer customer)
        {
            if (ModelState.IsValid)
            {
                if (customer.customer_id == 0)
                {
                    db.customers.Add(customer);
                    TempData["SuccessMessage"] = "Customer created successfully.";
                }
                else
                {
                    db.Entry(customer).State = EntityState.Modified;
                    TempData["SuccessMessage"] = "Customer updated successfully.";
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Home");
            }

            TempData["ErrorMessage"] = "Please correct the errors and try again.";
            return RedirectToAction("Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer != null)
            {
                db.customers.Remove(customer);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Customer not found.";
            }
            return RedirectToAction("Home");
        }

      

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveProduct(product product)
        {
            if (ModelState.IsValid)
            {
                if (product.product_id == 0)
                {
                    db.products.Add(product);
                    TempData["SuccessMessage"] = "Product created successfully.";
                }
                else
                {
                    db.Entry(product).State = EntityState.Modified;
                    TempData["SuccessMessage"] = "Product updated successfully.";
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Home");
            }

            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            TempData["ErrorMessage"] = "Please correct the errors and try again.";
            return RedirectToAction("Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product != null)
            {
                db.products.Remove(product);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Product not found.";
            }
            return RedirectToAction("Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }


        [HttpGet]
        public ActionResult CreateStaff()
        {
            
            return RedirectToAction("Home");
        }

        [HttpGet]
        public async Task<ActionResult> EditStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff == null) return HttpNotFound();
            
            return RedirectToAction("Home");
        }

        [HttpGet]
        public ActionResult CreateCustomer()
        {
            
            return RedirectToAction("Home");
        }

        [HttpGet]
        public async Task<ActionResult> EditCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer == null) return HttpNotFound();
           
            return RedirectToAction("Home");
        }

        [HttpGet]
        public ActionResult CreateProduct()
        {
           
            return RedirectToAction("Home");
        }

        [HttpGet]
        public async Task<ActionResult> EditProduct(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product == null) return HttpNotFound();
            
            return RedirectToAction("Home");
        }
    }
}