using System.Text;
using EmployeeService.Data;
using EmployeeService.Operations;
using EmployeeService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);   // Registers the services (dependency injections)


// 1. Register services
builder.Services.AddTransient<IEmployeeOperations, EmployeeOperations>();
builder.Services.AddTransient<IAuthRepository, AuthRepository>();

// 2. Register database
builder.Services.AddDbContext<EmployeeDbContext>(
    t => t.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Configure JWT Authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Token"]!)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true
            };
    });

// 4. Add Authorization
builder.Services.AddAuthorization();

// 5. Register controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

var app = builder.Build();

// 6. Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// here everything is Middleware....

app.UseHttpsRedirection();

// 7. Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

// 8. Map controller endpoints once
app.MapControllers();

app.Run();