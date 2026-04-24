// Program.cs starts the application and sets up important services.

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Repositories;
using PrimeSoftSolutions.Repositories.Data;
using PrimeSoftSolutions.Repositories.Implementations;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services;
using PrimeSoftSolutions.Services.Implementations;
using PrimeSoftSolutions.Services.Interfaces;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Enables MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// Connects the app to SQL Server using the connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ISoftwarePackageRepository, SoftwarePackageRepository>();
builder.Services.AddScoped<ISoftwarePackageService, SoftwarePackageService>();

builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();
builder.Services.AddScoped<IUserAccountService, UserAccountService>();

builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddScoped<IShippingAddressRepository, ShippingAddressRepository>();
builder.Services.AddScoped<IShippingAddressService, ShippingAddressService>();

builder.Services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodService>();
builder.Services.AddScoped<IPaymentValidationService, PaymentValidationService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Handles errors in production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirects HTTP to HTTPS
app.UseHttpsRedirection();

// Allows images, CSS, and JS from wwwroot
app.UseStaticFiles();

// Enables routing
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Default route: Home → Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Starts the application
app.Run();