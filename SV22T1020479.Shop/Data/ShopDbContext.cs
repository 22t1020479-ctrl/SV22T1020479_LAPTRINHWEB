using Microsoft.EntityFrameworkCore;
using SV22T1020479.Shop.Models;

namespace SV22T1020479.Shop.Data
{
    public class ShopDbContext : DbContext
    {
        public ShopDbContext(DbContextOptions<ShopDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // THÊM DÒNG NÀY ĐỂ HẾT LỖI TÌM KIẾM THEO LOẠI HÀNG
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình khóa chính phức hợp cho chi tiết đơn hàng
            modelBuilder.Entity<OrderDetail>()
                .HasKey(x => new { x.OrderID, x.ProductID });

            // Đảm bảo mapping đúng tên bảng nếu DB dùng số nhiều/số ít
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<Product>().ToTable("Products");
        }
    }
}