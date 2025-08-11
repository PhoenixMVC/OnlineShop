using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Phoenix.Authorization;
using Phoenix.Common;
using Phoenix.Common.Helpers;
using Phoenix.Common.Utilities;
using Phoenix.Data;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.OnlineShop.Services;
using Phoenix.RouteAuthorization;
using Phoenix.Services.CartService;
using Phoenix.Services.ZarinPalService;
using Phoenix.WebFramework.IdentityConfiguration;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddIdentity<User, Role>()
                   .AddEntityFrameworkStores<ApplicationDbContext>()
                   .AddDefaultTokenProviders()
                   ;
var settings = builder.Configuration.GetSection("IdentitySettings").Get<IdentitySettings>();
builder.Services.AddCustomIdentityConfig(settings);

builder.Services.AddCustomAuthorizationConfig();

builder.Services.AddControllersWithViews(options =>
{

    options.ModelBinderProviders.Insert(
        0,
        new PersianDigitsModelBinderProvider()
    );
});

var repositoryAssembly = AppDomain.CurrentDomain.GetAssemblies()
                                  .First(a => a.FullName.Contains("Phoenix.Data"));

builder.Services.AddRepositories(repositoryAssembly);
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IVerificationService, VerificationService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.Configure<ZarinpalOptions>(builder.Configuration.GetSection("Zarinpal"));

//builder.Services.AddHttpClient<ZarinpalClient>();
builder.Services.AddHttpClient<ZarinpalClient>()
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
    });

builder.Services.AddScoped<IPaymentGateway, ZarinpalGateway>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.SeedData();
app.UseAuthorization();

app.MapControllerRoute(
    name: "Sitemap",
    pattern: "sitemap.xml",
    defaults: new { Controller = "SiteMap", action = "Index" });

app.MapControllerRoute(
    name: "GetRobotsText",
    pattern: "robots.txt",
    defaults: new { controller = "SiteMap", action = "RobotsText" });

app.MapAreaControllerRoute(
    "admin",
    "admin",
    "Admin/{controller=Home}/{action=Index}/{id?}"
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}");

app.Run();
