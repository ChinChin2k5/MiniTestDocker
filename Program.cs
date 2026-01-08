using Microsoft.EntityFrameworkCore;
using MiniTestDocker.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// --- LOGIC CHỌN DB THÔNG MINH ---
// Nếu có biến môi trường "USE_SQL_SERVER" (trên Codespaces ta sẽ set cái này)
var useSqlServer = Environment.GetEnvironmentVariable("USE_SQL_SERVER") == "true";

if (useSqlServer)
{
    // Cấu hình cho Codespaces (SQL Server Docker)
    var sqlConn = builder.Configuration.GetConnectionString("SqlServerConnection");
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(sqlConn));
    Console.WriteLine("--> DANG DUNG SQL SERVER (DOCKER)");
}
else
{
    // Cấu hình mặc định cho máy Mac (SQLite)
    var sqliteConn = builder.Configuration.GetConnectionString("SqliteConnection");
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(sqliteConn));
    Console.WriteLine("--> DANG DUNG SQLITE (LOCAL)");
}
// ---------------------------------

var app = builder.Build();

// Tự động tạo DB nếu chưa có (Migration ngay khi chạy)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // db.Database.Migrate(); // Tạm thời comment dòng này để tránh lỗi nếu chưa tạo migration
    // Em sẽ chạy lệnh update-database bằng tay cho an toàn
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
