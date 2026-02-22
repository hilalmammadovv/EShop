using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS.Category;
using EShop.Application.DTOS.Product;
using EShop.Application.Validations.Abstracts;
using FluentValidation;

namespace EShop.Application.Validations.Concretes;

public class ProductValidator : AbstractValidator<AddProductDto>
{
    public ProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ad bos ola bilmez")
            .MinimumLength(3).WithMessage("Ad minimum 3 simvol");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Qiymet 0 dan boyuk olmalidi");

       
    }
}