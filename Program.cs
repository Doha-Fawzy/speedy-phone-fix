using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Application.Services;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container with Localization.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews()
    .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

// Register In-Memory Caching
builder.Services.AddMemoryCache();

// Register ApplicationDbContext with a placeholder connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
                         ?? "Server=(localdb)\\mssqllocaldb;Database=SpeedyPhoneFixDB;Trusted_Connection=True;MultipleActiveResultSets=true");
    options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
});

// Register Authentication for Admin Dashboard
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/admin/login";
    options.AccessDeniedPath = "/admin/access-denied";
    options.Cookie.Name = "SpeedyPhoneFix.AdminAuth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Changed to 30 minutes (Industry Standard)
    options.SlidingExpiration = true;
});

// Register Application Services (Dependency Injection)
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IImageService, SPEEDYPHONEFIX.v2.Infrastructure.Services.LocalImageService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategory>(sp => sp.GetRequiredService<ICategoryService>());
builder.Services.AddScoped<IRepairPriceService, RepairPriceService>();
builder.Services.AddScoped<ISubCategoryService, SubCategoryService>();
builder.Services.AddScoped<ISubCategory>(sp => sp.GetRequiredService<ISubCategoryService>());
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IStudentDiscountService, StudentDiscountService>();
builder.Services.AddScoped<ICampaignService, CampaignService>();
builder.Services.AddScoped<IContactMessageService, ContactMessageService>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IWeRepairService, WeRepairService>();
builder.Services.AddScoped<ISeoService, SeoService>();
builder.Services.AddScoped<IReviewService, ReviewService>();

// Register AI Blog Service with HttpClient
builder.Services.AddHttpClient<IAiBlogService, AiBlogService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(120);
});

// Configure Forwarded Headers for reverse proxy hosting (e.g., MonsterASP.NET / IIS)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();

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

// Configure Request Localization
var supportedCultures = new[] { "sv", "en" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("sv")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Execute database migrations and seed realistic test data safely
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync(); // Ensure DB is created/updated
        await SPEEDYPHONEFIX.v2.Infrastructure.Data.DatabaseSeeder.SeedAsync(dbContext);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database at startup.");
    }
}

app.Run();
