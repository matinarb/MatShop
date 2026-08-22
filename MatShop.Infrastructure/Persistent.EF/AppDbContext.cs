using MatShop.Domain.CategoryAgg;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.ProductAgg;
using MatShop.Domain.ProductCommentAgg;
using MatShop.Domain.SliderAgg;
using MatShop.Domain.UserAgg;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductSpecialization> ProductSpecializations => Set<ProductSpecialization>();
    public DbSet<ProductComment> ProductComments => Set<ProductComment>();
    public DbSet<CommentReaction> CommentReactions => Set<CommentReaction>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderDiscount> OrderDiscounts => Set<OrderDiscount>();
    public DbSet<ShippingMethod> ShippingMethods => Set<ShippingMethod>();
    public DbSet<Slider> Sliders => Set<Slider>();
    public DbSet<Payment> Payments => Set<Payment>(); 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
