namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// Model dùng ?? ch?a thông tin chi ti?t v? l?i h? th?ng phát sinh trong quá trình th?c thi Request.
    /// Giúp hi?n th? thông báo l?i thân thi?n cho ng??i dùng thay vì các dòng code k? thu?t.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Mã ??nh danh duy nh?t c?a yêu c?u (Request ID) gây ra l?i.
        /// Th??ng ???c l?y t? Activity.Current.Id ho?c HttpContext.TraceIdentifier.
        /// Dùng ?? ??i chi?u v?i Log h? th?ng khi c?n g? l?i (Debug).
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Tr?ng thái xác ??nh vi?c có hi?n th? mã Request ID lên giao di?n ng??i dùng hay không.
        /// Tr? v? <c>true</c> n?u <see cref="RequestId"/> không r?ng.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}