using System;
using EmployeeManagementApp.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// ==============================================================================
// 1. SERVICE REGISTRATION (Dependency Injection Container)
// ==============================================================================

// Register MVC Controller and Razor Views services
builder.Services.AddControllersWithViews();

// Register Entity Framework Core DbContext with Microsoft SQL Server
// Connection string is read from appsettings.json -> ConnectionStrings:DefaultConnection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Cookie-based Authentication
// Why Cookie Auth? It is lightweight, transparent, and demonstrates the core identity mechanics:
// - Stores authenticated state in an encrypted HTTP-only cookie.
// - Automatically redirects unauthenticated users trying to access [Authorize] endpoints.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "EmployeeAuthCookie";
        options.LoginPath = "/Account/Login";               // Redirect URL when unauthenticated
        options.LogoutPath = "/Account/Logout";             // Redirect URL when logging out
        options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect URL when unauthorized (e.g. non-Admin)
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;                   // Renews cookie if user is actively using the app
    });

// Enable Authorization services (evaluates [Authorize] and role policies)
builder.Services.AddAuthorization();

var app = builder.Build();

// ==============================================================================
// 2. AUTOMATIC DATABASE INITIALIZATION & SEEDING
// ==============================================================================
// Creates the database and seeds sample Admin user & employees if they don't exist.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        DbInitializer.Initialize(dbContext);
        logger.LogInformation("SQL Server database initialized and seeded successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing or seeding the SQL Server database.");
    }
}

// ==============================================================================
// 3. HTTP REQUEST PIPELINE (Middleware Order is Critical!)
// ==============================================================================

// A. Global Exception Handling:
// Catches unhandled exceptions anywhere in the pipeline and routes to /Home/Error
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    // In development you can also view custom error handling or the Developer Exception Page
    app.UseExceptionHandler("/Home/Error");
}

// Catches 404 Not Found, 403 Forbidden, 500 errors and routes to the error controller
app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

// B. HTTPS Redirection: Redirects all HTTP requests to secure HTTPS
app.UseHttpsRedirection();

// C. Static Files: Serves CSS, JS, images, Bootstrap, and icons from wwwroot/
app.UseStaticFiles();

// D. Routing: Parses URL and determines which Controller/Action matches
app.UseRouting();

// E. Authentication: Checks who the user is (reads and decrypts the cookie into User.Identity)
app.UseAuthentication();

// F. Authorization: Checks if the authenticated user is allowed to access the route
app.UseAuthorization();

// G. Map Default MVC Route: {controller=Home}/{action=Index}/{id?}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
