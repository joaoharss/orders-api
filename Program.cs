using Microsoft.EntityFrameworkCore;
using orders_api.AutoMappers;
using orders_api.Data;
using orders_api.Routes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DbManager>(options =>
    options.UseInMemoryDatabase("OrdersDb"));

//marker type for automapper
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapOrder();
app.MapProduct();

app.Run();