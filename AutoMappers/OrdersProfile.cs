using AutoMapper;
using orders_api.DTOs;
using orders_api.Models;

namespace orders_api.AutoMappers
{
    public class OrdersProfile : Profile
    {
        public OrdersProfile()
        {
            CreateMap<OrderRequestDto, Order>();

            CreateMap<Order, OrderResponseDto>();
        }
    }
}
