using System.Text;
using EmployeeUI_JWT.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddScoped<IAccount,AccountServices>();
//builder.Services.AddScoped<IEmployeeService,EmployeeServices>();



builder.Services.AddDbContext<FullStackDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MYConnection")));



builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

builder.Services.AddAuthorization();

builder.Services.AddAuthentication(

    JwtBearerDefaults.AuthenticationScheme)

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

// Add services to the container.

var app = builder.Build();

app.UseSwagger(); 

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

 

app.Run();