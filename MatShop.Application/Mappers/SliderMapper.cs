using MatShop.Application.DTO.Sliders;
using MatShop.Domain.SliderAgg;

namespace MatShop.Application.Mappers;

public static class SliderMapper
{
    // Entity -> DTO
    public static SliderDto MapTo(Slider slider)
    {
        return new SliderDto
        {
            Id = slider.Id,
            Title = slider.Title,
            ImageName = slider.ImageName,
            IsActive = slider.IsActive,
            Product = slider.Product != null ? ProductMapper.MapTo(slider.Product) : null
        };
    }

    // AddSliderDto -> Entity
    public static Slider MapTo(AddSliderDto dto)
    {
        return new Slider
        {
            Title = dto.Title,
            ImageName = dto.ImageName,
            IsActive = false,
            ProductId = dto.ProductId
        };
    }

    // Update existing entity with EditSliderDto
    public static Slider MapTo(Slider slider, EditSliderDto dto)
    {
        slider.Title = dto.Title;
        slider.ImageName = dto.ImageName;
        slider.IsActive = dto.IsActive;
        return slider;
    }
}

