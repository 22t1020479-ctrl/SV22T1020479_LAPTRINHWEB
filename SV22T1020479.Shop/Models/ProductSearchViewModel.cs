namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// ViewModel dùng cho trang tìm kiếm và liệt kê sản phẩm.
    /// Chứa danh sách kết quả, danh mục để lọc và các tiêu chí tìm kiếm người dùng nhập vào.
    /// </summary>
    public class ProductSearchViewModel
    {
        /// <summary>
        /// Danh sách các sản phẩm kết quả sau khi tìm kiếm hoặc lọc.
        /// </summary>
        public List<Product> Products { get; set; } = new List<Product>();

        /// <summary>
        /// Danh sách tất cả các loại hàng để hiển thị lên menu lọc (Dropdown hoặc Sidebar).
        /// </summary>
        public List<Category> Categories { get; set; } = new List<Category>();

        /// <summary>
        /// Mã loại hàng đang được chọn để lọc (null nếu chọn "Tất cả").
        /// </summary>
        public int? CategoryID { get; set; }

        /// <summary>
        /// Từ khóa tìm kiếm mà người dùng nhập vào ô Search.
        /// </summary>
        public string SearchValue { get; set; } = "";

        /// <summary>
        /// Mức giá thấp nhất trong khoảng giá cần lọc.
        /// </summary>
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Mức giá cao nhất trong khoảng giá cần lọc.
        /// </summary>
        public decimal? MaxPrice { get; set; }
    }
}