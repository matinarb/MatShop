using MatShop.Application.Services.Categories;
using MatShop.Application.Services.FileManager;
using MatShop.Application.Services.Jwt;
using MatShop.Application.Services.Orders;
using MatShop.Application.Services.Payments;
using MatShop.Application.Services.ProductComments;
using MatShop.Application.Services.Products;
using MatShop.Application.Services.Sliders;
using MatShop.Application.Services.Users;
using MatShop.Contract;
using MatShop.Domain.Repository;
using MatShop.Infrastructure;
using MatShop.Infrastructure.Persistent.EF.Repositories;
using MatShop.Infrastructure.ZarinPal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MatShop.Config;

public class ProjectBootstrapper
{
    public static void Init(IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<IOrderRepository, OrderRepository>();
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<ICommentRepository, CommentRepository>();
        services.AddTransient<ISliderRepository, SliderRepository>();
        services.AddTransient<IPaymentRepository, PaymentRepository>();

        // Services
        services.AddTransient<ICategoryService, CategoryService>();
        services.AddTransient<IFileManager, FileManager>();
        services.AddTransient<IOrderService, OrderService>();
        services.AddTransient<IProductCommentService, ProductCommentService>();
        services.AddTransient<IProductService, ProductService>();
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<IJwtService, JwtService>();
        services.AddTransient<ISliderService, SliderService>();
        services.AddTransient<IPaymentService, PaymentService>();

        
    }
}
