using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SV22T1020479.Shop.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. C?u hình K?t n?i SQL Server
builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. ??ng ký d?ch v? Authentication dùng Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "SV22T1020479.Auth";
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

// 3. ??ng ký d?ch v? Session (B?t bu?c ?? làm Gi? hàng)
builder.Services.AddHttpContextAccessor(); // Giúp truy c?p Session t? các l?p khác n?u c?n
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Gi? hàng t?n t?i 30 phút n?u không thao tác
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Thêm d?ch v? Controller và View
builder.Services.AddControllersWithViews();

var app = builder.Build();

// C?u hình Pipeline x? lý HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 4. TH? T? MIDDLEWARE (R?t quan tr?ng)
app.UseSession();        // Kích ho?t Session TR??C Authentication
app.UseAuthentication(); // Xác th?c danh tính
app.UseAuthorization();  // Phân quy?n truy c?p

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();