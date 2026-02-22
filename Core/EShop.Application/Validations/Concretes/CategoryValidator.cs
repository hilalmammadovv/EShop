using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS.Category;
using EShop.Application.Validations.Abstracts;
using FluentValidation;

namespace EShop.Application.Validations.Concretes;

public class CategoryValidator : GenericValidator<UpdateCategoryDto>
{
    public CategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Kateqoriya adi bos ola bilmez")
            .MinimumLength(3).WithMessage("Kateqoriya adi minimum 3 herf olmalidir")
            .MaximumLength(30).WithMessage("Kateqoriya adi maksiumum 30 herf olmaldir");

        RuleFor(x => x.Description)
            .MaximumLength(80).WithMessage("Description maksimum 80 herf ola bilər");
    }
}