using MatShop.Application.DTO.Sliders;
using MatShop.Application.Mappers;
using MatShop.Application.Utilities;
using MatShop.Domain.Repository;

namespace MatShop.Application.Services.Sliders;

public class SliderService : ISliderService
{
    private readonly IProductRepository _productRepository;
    private readonly ISliderRepository _sliderRepository;
    public SliderService(IProductRepository productRepository, ISliderRepository sliderRepository)
    {
        _sliderRepository = sliderRepository;
        _productRepository = productRepository;
    }
    public async Task<OperationResult<SliderDto>> AddSlider(AddSliderDto dto)
    {
        if (!await _productRepository.IsProductExist(dto.ProductId))
            return OperationResult<SliderDto>.NotFound("محصول یافت نشد");


        var slider = SliderMapper.MapTo(dto);
        _sliderRepository.Add(slider);
        await _sliderRepository.SaveChanges();
        return OperationResult<SliderDto>.Success(SliderMapper.MapTo(slider));
    }

    public async Task<OperationResult> DeleteSlider(Guid sliderId)
    {
        if (!await _sliderRepository.IsExist(sliderId))
            return OperationResult.NotFound();

        var slider = await _sliderRepository.GetById(sliderId);
        if (slider == null)
            return OperationResult.NotFound();

        _sliderRepository.Delete(slider);
        await _sliderRepository.SaveChanges();
        return OperationResult.Success();
    }

    public async Task<OperationResult<SliderDto>> EditSlider(Guid sid, EditSliderDto dto)
    {
        var slider = await _sliderRepository.GetById(sid);
        if (slider == null)
            return OperationResult<SliderDto>.NotFound();


        slider = SliderMapper.MapTo(slider, dto);
        _sliderRepository.Update(slider);
        await _sliderRepository.SaveChanges();
        return OperationResult<SliderDto>.Success(SliderMapper.MapTo(slider));
    }

    public async Task<OperationResult<List<SliderDto>>> GetAllSliders()
    {
        var sliders = await _sliderRepository.GetAll();
        return OperationResult<List<SliderDto>>.Success(sliders.Select(s => SliderMapper.MapTo(s)).ToList());
    }

    public async Task<OperationResult<SliderDto>> GetSliderById(Guid id)
    {
        var slider = await _sliderRepository.GetById(id);
        if (slider==null)
        {
            return OperationResult<SliderDto>.NotFound();
        }

        return OperationResult<SliderDto>.Success(SliderMapper.MapTo(slider));
    }
}
