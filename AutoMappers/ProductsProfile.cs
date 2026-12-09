using AutoMapper;
using orders_api.DTOs.ProductsDto;
using orders_api.Models;

namespace orders_api.AutoMappers
{
    public class ProductsProfile : Profile
    {
        public ProductsProfile()
        {
            CreateMap<ProductRequestDto, Product>();
            CreateMap<Product, ProductResponseDto>();
        }
    }
}
