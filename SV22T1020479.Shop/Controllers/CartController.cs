using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SV22T1020479.Shop.Data;
using SV22T1020479.Shop.Extensions;
using SV22T1020479.Shop.Models;

namespace SV22T1020479.Shop.Controllers
{
    /// <summary>
    /// Controller điều khiển các hoạt động của giỏ hàng (Shopping Cart).
    /// Quản lý việc thêm, sửa, xóa và cập nhật số lượng sản phẩm dựa trên Session.
    /// </summary>
    [Route("Cart")]
    public class CartController : Controller
    {
        private const string CART_KEY = "Cart";
        private readonly ShopDbContext _context;

        /// <summary>
        /// Khởi tạo CartController với kết nối cơ sở dữ liệu.
        /// </summary>
        /// <param name="context">Database Context của hệ thống.</param>
        public CartController(ShopDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Hiển thị danh sách các món hàng hiện có trong giỏ hàng.
        /// </summary>
        /// <returns>View chứa danh sách CartItem.</returns>
        [Route("Index")]
        [Route("")]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            return View("~/Views/Cart/Index.cshtml", cart);
        }

        /// <summary>
        /// Xử lý thêm sản phẩm vào giỏ hàng hoặc cập nhật thông tin món ăn từ trang chỉnh sửa.
        /// Tính toán lại giá dựa trên số lượng Topping và tạo chuỗi Attributes định danh.
        /// </summary>
        /// <param name="id">Mã sản phẩm.</param>
        /// <param name="quantity">Số lượng đặt.</param>
        /// <param name="sugar">Mức đường đã chọn.</param>
        /// <param name="ice">Mức đá đã chọn.</param>
        /// <param name="tea">Mức trà đã chọn.</param>
        /// <param name="toppings">Mảng danh sách các loại Topping đã chọn.</param>
        /// <param name="oldAttributes">Chuỗi thuộc tính cũ (Dùng khi cập nhật lại món từ giỏ hàng).</param>
        [HttpPost("AddToCart")]
        public IActionResult AddToCart(int id, int quantity, string sugar, string ice, string tea, string[] toppings, string oldAttributes = null)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

            // Nếu đang cập nhật (Edit), xóa món cũ đi để thêm món mới với thuộc tính mới
            if (!string.IsNullOrEmpty(oldAttributes))
            {
                cart.RemoveAll(x => x.ProductID == id && x.Attributes == oldAttributes);
            }

            decimal toppingTotalPrice = 0;
            string toppingNames = "Không";
            if (toppings != null && toppings.Length > 0)
            {
                toppingTotalPrice = toppings.Length * 5000; // Mỗi loại topping cộng thêm 5.000đ
                toppingNames = string.Join(", ", toppings);
            }

            // Tạo chuỗi định danh duy nhất cho cấu hình món này
            string attributes = $"Đường: {sugar}, Đá: {ice}, Trà: {tea}, Topping: {toppingNames}";

            var cartItem = cart.FirstOrDefault(c => c.ProductID == id && c.Attributes == attributes);

            if (cartItem == null)
            {
                cart.Add(new CartItem
                {
                    ProductID = id,
                    ProductName = product.ProductName,
                    Photo = product.Photo,
                    Price = ((decimal?)product.Price ?? 0m) + toppingTotalPrice,
                    Quantity = quantity,
                    Attributes = attributes,
                    Sugar = sugar,
                    Ice = ice,
                    Tea = tea,
                    Toppings = toppingNames
                });
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Cập nhật nhanh số lượng sản phẩm (Tăng/Giảm) từ giao diện giỏ hàng bằng AJAX.
        /// </summary>
        /// <param name="id">Mã sản phẩm.</param>
        /// <param name="attributes">Chuỗi thuộc tính định danh của dòng hàng.</param>
        /// <param name="change">Giá trị thay đổi (1 hoặc -1).</param>
        /// <returns>Dữ liệu JSON chứa trạng thái và tổng tiền mới.</returns>
        [HttpPost("UpdateQuantity")]
        public IActionResult UpdateQuantity(int id, string attributes, int change)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY);
            if (cart == null) return Json(new { success = false });

            var item = cart.FirstOrDefault(x => x.ProductID == id && x.Attributes == attributes);
            if (item != null)
            {
                item.Quantity += change;
                if (item.Quantity <= 0) cart.Remove(item);

                HttpContext.Session.SetObject(CART_KEY, cart);

                decimal newTotal = cart.Sum(x => x.TotalPrice);
                return Json(new
                {
                    success = true,
                    itemQuantity = item.Quantity,
                    itemTotal = item.TotalPrice.ToString("N0"),
                    cartTotal = newTotal.ToString("N0"),
                    isEmpty = cart.Count == 0
                });
            }
            return Json(new { success = false, msg = "Không tìm thấy món" });
        }

        /// <summary>
        /// Xóa hoàn toàn một món cụ thể khỏi giỏ hàng.
        /// </summary>
        /// <param name="id">Mã sản phẩm.</param>
        /// <param name="attributes">Chuỗi thuộc tính để định danh dòng cần xóa.</param>
        [Route("Remove")]
        public IActionResult Remove(int id, string attributes)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            cart.RemoveAll(p => p.ProductID == id && p.Attributes == attributes);
            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa sạch tất cả các món trong giỏ hàng hiện tại.
        /// </summary>
        [Route("Clear")]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CART_KEY);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Chuyển người dùng quay lại trang chi tiết sản phẩm để chỉnh sửa lại các lựa chọn (Đường/Đá/Topping).
        /// </summary>
        /// <param name="id">Mã sản phẩm cần sửa.</param>
        /// <param name="attributes">Cấu hình thuộc tính hiện tại của món.</param>
        [Route("Edit")]
        public IActionResult Edit(int id, string attributes)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>(CART_KEY);
            var item = cart?.FirstOrDefault(x => x.ProductID == id && x.Attributes == attributes);

            if (item == null) return RedirectToAction("Index");

            var product = _context.Products.Find(id);

            ViewBag.IsEdit = true;
            ViewBag.OldAttributes = attributes;
            ViewBag.CurrentItem = item;

            return View("~/Views/Product/Details.cshtml", product);
        }
    }
}