var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();  // We need to add this line for using our controler.
builder.Services.AddSwaggerGen();   //For Swagger UI
builder.Services.AddEndpointsApiExplorer();// For Swagger UI
var app = builder.Build();

// Configure the HTTP request pipeline.
// we need swagger Library for better presentation..

app.UseSwagger(); // Swagger ko access hoga isse.
app.UseSwaggerUI();

//Library swagger ke liye:Swashbuckle.AspNetCore

app.UseHttpsRedirection();


app.MapControllers();


app.Run();

