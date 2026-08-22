using Endpiont.api.Common;
using MatShop.Application.DTO.ProductComments;
using MatShop.Application.Services.ProductComments;
using MatShop.Application.Utilities;
using MatShop.Domain.ProductCommentAgg;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[Route("api/[controller]")]
public class CommentsController : BaseController
{
    private readonly IProductCommentService _commentService;
    public CommentsController(IProductCommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<ActionResult<OperationResult<BasePagination<CommentDto>>>> GetComments(
        [FromQuery] Guid productId,
        [FromQuery] int pageId = 1
    )
    {
        var result = await _commentService.GetComments(new CommentPaginationParam()
        {
            PageId = pageId,
            ProductId = productId,
            Take = 10
        });

        return ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OperationResult<CommentDto>>> GetComment([FromRoute] Guid id)
    {
        var result = await _commentService.GetComment(id);

        return ToActionResult(result);
    }

    [Authorize(Policy = "UserVerified")]
    [HttpPost]
    public async Task<ActionResult<OperationResult<CommentDto>>> AddComment([FromBody] CreateCommentDto dto)
    {
        var created = await _commentService.Create(dto, User.GetUserId());

        if (created.Status == OperationResultStatus.Success && created.Data != null)
        {
            return ToCreatedActionResult(created, nameof(GetComment), new { id = created.Data.Id });
        }

        return ToActionResult(created);
    }

    [Authorize(Policy = "UserVerified")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<OperationResult>> EditComment([FromRoute] Guid id, [FromBody] EditCommentDto dto)
    {
        var result = await _commentService.Edit(User.GetUserId(), id, dto);

        return ToActionResult(result);
    }

    [Authorize(Policy = "UserVerified")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<OperationResult>> DeleteComment([FromRoute] Guid id)
    {
        var result = await _commentService.Delete(User.GetUserId(), id);

        return ToActionResult(result);
    }

    [Authorize(Policy = "UserVerified")]
    [HttpPost("{id:guid}/reactions/{reaction}")]
    public async Task<ActionResult<OperationResult>> ToggleReaction([FromRoute] Guid id, [FromRoute] ReactionType reaction)
    {
        if (!Enum.IsDefined(typeof(ReactionType), reaction))
        {
            return BadRequest("invalid reaction");
        }
        var result = await _commentService.ToggleReaction(id, User.GetUserId(), reaction);

        return ToActionResult(result);
    }
}

