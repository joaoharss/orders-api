using orders_api.Data;
using orders_api.Models;
using Microsoft.EntityFrameworkCore;
using orders_api.DTOs.ProductsDto;
using AutoMapper;

namespace orders_api.Routes;

public static class ProductMapRoute
{
    public static void MapProduct(this WebApplication app)
    {
        var productsGroup = app.MapGroup("/products")
            .WithTags("Products");

        productsGroup.MapGet("/", async (DbManager db, IMapper mapper) =>
        {
            var products = await db.Products.ToListAsync();

            var mappedProducts = mapper.Map<List<ProductResponseDto>>(products);

            return Results.Ok(mappedProducts);
        });

        productsGroup.MapGet("/{id}/", async (Guid id, DbManager db, IMapper mapper) =>
        {
            var product = await db.Products.FindAsync(id);

            if (product == null)
                return Results.NotFound();

            return Results.Ok(mapper.Map<ProductResponseDto>(product));
        });

        productsGroup.MapPost("/", async (ProductRequestDto product, DbManager db, IMapper mapper) =>
        {
            var mappedProduct = mapper.Map<Product>(product);
            db.Products.Add(mappedProduct);

            await db.SaveChangesAsync();

            var responseProduct = mapper.Map<ProductResponseDto>(mappedProduct);

            return Results.Created($"/products/{responseProduct.Id}", responseProduct);
        });

        productsGroup.MapPut("/{id}/", async (Guid id, ProductRequestDto newProduct, DbManager db, IMapper mapper) =>
        {
            var oldProduct = await db.Products.FindAsync(id);

            if (oldProduct == null)
                return Results.NotFound();

            //automapper maps the entity and EF identifies changed properties.
            mapper.Map(newProduct, oldProduct);
            await db.SaveChangesAsync();

            return Results.Ok(mapper.Map<ProductResponseDto>(oldProduct));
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
