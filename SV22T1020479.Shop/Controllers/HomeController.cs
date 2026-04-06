using Microsoft.AspNetCore.Mvc;
using SV22T1020479.Shop.Models;
using SV22T1020479.Shop.Data;
using System.Diagnostics;

namespace SV22T1020479.Shop.Controllers
{
    /// <summary>
    /// Controller điều hướng chính của ứng dụng.
    /// Quản lý trang chủ, các trang thông tin chung và xử lý lỗi hệ thống.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ShopDbContext _context;

        /// <summary>
        /// Khởi tạo HomeController với Logger và Database Context.
        /// </summary>
        /// <param name="logger">Dịch vụ ghi log hệ thống.</param>
        /// <param name="context">Context kết nối cơ sở dữ liệu Shop.</param>
        public HomeController(ILogger<HomeController> logger, ShopDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Hiển thị trang chủ của hệ thống.
        /// Lấy danh sách 10 sản phẩm mới nhất dựa trên mã ID để giới thiệu cho người dùng.
        /// </summary>
        /// <returns>View trang chủ kèm danh sách sản phẩm mới.</returns>
        public IActionResult Index()
        {
            var products = _context.Products
                                   .OrderByDescending(p => p.ProductID)
                                   .Take(10)
                                   .ToList();

            return View(products);
        }

        /// <summary>
        /// Hiển thị trang Chính sách bảo mật (Privacy Policy) của cửa hàng.
        /// </summary>
        /// <returns>View trang chính sách.</returns>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Action xử lý và hiển thị thông báo lỗi tập trung cho toàn ứng dụng.
        /// Sử dụng <see cref="ErrorViewModel"/> để truyền mã định danh lỗi (Request ID).
        /// </summary>
        /// <remarks>
        /// Thuộc tính ResponseCache đảm bảo trang lỗi không bị lưu lại trong bộ nhớ đệm.
        /// </remarks>
        /// <returns>View báo lỗi kèm thông tin RequestId.</returns>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}