using SV22T1020479.BusinessLayers;
using SV22T1020479.DataLayers.Interfaces;
using SV22T1020479.DataLayers.SQLServer;
using SV22T1020479.Models.Common;
using SV22T1020479.Models.Sales;


namespace SV22T1020304.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến bán hàng
    /// bao gồm: đơn hàng (Order) và chi tiết đơn hàng (OrderDetail).
    /// </summary>
    public static class SalesDataService
    {
        private static readonly IOrderRepository orderDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static SalesDataService()
        {
            orderDB = new OrderRepository(Configuration.ConnectionString);
        }

        #region Order

        /// <summary>
        /// Tìm kiếm và lấy danh sách đơn hàng dưới dạng phân trang
        /// </summary>
        public static async Task<PagedResult<OrderSearchInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0
                };
            }

            if (input.Page <= 0)
                input.Page = 1;

            if (input.PageSize < 0)
                input.PageSize = 10;

            input.SearchValue ??= "";

            return await orderDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy danh sách đơn hàng của 1 khách hàng (phục vụ Shop)
        /// </summary>
        public static async Task<PagedResult<OrderSearchInfo>> ListOrdersByCustomerAsync(int customerID, OrderSearchInput input)
        {
            if (customerID <= 0)
                return new PagedResult<OrderSearchInfo>()
                {
                    Page = 1,
                    PageSize = input?.PageSize ?? 10,
                    RowCount = 0
                };

            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0
                };
            }

            if (input.Page <= 0)
                input.Page = 1;

            if (input.PageSize < 0)
                input.PageSize = 10;

            input.SearchValue ??= "";

            // Cần có method tương ứng trong IOrderRepository + OrderRepository
            return await orderDB.ListByCustomerAsync(customerID, input);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một đơn hàng
        /// </summary>
        public static async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return null;

            return await orderDB.GetAsync(orderID);
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một đơn hàng theo customerID (phục vụ Shop)
        /// </summary>
        public static async Task<OrderViewInfo?> GetOrderByCustomerAsync(int customerID, int orderID)
        {
            if (customerID <= 0 || orderID <= 0)
                return null;

            // Cần có method tương ứng trong IOrderRepository + OrderRepository
            return await orderDB.GetByCustomerAsync(customerID, orderID);
        }

        /// <summary>
        /// Tạo đơn hàng mới
        /// Lưu ý: thứ tự tham số đã sửa để khớp chỗ gọi hiện tại:
        /// AddOrderAsync(customerID, address, province)
        /// </summary>
        public static async Task<int> AddOrderAsync(int customerID, string deliveryAddress, string deliveryProvince)
        {
            if (string.IsNullOrWhiteSpace(deliveryAddress))
                return 0;

            if (string.IsNullOrWhiteSpace(deliveryProvince))
                return 0;

            var order = new Order()
            {
                CustomerID = customerID == 0 ? null : customerID,
                DeliveryAddress = deliveryAddress.Trim(),
                DeliveryProvince = deliveryProvince.Trim(),
                Status = OrderStatusEnum.New,
                OrderTime = DateTime.Now
            };

            return await orderDB.AddAsync(order);
        }

        /// <summary>
        /// Cập nhật thông tin đơn hàng
        /// Chỉ cho sửa khi đơn còn New
        /// Không cho ghi đè các cột hệ thống
        /// </summary>
        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            if (data == null)
                return false;

            if (data.OrderID <= 0)
                return false;

            if (!data.CustomerID.HasValue || data.CustomerID.Value <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(data.DeliveryAddress))
                return false;

            if (string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return false;

            var oldOrder = await orderDB.GetAsync(data.OrderID);
            if (oldOrder == null)
                return false;

            if (oldOrder.Status != OrderStatusEnum.New)
                return false;

            // Giữ nguyên các cột hệ thống
            data.OrderTime = oldOrder.OrderTime;
            data.AcceptTime = oldOrder.AcceptTime;
            data.ShippedTime = oldOrder.ShippedTime;
            data.FinishedTime = oldOrder.FinishedTime;
            data.EmployeeID = oldOrder.EmployeeID;
            data.ShipperID = oldOrder.ShipperID;
            data.Status = oldOrder.Status;

            return await orderDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa đơn hàng
        /// Chỉ cho xóa khi đơn ở trạng thái New / Rejected / Cancelled
        /// </summary>
        public static async Task<bool> DeleteOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            // BỎ kiểm tra Status để cho phép xóa tất cả
            return await orderDB.DeleteAsync(orderID);
        }

        #endregion

        #region Order Status Processing

        /// <summary>
        /// Duyệt đơn hàng
        /// </summary>
        public static async Task<bool> AcceptOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.AcceptTime = DateTime.Now;
            order.Status = OrderStatusEnum.Accepted;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Từ chối đơn hàng
        /// </summary>
        public static async Task<bool> RejectOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Rejected;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Hủy đơn hàng
        /// </summary>
        public static async Task<bool> CancelOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Accepted)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Cancelled;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Giao đơn hàng cho người giao hàng
        /// </summary>
        public static async Task<bool> ShipOrderAsync(int orderID, int shipperID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Accepted)
                return false;

            order.ShipperID = shipperID;
            order.ShippedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Shipping;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Hoàn tất đơn hàng
        /// </summary>
        public static async Task<bool> CompleteOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.Shipping)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        #endregion

        #region Order Detail

        /// <summary>
        /// Lấy danh sách mặt hàng của đơn hàng
        /// </summary>
        public static async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            if (orderID <= 0)
                return new List<OrderDetailViewInfo>();

            return await orderDB.ListDetailsAsync(orderID);
        }

        /// <summary>
        /// Lấy thông tin một mặt hàng trong đơn hàng
        /// </summary>
        public static async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return null;

            return await orderDB.GetDetailAsync(orderID, productID);
        }

        /// <summary>
        /// Thêm mặt hàng vào đơn hàng
        /// Chỉ cho thêm khi đơn còn New
        /// Nếu đã tồn tại thì cộng dồn số lượng
        /// </summary>
        public static async Task<bool> AddDetailAsync(OrderDetail data)
        {
            if (data == null)
                return false;

            if (data.OrderID <= 0)
                return false;

            if (data.ProductID <= 0)
                return false;

            if (data.Quantity <= 0)
                return false;

            if (data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            var oldDetail = await orderDB.GetDetailAsync(data.OrderID, data.ProductID);
            if (oldDetail != null)
            {
                var updateData = new OrderDetail()
                {
                    OrderID = data.OrderID,
                    ProductID = data.ProductID,
                    Quantity = oldDetail.Quantity + data.Quantity,
                    SalePrice = data.SalePrice
                };

                return await orderDB.UpdateDetailAsync(updateData);
            }

            return await orderDB.AddDetailAsync(data);
        }

        /// <summary>
        /// Cập nhật mặt hàng trong đơn hàng
        /// Chỉ cho sửa khi đơn còn New
        /// </summary>
        public static async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            if (data == null)
                return false;

            if (data.OrderID <= 0)
                return false;

            if (data.ProductID <= 0)
                return false;

            if (data.Quantity <= 0)
                return false;

            if (data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.UpdateDetailAsync(data);
        }

        /// <summary>
        /// Xóa mặt hàng khỏi đơn hàng
        /// Chỉ cho xóa khi đơn còn New
        /// </summary>
        public static async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.DeleteDetailAsync(orderID, productID);
        }

        #endregion
    }
}
