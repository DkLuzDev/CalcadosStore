using CalcadosStore.Application.Interfaces;
using CalcadosStore.Application.Services;
using CalcadosStore.Domain.Interfaces;
using CalcadosStore.Infrastructure.Data;
using CalcadosStore.Infrastructure.Identity;
using CalcadosStore.Infrastructure.Payments;
using CalcadosStore.Infrastructure.Shipping;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CalcadosStore.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Single entry point wired up from Program.cs. Adding a new cross-cutting service
    /// (caching, logging provider, another gateway) means editing this file only.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IContactService, ContactService>();

        // Extension points: swap these two lines to plug in real providers later.
        services.AddScoped<IPaymentGateway, FakePaymentGateway>();
        services.AddScoped<IShippingCalculator, FlatRateShippingCalculator>();

        return services;
    }
}
