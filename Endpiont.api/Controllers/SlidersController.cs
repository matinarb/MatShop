using Endpiont.api.Common;
using MatShop.Application.DTO.Sliders;
using MatShop.Application.Services.Sliders;
using MatShop.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[Route("api/[controller]")]
public class SlidersController : BaseController
{
    private readonly ISliderService _sliderService;
    public SlidersController(ISliderService sliderService)
    {
        _sliderService = sliderService;
    }

    [HttpGet]
    public async Task<ActionResult<OperationResult<List<SliderDto>>>> GetSliders()
    {
        var result = await _sliderService.GetAllSliders();

        return ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OperationResult<SliderDto>>> GetSliderById([FromRoute] Guid id)
    {
        var result = await _sliderService.GetSliderById(id);

        return ToActionResult(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<OperationResult<SliderDto>>> AddSlider([FromBody] AddSliderDto dto)
    {
        var created = await _sliderService.AddSlider(dto);

        if (created.Status == OperationResultStatus.Success && created.Data != null)
        {
            return ToCreatedActionResult(created, nameof(GetSliderById), new { id = created.Data.Id });
        }
        return ToActionResult(created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<OperationResult<SliderDto>>> EditSlider([FromRoute] Guid id, [FromBody] EditSliderDto dto)
    {
        var result = await _sliderService.EditSlider(id, dto);

        return ToActionResult(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<OperationResult<SliderDto>>> DeleteSlider([FromRoute] Guid id)
    {
        var result = await _sliderService.DeleteSlider(id);

        return ToActionResult(result);
    }
}

