using orders_api.Data;
using orders_api.Models;
using Microsoft.EntityFrameworkCore;
using orders_api.DTOs;

namespace orders_api.Routes;

public static class ProductMapRoute
{
    public static void MapProduct(this WebApplication app)
    {
        var productsGroup = app.MapGroup("/products")
            .WithTags("Products");

        productsGroup.MapGet("/", async (DbManager db) => await db.Products.ToListAsync());

        productsGroup.MapGet("/{id}/", async (Guid id, DbManager db) =>
        {
            var product = await db.Products.FindAsync(id);

            if (product == null)
                return Results.NotFound();

            return Results.Ok(product);
        });

        productsGroup.MapPost("/", async (Product product, DbManager db) =>
        {
            db.Products.Add(product);
            await db.SaveChangesAsync();

            return Results.Created($"/products/{product.Id}", product);
        });

        productsGroup.MapPut("/{id}/", async (Guid id, ProductDto newProduct, DbManager db) =>
        {
            var oldProduct = await db.Products.FindAsync(id);

            if (oldProduct == null)
                return Results.NotFound();

            //change this when use AutoMapper bib.
            db.Entry(oldProduct).CurrentValues.SetValues(newProduct);

            await db.SaveChangesAsync();

            return Results.Ok(oldProduct);
        });


        productsGroup.MapDelete("/{id}/", async (Guid id, DbManager db) =>
        {
            var product = await db.Products.FindAsync(id);

            if (product == null)
                return Results.NotFound();

            db.Products.Remove(product);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
