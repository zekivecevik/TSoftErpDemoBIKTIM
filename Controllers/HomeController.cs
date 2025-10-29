using Microsoft.AspNetCore.Mvc;
using TSoftErpDemo.Models;
using TSoftApiClient.Models;
using TSoftApiClient.Services;

namespace TSoftErpDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly TSoftApiService _tsoftService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(TSoftApiService tsoftService, ILogger<HomeController> logger)
        {
            _tsoftService = tsoftService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Demo verilerle dashboard oluştur
                ViewBag.OrdersToday = 12;
                ViewBag.RevenueToday = 45000m;
                ViewBag.OutOfStockCount = 3;
                ViewBag.LowStockCount = 8;
                ViewBag.ProcessingOrders = 5;
                ViewBag.ActiveProducts = 125;

                ViewBag.TotalOrders = 1250;
                ViewBag.OrdersThisWeek = 85;
                ViewBag.OrdersThisMonth = 340;

                ViewBag.TotalRevenue = 2500000m;
                ViewBag.RevenueThisWeek = 180000m;

                ViewBag.TotalCustomers = 450;
                ViewBag.NewCustomersThisWeek = 12;

                ViewBag.TotalStock = 15600;
                ViewBag.TotalProducts = 125;

                ViewBag.PendingOrders = 8;

                ViewBag.TopSellingOrderCount = 30;

                // Bildirimler
                ViewBag.Alerts = new List<DashboardAlert>
                {
                    new DashboardAlert { Type = "danger", Icon = "🚫", Title = "Tükenen Ürünler", Message = "Stokta kalmayan ürünler var", Count = 3, Link = "/Products?filter=outofstock" },
                    new DashboardAlert { Type = "warning", Icon = "⚠️", Title = "Kritik Stok", Message = "Stok seviyesi düşük ürünler", Count = 8, Link = "/Products?filter=lowstock" },
                    new DashboardAlert { Type = "info", Icon = "📦", Title = "İşlemde", Message = "İşlem bekleyen siparişler", Count = 5, Link = "/Orders?filter=processing" }
                };

                // Son 5 gün grafiği
                ViewBag.Last7DaysChart = new List<(DateTime Date, decimal Revenue, int OrderCount)>
                {
                    (DateTime.Today.AddDays(-4), 35000m, 8),
                    (DateTime.Today.AddDays(-3), 42000m, 10),
                    (DateTime.Today.AddDays(-2), 38000m, 9),
                    (DateTime.Today.AddDays(-1), 45000m, 12),
                    (DateTime.Today, 48000m, 15)
                };

                // En çok satan ürünler
                ViewBag.TopSellingProducts = new List<TopSellingProduct>
                {
                    new TopSellingProduct { ProductName = "Ürün A", ProductCode = "PRD001", TotalSold = 145, Revenue = 72500m },
                    new TopSellingProduct { ProductName = "Ürün B", ProductCode = "PRD002", TotalSold = 128, Revenue = 64000m },
                    new TopSellingProduct { ProductName = "Ürün C", ProductCode = "PRD003", TotalSold = 98, Revenue = 49000m },
                    new TopSellingProduct { ProductName = "Ürün D", ProductCode = "PRD004", TotalSold = 87, Revenue = 43500m },
                    new TopSellingProduct { ProductName = "Ürün E", ProductCode = "PRD005", TotalSold = 65, Revenue = 32500m }
                };

                // Son siparişler
                ViewBag.RecentOrders = new List<Order>
                {
                    new Order { OrderCode = "ORD-1234", CustomerName = "Ahmet Yılmaz", OrderDate = DateTime.Now.AddHours(-2).ToString(), OrderTotalPrice = "1250.00" },
                    new Order { OrderCode = "ORD-1235", CustomerName = "Mehmet Kaya", OrderDate = DateTime.Now.AddHours(-5).ToString(), OrderTotalPrice = "890.00" },
                    new Order { OrderCode = "ORD-1236", CustomerName = "Ayşe Demir", OrderDate = DateTime.Now.AddHours(-8).ToString(), OrderTotalPrice = "2100.00" },
                    new Order { OrderCode = "ORD-1237", CustomerName = "Fatma Şahin", OrderDate = DateTime.Now.AddDays(-1).ToString(), OrderTotalPrice = "450.00" },
                    new Order { OrderCode = "ORD-1238", CustomerName = "Ali Çelik", OrderDate = DateTime.Now.AddDays(-1).ToString(), OrderTotalPrice = "1800.00" }
                };

                // Kritik stok ürünleri
                ViewBag.LowStockProducts = new List<Product>
                {
                    new Product { ProductCode = "PRD001", ProductName = "Ürün A", Stock = "5" },
                    new Product { ProductCode = "PRD002", ProductName = "Ürün B", Stock = "3" },
                    new Product { ProductCode = "PRD003", ProductName = "Ürün C", Stock = "8" },
                    new Product { ProductCode = "PRD004", ProductName = "Ürün D", Stock = "2" },
                    new Product { ProductCode = "PRD005", ProductName = "Ürün E", Stock = "6" },
                    new Product { ProductCode = "PRD006", ProductName = "Ürün F", Stock = "4" },
                    new Product { ProductCode = "PRD007", ProductName = "Ürün G", Stock = "7" },
                    new Product { ProductCode = "PRD008", ProductName = "Ürün H", Stock = "1" },
                    new Product { ProductCode = "PRD009", ProductName = "Ürün I", Stock = "9" },
                    new Product { ProductCode = "PRD010", ProductName = "Ürün J", Stock = "3" }
                };

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard yüklenirken hata oluştu");
                ViewBag.Error = "Dashboard yüklenirken bir hata oluştu: " + ex.Message;
                return View();
            }
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("AuthToken");
            return RedirectToAction("Login");
        }
    }
}
