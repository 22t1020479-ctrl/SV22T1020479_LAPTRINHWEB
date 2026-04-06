using Microsoft.AspNetCore.Mvc;
using SV22T1020479.Shop.Models;
using SV22T1020479.Shop.Data;
using System.Linq;

namespace SV22T1020479.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý các hoạt động liên quan đến sản phẩm như: 
    /// Xem danh sách, tìm kiếm, lọc theo giá và xem chi tiết sản phẩm.
    /// </summary>
    public class ProductController : Controller
    {
        private readonly ShopDbContext _context;

        /// <summary>
        /// Khởi tạo ProductController với Database Context.
        /// </summary>
        /// <param name="context">Context kết nối cơ sở dữ liệu Shop.</param>
        public ProductController(ShopDbContext context) => _context = context;

        /// <summary>
        /// Hiển thị danh sách các sản phẩm đang có chương trình khuyến mãi.
        /// Hiện tại đang lấy mặc định 4 sản phẩm đầu tiên để hiển thị.
        /// </summary>
        /// <returns>View chứa danh sách sản phẩm khuyến mãi.</returns>
        [HttpGet("Product/Promotion")]
        public IActionResult Promotion()
        {
            var promoProducts = _context.Products.Take(4).ToList();
            return View(promoProducts);
        }

        /// <summary>
        /// Hiển thị danh sách sản phẩm kèm theo bộ lọc tìm kiếm đa năng.
        /// Hỗ trợ lọc đồng thời theo loại, tên sản phẩm và khoảng giá.
        /// </summary>
        /// <param name="categoryId">Mã danh mục sản phẩm (null nếu chọn tất cả).</param>
        /// <param name="searchValue">Từ khóa cần tìm kiếm theo tên.</param>
        /// <param name="minPrice">Mức giá thấp nhất.</param>
        /// <param name="maxPrice">Mức giá cao nhất.</param>
        /// <returns>View kèm theo ProductSearchViewModel.</returns>
        public IActionResult Index(int? categoryId, string searchValue = "", decimal? minPrice = null, decimal? maxPrice = null)
        {
            var query = _context.Products.AsQueryable();

            // Lọc theo danh mục nếu có chọn
            if (categoryId.HasValue && categoryId > 0)
                query = query.Where(p => p.CategoryID == categoryId);

            // Tìm kiếm theo tên sản phẩm (không phân biệt hoa thường trong DB)
            if (!string.IsNullOrEmpty(searchValue))
                query = query.Where(p => p.ProductName.Contains(searchValue));

            // Lọc theo khoảng giá người dùng mong muốn
            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            var model = new ProductSearchViewModel
            {
                Products = query.ToList(),
                Categories = _context.Categories.ToList(),
                CategoryID = categoryId ?? 0,
                SearchValue = searchValue,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            return View(model);
        }

        /// <summary>
        /// Hiển thị trang chi tiết của một sản phẩm cụ thể.
        /// Đồng thời lấy danh sách Topping (CategoryID = 8) để phục vụ việc tùy biến món ăn.
        /// </summary>
        /// <param name="id">Mã định danh sản phẩm (ProductID).</param>
        /// <returns>View trang chi tiết sản phẩm.</returns>
        public IActionResult Details(int id)
        {
            // 1. Tìm sản phẩm theo ID, nếu không thấy quay về trang danh sách
            var product = _context.Products.FirstOrDefault(p => p.ProductID == id);
            if (product == null) return RedirectToAction("Index");

            // 2. Lấy danh sách Topping (Mặc định ID = 8 trong database của bạn)
            // Giúp người dùng chọn thêm các món đi kèm ngay tại trang chi tiết.
            ViewBag.ToppingList = _context.Products
                                          .Where(p => p.CategoryID == 8)
                                          .ToList();

            // 3. Lấy tên danh mục để hiển thị thông tin phân loại cho đẹp
            ViewBag.CategoryName = _context.Categories
                                           .FirstOrDefault(c => c.CategoryID == product.CategoryID)?.CategoryName;

            return View(product);
        }
    }
}