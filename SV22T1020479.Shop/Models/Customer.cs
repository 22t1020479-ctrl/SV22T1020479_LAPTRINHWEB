using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// Model đại diện cho thông tin khách hàng trong hệ thống.
    /// Chứa thông tin cá nhân, tài khoản đăng nhập và trạng thái hoạt động.
    /// </summary>
    [Table("Customers")]
    public class Customer
    {
        /// <summary>
        /// Mã định danh duy nhất của khách hàng (Khóa chính).
        /// </summary>
        [Key]
        public int CustomerID { get; set; }

        /// <summary>
        /// Tên đầy đủ của khách hàng.
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        public string CustomerName { get; set; } = "";

        /// <summary>
        /// Tên liên hệ (Tên đại diện hoặc biệt danh).
        /// </summary>
        public string? ContactName { get; set; }

        /// <summary>
        /// Địa chỉ Email dùng để đăng nhập và liên lạc.
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ")]
        public string Email { get; set; } = "";

        /// <summary>
        /// Số điện thoại liên lạc.
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Mật khẩu đăng nhập (Nên được mã hóa trước khi lưu vào Database).
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        public string Password { get; set; } = "";

        /// <summary>
        /// Địa chỉ chi tiết của khách hàng.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Tỉnh/Thành phố cư trú.
        /// </summary>
        public string? Province { get; set; }

        /// <summary>
        /// Trạng thái tài khoản (True: Đã bị khóa, False: Đang hoạt động).
        /// </summary>
        public bool IsLocked { get; set; } = false;
    }
}