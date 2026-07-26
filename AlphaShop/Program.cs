using AlphaShop.Application.Common.Interfaces;
using AlphaShop.Infrastructure;
using AlphaShop.Infrastructure.Contract.Repositories;
using AlphaShop.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//برای اینکه بتوانیم با استفاده از ده پن دن سی این جکشین به جای استفاده ی مستقیم از کتگوری ریپازیتوری در کنترولر از اینترفیس ان استفاده کنیم (در اینقسمت از یک روش جایگزین استفاده شده)ا
//builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

//این خط برای صدا زدن استارپ لایه ی انفرستراکچر نوشته شده   
builder.Services.AddInfrastructuerServices(builder.Configuration);
//این خط برای صدا زدن استارپ لایه ی اپلیکیشن نوشته شده
builder.Services.AddApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

//تعریف ایریا
app.MapAreaControllerRoute(
    name: "Areas",
    areaName: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

//تعریف ایریا 
//app.MapControllerRoute(
//    name: "areas",
//    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
    

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
