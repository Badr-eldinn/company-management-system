using CompanyManagement.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

builder.Services.AddDatabase(cfg);          // data tier
builder.Services.AddJwtAuthentication(cfg); // /api auth
builder.Services.AddBusinessServices();     // business tier
builder.Services.AddControllersWithViews(); // presentation tier

var app = builder.Build();
await app.SeedDatabaseAsync();

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
