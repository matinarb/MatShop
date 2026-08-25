using MatShop.Domain.SliderAgg;

namespace MatShop.Domain.Repository;

public interface ISliderRepository
{
    Task<Slider?> GetById(Guid id);
    Task<List<Slider>> GetAll();
    Task<bool> IsExist(Guid id);
    Slider Add(Slider slider);
    void Update(Slider slider);
    void Delete(Slider slider);
    Task SaveChanges();
}
