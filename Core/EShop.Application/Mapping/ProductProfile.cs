using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using EShop.Application.DTOS.Product;
using EShop.Domain.Entities.Concretes;

namespace EShop.Application.Mapping;

public class ProductProfile : Profile
{
    public ProductProfile()
    {

        CreateMap<AddProductDto, Product>();
        CreateMap<UpdateProductDTO, Product>();
    }
}
