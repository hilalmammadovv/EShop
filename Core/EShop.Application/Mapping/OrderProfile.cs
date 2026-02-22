using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EShop.Application.DTOS.Order;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Mapping;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, AllOrderDto>().ReverseMap();
        CreateMap<Order, UpdateOrderDto>().ReverseMap();
    }
}