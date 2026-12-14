using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.API.Data;
using LibraryManagementSystem.API.Interfaces;
using LibraryManagementSystem.API.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("LibraryDb")
    ?? throw new InvalidOperationException(
        "Library database connection string is missing.");

builder.Services.AddDbContext<LibraryDbContext>(options => options.UseSqlServer(connectionString));

// Register services
builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddAuthorization();

builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped<IMemberService, MemberService>();

builder.Services.AddScoped<IBookIssueService, BookIssueService>();

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorFrontend", policy =>
    {
        policy
            .WithOrigins("https://localhost:7188")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("BlazorFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
