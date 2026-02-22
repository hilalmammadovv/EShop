using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EShop.Application.DTOS.Category;
using EShop.Application.DTOS.Customer;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Mapping;


public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
      CreateMap<Customer, AllCustomerDto>().ReverseMap();
      CreateMap<Customer, UpdateCustomerDto>().ReverseMap();
    }
}






