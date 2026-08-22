using MatShop.Domain.SliderAgg;

namespace MatShop.Domain.Repository;

public interface ISliderRepository
{
    Task<Slider?> GetById(Guid id);
    Task<List<Slider>> GetAll();
    Task<bool> IsExist(Guid id);
    Task<Slider> Add(Slider slider);
    Task<Slider> Update(Slider slider);
    Task Delete(Guid id);
    Task Save();
}