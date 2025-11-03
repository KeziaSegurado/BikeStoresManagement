using BikeStoresManagement.Models;
using BikeStoresManagement.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;

namespace BikeStoresManagement.Controllers
{
    public class ReportController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        public async Task<ActionResult> Home()
        {
            try
            {
                var viewModel = new ReportHomeViewModel
                {
                    ReportType = "popular",
                    FileType = "json",
                    SavedReports = GetSavedReportsFromSession()
                };

  
                var popularProducts = await db.order_items
                    .Include(oi => oi.product)
                    .Include(oi => oi.product.brand)
                    .Include(oi => oi.product.category)
                    .GroupBy(oi => oi.product)
                    .Select(g => new PopularProductViewModel
                    {
                        ProductName = g.Key.product_name,
                        Brand = g.Key.brand.brand_name,
                        Category = g.Key.category.category_name,
                        SalesCount = g.Sum(oi => oi.quantity),
                        TotalRevenue = g.Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount))
                    })
                    .OrderByDescending(x => x.SalesCount)
                    .Take(10)
                    .ToListAsync();

                viewModel.PopularProducts = popularProducts;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading initial report data.";
                return View(new ReportHomeViewModel
                {
                    FileType = "json",
                    SavedReports = GetSavedReportsFromSession()
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> GenerateReport(string reportType, string fileName, string fileType, string description, string action)
        {
            var viewModel = new ReportHomeViewModel
            {
                ReportType = reportType,
                FileName = fileName,
                FileType = fileType,
                Description = description,
                SavedReports = GetSavedReportsFromSession()
            };

            try
            {
             
                var popularProducts = await db.order_items
                    .Include(oi => oi.product)
                    .Include(oi => oi.product.brand)
                    .Include(oi => oi.product.category)
                    .GroupBy(oi => oi.product)
                    .Select(g => new PopularProductViewModel
                    {
                        ProductName = g.Key.product_name,
                        Brand = g.Key.brand.brand_name,
                        Category = g.Key.category.category_name,
                        SalesCount = g.Sum(oi => oi.quantity),
                        TotalRevenue = g.Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount))
                    })
                    .OrderByDescending(x => x.SalesCount)
                    .Take(10)
                    .ToListAsync();

                viewModel.PopularProducts = popularProducts;

                
                if (action == "save" && !string.IsNullOrEmpty(fileName))
                {
                    SaveReportToSession(viewModel);
                    TempData["SuccessMessage"] = $"Report '{fileName}' saved successfully as {fileType.ToUpper()}!";
                }
                else if (action == "generate")
                {
                    TempData["SuccessMessage"] = "Report generated successfully!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error generating report: {ex.Message}";
            }

            return View("Home", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteReport(string reportId)
        {
            try
            {
                var savedReports = GetSavedReportsFromSession();
                var reportToDelete = savedReports.FirstOrDefault(r => r.ReportId == reportId);

                if (reportToDelete != null)
                {
                    savedReports.Remove(reportToDelete);
                    Session["SavedReports"] = savedReports;
                    TempData["SuccessMessage"] = "Report deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Report not found!";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting report: {ex.Message}";
            }

            return RedirectToAction("Home");
        }

        public ActionResult DownloadReport(string reportId)
        {
            try
            {
                var savedReports = GetSavedReportsFromSession();
                var report = savedReports.FirstOrDefault(r => r.ReportId == reportId);

                if (report == null)
                {
                    TempData["ErrorMessage"] = "Report not found!";
                    return RedirectToAction("Home");
                }

                
                switch (report.FileType.ToLower())
                {
                    case "pdf":
                        return GeneratePdfReport(report);
                    case "excel":
                        return GenerateExcelReport(report);
                    case "json":
                    default:
                        return GenerateJsonReport(report);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error downloading report: {ex.Message}";
                return RedirectToAction("Home");
            }
        }

        private ActionResult GenerateJsonReport(SavedReport report)
        {
            var downloadData = new
            {
                FileName = report.FileName,
                ReportType = report.ReportType,
                Description = report.Description,
                GeneratedDate = report.GeneratedDate,
                FileType = report.FileType,
                ReportData = new
                {
                    PopularProducts = report.ReportData.PopularProducts?.Select(p => new
                    {
                        ProductName = p.ProductName,
                        Brand = p.Brand,
                        Category = p.Category,
                        SalesCount = p.SalesCount,
                        TotalRevenue = p.TotalRevenue
                    }).ToList()
                }
            };

            var serializer = new JavaScriptSerializer();
            var jsonData = serializer.Serialize(downloadData);
            byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(jsonData);
            return File(fileBytes, "application/json", $"{report.FileName}.json");
        }

        private ActionResult GeneratePdfReport(SavedReport report)
        {
            using (var memoryStream = new MemoryStream())
            {
                
                var document = new Document(PageSize.A4, 50, 50, 25, 25);
                var writer = PdfWriter.GetInstance(document, memoryStream);

                document.Open();

            
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                var title = new Paragraph($"Popular Products Report", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);

                
                var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                var date = new Paragraph($"Generated: {report.GeneratedDate:yyyy-MM-dd HH:mm}", dateFont);
                date.Alignment = Element.ALIGN_CENTER;
                document.Add(date);

                document.Add(new Paragraph(" "));

                
                if (!string.IsNullOrEmpty(report.Description))
                {
                    var descFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                    var desc = new Paragraph($"Description: {report.Description}", descFont);
                    document.Add(desc);
                    document.Add(new Paragraph(" "));
                }

               
                var table = new PdfPTable(5);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 3, 2, 2, 2, 3 });

                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                table.AddCell(new PdfPCell(new Phrase("Product", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Brand", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Category", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Units Sold", headerFont)));
                table.AddCell(new PdfPCell(new Phrase("Total Revenue", headerFont)));

                
                var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
                foreach (var product in report.ReportData.PopularProducts)
                {
                    table.AddCell(new PdfPCell(new Phrase(product.ProductName, cellFont)));
                    table.AddCell(new PdfPCell(new Phrase(product.Brand, cellFont)));
                    table.AddCell(new PdfPCell(new Phrase(product.Category, cellFont)));
                    table.AddCell(new PdfPCell(new Phrase(product.SalesCount.ToString(), cellFont)));
                    table.AddCell(new PdfPCell(new Phrase(product.TotalRevenue.ToString("C"), cellFont)));
                }

                document.Add(table);

               
                document.Add(new Paragraph(" "));
                var summaryFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);
                var totalProducts = report.ReportData.PopularProducts.Count;
                var totalUnits = report.ReportData.PopularProducts.Sum(p => p.SalesCount);
                var totalRevenue = report.ReportData.PopularProducts.Sum(p => p.TotalRevenue);

                document.Add(new Paragraph($"Summary: {totalProducts} products, {totalUnits} total units sold, {totalRevenue:C} total revenue", summaryFont));

                document.Close();

                return File(memoryStream.ToArray(), "application/pdf", $"{report.FileName}.pdf");
            }
        }

        private ActionResult GenerateExcelReport(SavedReport report)
        {
            using (var package = new ExcelPackage())
            {
                
                var worksheet = package.Workbook.Worksheets.Add("Popular Products Report");

              
                worksheet.Cells[1, 1].Value = "Popular Products Report";
                worksheet.Cells[1, 1, 1, 5].Merge = true;
                worksheet.Cells[1, 1].Style.Font.Bold = true;
                worksheet.Cells[1, 1].Style.Font.Size = 16;
                worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

               
                worksheet.Cells[2, 1].Value = $"Generated: {report.GeneratedDate:yyyy-MM-dd HH:mm}";
                worksheet.Cells[2, 1, 2, 5].Merge = true;
                worksheet.Cells[2, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                if (!string.IsNullOrEmpty(report.Description))
                {
                    worksheet.Cells[3, 1].Value = $"Description: {report.Description}";
                    worksheet.Cells[3, 1, 3, 5].Merge = true;
                }

              
                var headerRow = string.IsNullOrEmpty(report.Description) ? 4 : 5;
                worksheet.Cells[headerRow, 1].Value = "Product";
                worksheet.Cells[headerRow, 2].Value = "Brand";
                worksheet.Cells[headerRow, 3].Value = "Category";
                worksheet.Cells[headerRow, 4].Value = "Units Sold";
                worksheet.Cells[headerRow, 5].Value = "Total Revenue";

               
                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Cells[headerRow, i].Style.Font.Bold = true;
                    worksheet.Cells[headerRow, i].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[headerRow, i].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                
                int row = headerRow + 1;
                foreach (var product in report.ReportData.PopularProducts)
                {
                    worksheet.Cells[row, 1].Value = product.ProductName;
                    worksheet.Cells[row, 2].Value = product.Brand;
                    worksheet.Cells[row, 3].Value = product.Category;
                    worksheet.Cells[row, 4].Value = product.SalesCount;
                    worksheet.Cells[row, 5].Value = product.TotalRevenue;
                    worksheet.Cells[row, 5].Style.Numberformat.Format = "$#,##0.00";
                    row++;
                }

                
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                worksheet.Cells[row + 1, 1].Value = "Summary";
                worksheet.Cells[row + 1, 1].Style.Font.Bold = true;
                worksheet.Cells[row + 2, 1].Value = "Total Products:";
                worksheet.Cells[row + 2, 2].Value = report.ReportData.PopularProducts.Count;
                worksheet.Cells[row + 3, 1].Value = "Total Units Sold:";
                worksheet.Cells[row + 3, 2].Value = report.ReportData.PopularProducts.Sum(p => p.SalesCount);
                worksheet.Cells[row + 4, 1].Value = "Total Revenue:";
                worksheet.Cells[row + 4, 2].Value = report.ReportData.PopularProducts.Sum(p => p.TotalRevenue);
                worksheet.Cells[row + 4, 2].Style.Numberformat.Format = "$#,##0.00";

                return File(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{report.FileName}.xlsx");
            }
        }

        private List<SavedReport> GetSavedReportsFromSession()
        {
            return Session["SavedReports"] as List<SavedReport> ?? new List<SavedReport>();
        }

        private void SaveReportToSession(ReportHomeViewModel viewModel)
        {
            var savedReports = GetSavedReportsFromSession();

            var savedReport = new SavedReport
            {
                ReportId = Guid.NewGuid().ToString(),
                FileName = viewModel.FileName,
                FileType = viewModel.FileType, 
                Description = viewModel.Description,
                ReportType = viewModel.ReportType,
                GeneratedDate = DateTime.Now,
                ReportData = new ReportHomeViewModel
                {
                    ReportType = viewModel.ReportType,
                    FileName = viewModel.FileName,
                    FileType = viewModel.FileType,
                    Description = viewModel.Description,
                    PopularProducts = viewModel.PopularProducts?.Select(p => new PopularProductViewModel
                    {
                        ProductName = p.ProductName,
                        Brand = p.Brand,
                        Category = p.Category,
                        SalesCount = p.SalesCount,
                        TotalRevenue = p.TotalRevenue
                    }).ToList(),
                    SavedReports = new List<SavedReport>()
                }
            };

            savedReports.Add(savedReport);
            Session["SavedReports"] = savedReports;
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