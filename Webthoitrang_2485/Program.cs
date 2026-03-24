using Microsoft.EntityFrameworkCore;
using Webthoitrang_2485.Models;
using Webthoitrang_2485.Repositories;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//ADD tuần 4 
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
.AddDefaultTokenProviders()
.AddDefaultUI()
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();
//
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});
// Thêm 2 dòng này để cấu hình Session lưu giỏ hàng
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Giỏ hàng tồn tại 30 phút
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
var app = builder.Build();
// --- ĐOẠN CODE TỰ ĐỘNG TẠO TÀI KHOẢN ADMIN ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Lưu ý: Nếu ở đây báo lỗi đỏ chữ ApplicationUser, bạn hãy đổi nó thành IdentityUser nhé
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    // 1. Tạo quyền "Admin" trong Database nếu chưa có
    string roleName = "Admin";
    // (Nếu file SD.cs của bạn có SD.Role_Admin, bạn có thể thay "Admin" bằng SD.Role_Admin)
    if (!await roleManager.RoleExistsAsync(roleName))
    {
        await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    // 2. Tạo một tài khoản Admin mặc định
    var adminEmail = "admin@gunpla.com"; // Email để đăng nhập
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Admin Gunpla Store"
        };

        // Tạo tài khoản với mật khẩu (Mật khẩu phải có chữ hoa, số và ký tự đặc biệt)
        var result = await userManager.CreateAsync(adminUser, "Admin@123!");

        if (result.Succeeded)
        {
            // Cấp quyền Admin cho tài khoản vừa tạo
            await userManager.AddToRoleAsync(adminUser, roleName);
        }
    }
}
// ---------------------------------------------
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
