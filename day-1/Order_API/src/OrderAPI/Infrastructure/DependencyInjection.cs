using Microsoft.EntityFrameworkCore;
using OrderApi.Data;
using OrderApi.Discounts;
using OrderApi.Interfaces;
using OrderApi.Repositories;
using OrderApi.Services;

namespace OrderApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection") ?? "Data Source=orders.db"));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<ITaxCalculator, TaxCalculator>();
        services.AddScoped<IDiscountRule, VipDiscountRule>();
        services.AddScoped<IDiscountRule, BulkOrderDiscountRule>();
        services.AddScoped<IDiscountRule>(sp => new CouponDiscountRule(sp.GetRequiredService<ICouponRepository>()));
        services.AddScoped<DiscountEngine>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<IPaymentProcessor, PaymentProcessor>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}