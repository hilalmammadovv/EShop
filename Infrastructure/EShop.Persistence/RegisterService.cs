using EShop.Persistence.Datas;
using Microsoft.EntityFrameworkCore;
using EShop.Application.Repositories;
using EShop.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using EShop.Persistence.Services.Concretes;
using EShop.Application.Services.Abstracts;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using EShop.Application.Mapping;
using FluentValidation;
using EShop.Application.Validations.Concretes;


namespace EShop.Persistence;

public static class RegisterService
{
    public static void AddPersistenceRegister(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseLazyLoadingProxies()
               .UseSqlServer(configuration.GetConnectionString("SqlServer"));
        });

        AddRepositoriesExtention(services);
        AddServiceExtention(services);
        AddAutoMapperExtention(services);
        AddFluentValidationExtention(services); 
    }

    private static void AddRepositoriesExtention(IServiceCollection services)
    {
        // Read
        services.AddScoped<IOrderReadRepository, OrderReadRepository>();
        services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
        services.AddScoped<ICustomerReadRepository, CustomerReadRepository>();
        services.AddScoped<IProductReadRepository, ProductReadRepository>();

        // Write
        services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
        services.AddScoped<ICategoryWriteRepository, CategoryWriteRepository>();
        services.AddScoped<ICustomerWriteRepository, CustomerWriteRepository>();
        services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
    }

    private static void AddServiceExtention(IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>(); 
    }

    private static void AddAutoMapperExtention(IServiceCollection services)
    {
        services.AddAutoMapper(typeof(CategoryProfile).Assembly);
    }

    private static void AddFluentValidationExtention(IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CategoryValidator>();
    }
}