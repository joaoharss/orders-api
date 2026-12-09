using orders_api.Data;
using orders_api.Models;
using Microsoft.EntityFrameworkCore;
using orders_api.DTOs.OrdersDto;
using AutoMapper;

namespace orders_api.Routes;

public static class OrderMapRoute
{
    public static void MapOrder(this WebApplication app)
    {
        var orderGroup = app.MapGroup("/orders")
            .WithTags("Orders");


        orderGroup.MapGet("/", async (DbManager db, IMapper mapper) =>
        {
            var orders = await db.Orders.ToListAsync();
            var mappedOrders = mapper.Map<List<OrderResponseDto>>(orders);

            return Results.Ok(mappedOrders);
        });

        orderGroup.MapGet("/{id}", async (DbManager db, Guid id, IMapper mapper) =>
        {
            var order = await db.Orders.FindAsync(id);

            if (order == null)
                return Results.NotFound();

            var mappedOrder = mapper.Map<OrderResponseDto>(order);
            return Results.Ok(mappedOrder);
        });

        orderGroup.MapPost("/", async (OrderRequestDto order, DbManager db, IMapper mapper) =>
        {
            var mappedOrder = mapper.Map<Order>(order);
            db.Orders.Add(mappedOrder);

            await db.SaveChangesAsync();

            var responseMappedOrder = mapper.Map<OrderResponseDto>(mappedOrder);

            return Results.Created($"/orders/{responseMappedOrder.Id}", responseMappedOrder);
        });

        orderGroup.MapPut("/{id}", async (OrderRequestDto newOrder, Guid id, DbManager db, IMapper mapper) =>
        {
            var oldOrder = await db.Orders.FindAsync(id);

            if (oldOrder == null)
                return Results.NotFound();

            mapper.Map(newOrder, oldOrder);
            await db.SaveChangesAsync();

            return Results.Ok(mapper.Map<OrderResponseDto>(oldOrder));
        });

        orderGroup.MapDelete("/{id}", async (Guid id, DbManager db) =>
        {
            var orderToDelete = await db.Orders.FindAsync(id);

            if (orderToDelete == null)
                return Results.NotFound();

            db.Orders.Remove(orderToDelete);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
