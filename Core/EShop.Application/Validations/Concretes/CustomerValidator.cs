using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS.Customer;
using FluentValidation;

namespace EShop.Application.Validations.Concretes;

public class CustomerValidator : AbstractValidator<UpdateCustomerDto>
{
    public CustomerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Ad bos ola bilmez");

        RuleFor(x => x.Surname)
            .NotEmpty()
            .WithMessage("Soyad bos ola bilmez");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email bos ola bilmez")
            .EmailAddress()
            .WithMessage("Email duzgun deyil");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Sifre bos ola bilmez")
            .MinimumLength(6)
            .WithMessage("Sifre minimum 6 herf/reqem olmalidir");
    }
}
