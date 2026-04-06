using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// Model đại diện cho thông tin đơn hàng (Bảng Orders).
    /// Lưu trữ thông tin tổng quát về khách hàng, thời gian, trạng thái và địa chỉ giao hàng.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Mã định danh duy nhất của đơn hàng (Khóa chính).
        /// </summary>
        [Key]
        public int OrderID { get; set; }

        /// <summary>
        /// Mã khách hàng đặt hàng (Khóa ngoại liên kết với bảng Customers).
        /// </summary>
        public int? CustomerID { get; set; }

        /// <summary>
        /// Thời điểm khách hàng nhấn nút xác nhận đặt hàng thành công.
        /// </summary>
        public DateTime? OrderTime { get; set; }

        /// <summary>
        /// Trạng thái đơn hàng (Ví dụ: 1: Chờ xác nhận, 2: Đang giao, 3: Đã hoàn thành, -1: Đã hủy).
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// Địa chỉ cụ thể nơi nhận hàng (Số nhà, tên đường...).
        /// </summary>
        public string? DeliveryAddress { get; set; }

        /// <summary>
        /// Tỉnh/Thành phố giao hàng.
        /// </summary>
        public string? DeliveryProvince { get; set; }

        /// <summary>
        /// Thời điểm đơn hàng được giao thành công hoặc kết thúc xử lý.
        /// </summary>
        public DateTime? FinishedTime { get; set; }

        /// <summary>
        /// Tên người nhận hàng (Mặc định thường là tên khách hàng).
        /// </summary>
        public string? DeliveryName { get; set; }

        /// <summary>
        /// Số điện thoại liên lạc khi giao hàng.
        /// </summary>
        public string? DeliveryPhone { get; set; }

        /// <summary>
        /// Ghi chú đặc biệt từ khách hàng (Ví dụ: "Giao trước 5h", "Cổng sau nhà", v.v.).
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Danh sách các món hàng chi tiết thuộc đơn hàng này.
        /// Quan hệ 1-N (Một đơn hàng có nhiều dòng sản phẩm chi tiết).
        /// Sử dụng <see cref="virtual"/> để hỗ trợ Lazy Loading và <see cref="ICollection{T}"/> để quản lý tập hợp.
        /// </summary>
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}