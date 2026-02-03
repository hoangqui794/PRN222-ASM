using EyewearShop.Repositories.NamTMH.DBContext;
using EyewearShop.Repositories.NamTMH;
using EyewearShop.Service.NamTMH;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<PRN222_EYEWEARSHOPContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        options.AccessDeniedPath = "/Forbidden";
    });
builder.Services.AddScoped<IOrderNamtmhService, OrderNamtmhService>();
builder.Services.AddScoped<IOrderItemNamtmhService, OrderItemNamtmhService>();
builder.Services.AddScoped<IOrderNamtmhRepository, OrderNamtmhRepository>();
builder.Services.AddScoped<IOrderItemNamtmhRepository, OrderItemNamtmhRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepositoryTemp>();
builder.Services.AddScoped<IProductService, ProductServiceTemp>();
builder.Services.AddScoped<UserAccountRepository>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages().RequireAuthorization();
app.Run();
