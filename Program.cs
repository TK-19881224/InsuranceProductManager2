using InsuranceProductManager2.Data;
using Microsoft.EntityFrameworkCore;
using InsuranceProductManager2.Services;

var builder = WebApplication.CreateBuilder(args);

// SQLite を使用
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=InsuranceProductManager2.db"));

// MVC を使えるように登録
builder.Services.AddControllersWithViews();

// 依存性注入にサービスを登録
builder.Services.AddScoped<IPremiumCalculator, PremiumCalculator>();
builder.Services.AddScoped<IFirePremiumCalculator, FirePremiumCalculator>();
builder.Services.AddScoped<IAutoPremiumCalculator, AutoPremiumCalculator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=LifeInsuranceMvc}/{action=AddCustomer}/{id?}");

app.Run();