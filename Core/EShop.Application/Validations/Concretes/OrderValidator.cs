using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShop.Application.DTOS.Order;
using FluentValidation;

namespace EShop.Application.Validations.Concretes;

public class OrderValidator : AbstractValidator<UpdateOrderDto>
{
    public OrderValidator()
    {
        RuleFor(x => x.OrderNumber)
            .NotEmpty()
            .WithMessage("Order reqemi bos ola bilməz");

        RuleFor(x => x.OrderDate)
            .NotEmpty()
            .WithMessage("Order date bos ola bilmez");

        RuleFor(x => x.Total)
            .GreaterThan(0)
            .WithMessage("Total 0dan boyuk olmalidi !");

        RuleFor(x => x.CustomerId)
            .GreaterThan(0)
            .WithMessage("Customer secilmelidi !");
    }
}
