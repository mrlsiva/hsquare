using System.Globalization;
using System.Security.Claims;
using HSquare.Web.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;

// Indian number/date conventions (₹, lakh grouping)
var culture = new CultureInfo("en-IN");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

// Every page requires login unless marked [AllowAnonymous].
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AuthorizeFilter()));
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.Parse(builder.Configuration["MySqlServerVersion"] ?? "10.4.32-mariadb")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/AccessDenied";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
        o.Cookie.HttpOnly = true;
        o.Cookie.Name = "HSquare.Auth";

        // Deactivated / changed users are signed out on their next request.
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var idText = ctx.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = ctx.Principal?.FindFirst(ClaimTypes.Role)?.Value;
            var ok = false;
            if (int.TryParse(idText, out var id))
            {
                var u = await db.AppUsers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                ok = u != null && u.IsActive && u.Role == role;
                if (ok && role == "Broker")
                {
                    var brokerText = ctx.Principal?.FindFirst("BrokerId")?.Value;
                    ok = int.TryParse(brokerText, out var brokerId) && await db.Brokers.AsNoTracking().AnyAsync(b => b.Id == brokerId && b.AppUserId == id && b.IsActive);
                }
            }
            if (!ok)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => { o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true; o.IdleTimeout = TimeSpan.FromHours(8); });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // AutoCreate=true : EF creates the database + tables and loads the workbook's rows (first run only).
    // AutoCreate=false: run Database/01_Schema.sql (+ 02_SeedData.sql) yourself instead.
    if (builder.Configuration.GetValue<bool>("Database:AutoCreate"))
    {
        db.Database.EnsureCreated();
    }

    // MySQL/MariaDB: EnsureCreated builds the full current schema (layouts, brokers, commissions, indexes),
    // so the SQL Server-only upgrade script for older databases is not needed.
    // Load the workbook rows (only when the tables are empty).
    if (builder.Configuration.GetValue<bool>("Database:AutoCreate")) DbSeeder.Seed(db);

    // First start: create the default administrator (change the password after logging in!).
    DbSeeder.EnsureAdmin(db,
        builder.Configuration["DefaultAdmin:UserName"] ?? "admin",
        builder.Configuration["DefaultAdmin:Password"] ?? "Admin@123");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseSession();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
