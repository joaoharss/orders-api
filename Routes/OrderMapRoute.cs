using orders_api.Data;
using orders_api.Models;
using Microsoft.EntityFrameworkCore;
using orders_api.DTOs;

namespace orders_api.Routes;

public static class OrderMapRoute
{
    public static void MapOrder(this WebApplication app)
    {
        var orderGroup = app.MapGroup("/orders")
            .WithTags("Orders");

        orderGroup.MapGet("/", async (DbManager db) => await db.Orders.ToListAsync());

        orderGroup.MapGet("/{id}", async (DbManager db, Guid id) =>
        {
            var order = await db.Orders.FindAsync(id);

            if (order == null)
                return Results.NotFound();

            return Results.Ok(order);
        });

        orderGroup.MapPost("/", async (Order order, DbManager db) =>
        {
            db.Orders.Add(order);
            await db.SaveChangesAsync();

            return Results.Created($"/orders/{order.Id}", order);
        });

        orderGroup.MapPut("/{id}", async (OrderDto newOrder, Guid id, DbManager db) =>
        {
            var oldOrder = await db.Orders.FindAsync(id);

            if (oldOrder == null)
                return Results.NotFound();

            //Change this when use AutoMapper bib.
            db.Entry(oldOrder).CurrentValues.SetValues(newOrder);

            await db.SaveChangesAsync();

            return Results.Ok(oldOrder);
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
