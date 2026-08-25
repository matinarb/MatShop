using MatShop.Domain.Repository;
using MatShop.Domain.SliderAgg;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class SliderRepository(AppDbContext context) : ISliderRepository
{
    public Task<Slider?> GetById(Guid id)
    {
        return context.Sliders
            .Include(slider => slider.Product)
                .ThenInclude(product => product!.ProductImages)
            .Include(slider => slider.Product)
                .ThenInclude(product => product!.Specials)
            .FirstOrDefaultAsync(slider => slider.Id == id);
    }

    public Task<List<Slider>> GetAll()
    {
        return context.Sliders
            .AsNoTracking()
            .Include(slider => slider.Product)
                .ThenInclude(product => product!.ProductImages)
            .Include(slider => slider.Product)
                .ThenInclude(product => product!.Specials)
            .OrderByDescending(slider => slider.CreationDate)
            .ToListAsync();
    }

    public Task<bool> IsExist(Guid id)
    {
        return context.Sliders.AnyAsync(slider => slider.Id == id);
    }

    public Slider Add(Slider slider)
    {
        context.Sliders.Add(slider);
        return slider;
    }

    public void Update(Slider slider)
    {
        context.Sliders.Update(slider);
    }

    public void Delete(Slider slider)
    {
        context.Sliders.Remove(slider);
    }

    public Task SaveChanges()
    {
        return context.SaveChangesAsync();
    }
}
