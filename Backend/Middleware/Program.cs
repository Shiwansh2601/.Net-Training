using Middleware.Operations;
using Middleware.Services;
using Middleware.TimeMiddlewre;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container(Unity ).
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddTransient<IEmployeeOperations,EmployeeOperations>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


app.UseSwagger(); 
app.UseSwaggerUI();


app.UseMiddleware<TimeMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();


