using BikeStoresManagement.Models;
using BikeStoresManagement.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStoresManagement.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Home()
        {
            try
            {
                
                var testConnection = await db.staffs.AnyAsync();
                System.Diagnostics.Debug.WriteLine("Database connection successful");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database connection failed: " + ex.Message);
                TempData["ErrorMessage"] = "Database connection error: " + ex.Message;
            }
            
            var staffs = await db.staffs
                .Include(s => s.store)
                .Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.product)))
                .ToListAsync();

            
            var customers = await db.customers
                .Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.product)))
                .ToListAsync();

            
            var staffSoldItems = new Dictionary<int, List<string>>();
            var customerPurchasedItems = new Dictionary<int, List<string>>();

            
            foreach (var staff in staffs)
            {
                var soldItems = staff.orders
                    .SelectMany(o => o.order_items)
                    .Select(oi => oi.product.product_name)
                    .Distinct()
                    .ToList();

                staffSoldItems[staff.staff_id] = soldItems;
            }

           
            foreach (var customer in customers)
            {
                var purchasedItems = customer.orders
                    .SelectMany(o => o.order_items)
                    .Select(oi => oi.product.product_name)
                    .Distinct()
                    .ToList();

                customerPurchasedItems[customer.customer_id] = purchasedItems;
            }

            var viewModel = new HomeViewModel
            {
                Staffs = staffs,
                Customers = customers,
                Products = await db.products
                    .Include(p => p.brand)
                    .Include(p => p.category)
                    .ToListAsync(),
                Brands = await db.brands.ToListAsync(),
                Categories = await db.categories.ToListAsync(),
                Stores = await db.stores.ToListAsync(),
                StaffSoldItems = staffSoldItems,
                CustomerPurchasedItems = customerPurchasedItems
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(FormCollection form)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== CREATE STAFF STARTED ===");
                System.Diagnostics.Debug.WriteLine("Form data received:");

                
                foreach (string key in form.AllKeys)
                {
                    System.Diagnostics.Debug.WriteLine($"{key}: {form[key]}");
                }

                var newStaff = new staff
                {
                    first_name = form["first_name"],
                    last_name = form["last_name"],
                    email = form["email"],
                    phone = form["phone"] ?? string.Empty,
                    store_id = int.Parse(form["store_id"]),
                    active = 1
                };

                System.Diagnostics.Debug.WriteLine("Staff object created:");
                System.Diagnostics.Debug.WriteLine($"Name: {newStaff.first_name} {newStaff.last_name}");
                System.Diagnostics.Debug.WriteLine($"Email: {newStaff.email}");
                System.Diagnostics.Debug.WriteLine($"Store ID: {newStaff.store_id}");

                db.staffs.Add(newStaff);
                await db.SaveChangesAsync();

                System.Diagnostics.Debug.WriteLine("=== CREATE STAFF SUCCESS ===");
                TempData["SuccessMessage"] = "Staff member created successfully!";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=== CREATE STAFF ERROR ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "Error creating staff member: " + ex.Message;
            }

            return RedirectToAction("Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(FormCollection form)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== CREATE CUSTOMER STARTED ===");

                var newCustomer = new customer
                {
                    first_name = form["first_name"],
                    last_name = form["last_name"],
                    email = form["email"],
                    phone = form["phone"] ?? string.Empty,
                    street = form["street"] ?? string.Empty,
                    city = form["city"] ?? string.Empty,
                    state = form["state"] ?? string.Empty,
                    zip_code = form["zip_code"] ?? string.Empty
                };

                System.Diagnostics.Debug.WriteLine("Customer object created:");
                System.Diagnostics.Debug.WriteLine($"Name: {newCustomer.first_name} {newCustomer.last_name}");

                db.customers.Add(newCustomer);
                await db.SaveChangesAsync();

                System.Diagnostics.Debug.WriteLine("=== CREATE CUSTOMER SUCCESS ===");
                TempData["SuccessMessage"] = "Customer created successfully!";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=== CREATE CUSTOMER ERROR ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "Error creating customer: " + ex.Message;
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

    }
}