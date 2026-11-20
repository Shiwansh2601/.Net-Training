using LibraryManagmentApp.Models;
using LibraryManagmentApp.Repositories.Implementations;
using LibraryManagmentApp.Repositories.Interfaces;
using LibraryManagmentApp.Services.Implementations;
using LibraryManagmentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Swagger / OpenAPI Services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

// Register DbContext
builder.Services.AddDbContext<LibraryMgtContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AzureLibraryDb")));

// Register Repositories (Scoped)
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();

// Register Services (Scoped)
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // <-- Generates the /swagger interactive test page
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Route requests to Controllers (REQUIRED)
app.MapControllers(); // <-- Connects your BooksController and other controllers

app.Run();