using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// Model đại diện cho thông tin sản phẩm (Bảng Products).
    /// Chứa thông tin cơ bản, giá bán và các thuộc tính chi tiết phục vụ hiển thị trên trang bán hàng.
    /// </summary>
    [Table("Products")]
    public class Product
    {
        /// <summary>
        /// Mã định danh duy nhất của sản phẩm (Khóa chính).
        /// </summary>
        [Key]
        public int ProductID { get; set; }

        /// <summary>
        /// Tên sản phẩm (Ví dụ: "Trà sữa Ô Long Phê La").
        /// </summary>
        public string ProductName { get; set; } = "";

        /// <summary>
        /// Mô tả chi tiết hoặc giới thiệu về hương vị sản phẩm.
        /// </summary>
        public string? ProductDescription { get; set; }

        /// <summary>
        /// Giá bán niêm yết của sản phẩm.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Tên file ảnh sản phẩm lưu trong thư mục wwwroot/images/products.
        /// </summary>
        public string? Photo { get; set; }

        /// <summary>
        /// Mã loại sản phẩm (Khóa ngoại liên kết với bảng Categories).
        /// </summary>
        public int CategoryID { get; set; }

        /// <summary>
        /// Đơn vị tính của sản phẩm (Ví dụ: "Ly", "Chai", "Phần").
        /// </summary>
        public string? Unit { get; set; }

        // --- CÁC TRƯỜNG MỞ RỘNG PHỤC VỤ GIAO DIỆN CHI TIẾT ---

        /// <summary>
        /// Thành phần chính của sản phẩm (Dùng để hiển thị thông tin dinh dưỡng hoặc cảnh báo dị ứng).
        /// </summary>
        public string? Ingredients { get; set; }

        /// <summary>
        /// Hàm lượng calo có trong một đơn vị sản phẩm (Hiển thị Badge Kcal trên giao diện).
        /// </summary>
        public int? Calories { get; set; }

        /// <summary>
        /// Thời gian ước tính để hoàn thành món (Ví dụ: "5-7 phút").
        /// </summary>
        public string? PreparationTime { get; set; }
    }
}