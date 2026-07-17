using FoodDelivery.Api.Data;
using FoodDelivery.Api.Models;
using FoodDelivery.Api.Repositories;
using FoodDelivery.Api.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("FoodDeliveryDb"));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Orders.AddRange(
        new Order
        {
            CustomerName = "John",
            CustomerPhone = "9876543210",
            FoodItem = "Pizza",
            Quantity = 2,
            Price = 500,
            DeliveryAddress = "Hyderabad",
            Status = "Pending",
            OrderDate = DateTime.Now
        },
        new Order
        {
            CustomerName = "Alice",
            CustomerPhone = "9123456780",
            FoodItem = "Burger",
            Quantity = 1,
            Price = 200,
            DeliveryAddress = "Bangalore",
            Status = "Delivered",
            OrderDate = DateTime.Now
        }
    );

    context.SaveChanges();
}

app.Run();
