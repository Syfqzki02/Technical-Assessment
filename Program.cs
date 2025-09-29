using Microsoft.EntityFrameworkCore;
using BookingProject.Data;
using BookingProject.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Configuration ---

// 1. Configure EF Core to use In-Memory Database
builder.Services.AddDbContext<AppDatabase>(options =>
    options.UseInMemoryDatabase("HotelBookingDb"));

// 2. Register Services for Dependency Injection (DI)
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();

// Add controllers 
builder.Services.AddControllers();

// Add Swagger/OpenAPI support for documentation (Bonus)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 


var app = builder.Build();

// --- Middleware Pipeline ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers(); 

app.Run();