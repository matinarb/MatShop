using System;
using MatShop.Application.DTO.ProductComments;
using MatShop.Application.Utilities;
using MatShop.Domain.ProductCommentAgg;

namespace MatShop.Application.Services.ProductComments;

public interface IProductCommentService
{
    Task<OperationResult<BasePagination<CommentDto>>> GetComments(CommentPaginationParam p);
    Task<OperationResult<CommentDto>> GetComment(Guid id); 

    Task<OperationResult<CommentDto>> Create(CreateCommentDto dto,Guid uid);
    Task<OperationResult> Edit(Guid uid, Guid cid,EditCommentDto dto);
    Task<OperationResult> Delete(Guid uid, Guid cid);
    Task<OperationResult> ToggleReaction(Guid commentId, Guid userId, ReactionType type);
}
