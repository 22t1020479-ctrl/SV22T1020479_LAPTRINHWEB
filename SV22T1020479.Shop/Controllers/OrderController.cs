using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020479.Shop.Data;
using SV22T1020479.Shop.Extensions;
using SV22T1020479.Shop.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace SV22T1020479.Shop.Controllers
{
    /// <summary>
    /// Controller quản lý quy trình đặt hàng, lưu trữ hóa đơn và xem lịch sử đơn hàng của khách hàng.
    /// Yêu cầu người dùng phải đăng nhập ([Authorize]).
    /// </summary>
    [Authorize]
    [Route("Order")]
    public class OrderController : Controller
    {
        private readonly ShopDbContext _context;
        private const string CART_KEY = "Cart";

        /// <summary>
        /// Khởi tạo OrderController với Database Context.
        /// </summary>
        /// <param name="context">Context kết nối cơ sở dữ liệu.</param>
        public OrderController(ShopDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Hiển thị trang xác nhận thanh toán và thông tin giao hàng.
        /// Kiểm tra nếu giỏ hàng trống sẽ chuyển hướng về trang giỏ hàng.
        /// </summary>
        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");

            return View("~/Views/Cart/Checkout.cshtml", cart);
        }

        /// <summary>
        /// Xử lý nghiệp vụ lưu đơn hàng vào cơ sở dữ liệu.
        /// Thực hiện gộp các sản phẩm trùng mã để tránh lỗi khóa chính và lưu thông tin giao hàng.
        /// </summary>
        /// <param name="customerName">Tên người nhận hàng.</param>
        /// <param name="address">Địa chỉ giao hàng.</param>
        /// <param name="phone">Số điện thoại liên lạc.</param>
        /// <param name="note">Ghi chú từ khách hàng.</param>
        [HttpPost("PlaceOrder")]
        public IActionResult PlaceOrder(string customerName, string address, string phone, string note)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (cart.Count == 0) return RedirectToAction("Index", "Product");

            // 1. Lấy ID khách hàng từ thông tin định danh (Claim) của tài khoản đang đăng nhập
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
            {
                // Backup: Lấy ID khách hàng đầu tiên nếu hệ thống Claim chưa được cấu hình đầy đủ (phục vụ testing)
                var firstCustomer = _context.Customers.FirstOrDefault();
                userId = firstCustomer?.CustomerID ?? 0;
            }

            // 2. Tạo bản ghi Order (Bảng cha)
            var order = new Order
            {
                CustomerID = userId,
                OrderTime = DateTime.Now,
                DeliveryName = customerName,
                DeliveryAddress = address,
                DeliveryPhone = phone,
                Status = 1, // Mặc định trạng thái 1: Chờ xác nhận
                Note = note
            };

            try
            {
                _context.Orders.Add(order);
                _context.SaveChanges(); // Lưu để phát sinh OrderID tự tăng

                // 3. XỬ LÝ LỖI TRÙNG KHÓA: Gộp các item trùng ProductID trong giỏ hàng thành các dòng chi tiết
                // Đồng thời gộp chuỗi các thuộc tính (Đường, đá, topping) để không làm mất thông tin lựa chọn
                var details = cart.GroupBy(i => i.ProductID)
                                  .Select(group => new OrderDetail
                                  {
                                      OrderID = order.OrderID,
                                      ProductID = group.Key,
                                      Quantity = group.Sum(x => x.Quantity),
                                      SalePrice = group.First().Price,
                                      Attributes = string.Join(" | ", group.Select(x => x.Attributes).Distinct())
                                  }).ToList();

                _context.OrderDetails.AddRange(details);
                _context.SaveChanges();

                // 4. Dọn dẹp giỏ hàng trong Session sau khi đặt hàng thành công
                HttpContext.Session.Remove(CART_KEY);
                return RedirectToAction("History");
            }
            catch (Exception ex)
            {
                return Content("Lỗi hệ thống khi lưu đơn hàng: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        /// <summary>
        /// Hiển thị danh sách lịch sử các đơn hàng mà khách hàng đã đặt.
        /// </summary>
        [HttpGet("History")]
        public IActionResult History()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString))
            {
                var firstCustomer = _context.Customers.FirstOrDefault();
                userIdString = firstCustomer?.CustomerID.ToString();
            }

            int.TryParse(userIdString, out int userId);

            var orders = _context.Orders
                                 .Where(o => o.CustomerID == userId)
                                 .Include(o => o.OrderDetails)
                                 .OrderByDescending(o => o.OrderTime)
                                 .ToList();

            return View("~/Views/Order/History.cshtml", orders);
        }

        /// <summary>
        /// Xem chi tiết cụ thể của một đơn hàng bao gồm danh sách món ăn, giá và trạng thái giao hàng.
        /// </summary>
        /// <param name="id">Mã đơn hàng (OrderID).</param>
        [HttpGet("Details/{id}")]
        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.OrderID == id);

            if (order == null) return NotFound();

            return View(order);
        }
    }
}