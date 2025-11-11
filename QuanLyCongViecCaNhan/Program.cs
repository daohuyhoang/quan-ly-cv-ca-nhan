
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyCongViecCaNhan.Data; 

var builder = WebApplication.CreateBuilder(args);

// 1. Lấy chuỗi kết nối từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// 2. Đăng ký ApplicationDbContext và cấu hình sử dụng SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString)); 

// 3. Thêm dịch vụ cho thông báo lỗi chi tiết khi phát triển CSDL (tùy chọn nhưng hữu ích)
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 4. Cấu hình ASP.NET Core Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false) 
    .AddEntityFrameworkStores<ApplicationDbContext>(); 
// 5. Đăng ký dịch vụ cho Razor Pages
builder.Services.AddRazorPages();


var app = builder.Build(); 

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint(); 
}
else
{
    app.UseExceptionHandler("/Error"); 
    app.UseHsts(); 
}

// app.UseHttpsRedirection(); 
app.UseStaticFiles(); 

app.UseRouting(); 

app.UseAuthentication(); 
app.UseAuthorization(); 

app.MapRazorPages(); 

app.Run(); 