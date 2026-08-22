using MatShop.Application.DTO.Sliders;
using MatShop.Application.Utilities;

namespace MatShop.Application.Services.Sliders;

public interface ISliderService
{
    Task<OperationResult<SliderDto>> AddSlider(AddSliderDto dto);
    Task<OperationResult<SliderDto>> EditSlider(Guid sid,EditSliderDto dto);
    Task<OperationResult> DeleteSlider(Guid sliderId);
    Task<OperationResult<List<SliderDto>>> GetAllSliders();
    Task<OperationResult<SliderDto>> GetSliderById(Guid id);
}