using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Application.Services;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register In-Memory Caching
builder.Services.AddMemoryCache();

// Register ApplicationDbContext with a placeholder connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
                         ?? "Server=(localdb)\\mssqllocaldb;Database=SpeedyPhoneFixDB;Trusted_Connection=True;MultipleActiveResultSets=true"));

// Register Application Services (Dependency Injection)
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IImageService, SPEEDYPHONEFIX.v2.Infrastructure.Services.LocalImageService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Register the Custom 301 Redirect Middleware early in the pipeline to catch legacy URLs immediately
app.UseMiddleware<SPEEDYPHONEFIX.v2.Infrastructure.Middlewares.RedirectMiddleware>();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
