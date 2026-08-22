using MatShop.Application.DTO.ProductComments;
using MatShop.Application.Mappers;
using MatShop.Application.Utilities;
using MatShop.Domain.ProductCommentAgg;
using MatShop.Domain.Repository;

namespace MatShop.Application.Services.ProductComments;

public class ProductCommentService : IProductCommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;

    public ProductCommentService(
        ICommentRepository commentRepository,
        IProductRepository productRepository,
        IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
    }

    public async Task<OperationResult<CommentDto>> Create(CreateCommentDto dto, Guid userId)
    {
        if (!await _userRepository.IsExist(userId))
            return OperationResult<CommentDto>.NotFound("کاربر یافت نشد");

        if (!await _productRepository.IsProductExist(dto.ProductId))
            return OperationResult<CommentDto>.NotFound("محصول یافت نشد");

        if (string.IsNullOrWhiteSpace(dto.Text))
            return OperationResult<CommentDto>.Error("کامنت خالی است");

        var comment = ProductCommentMapper.MapTo(dto, userId);
        await _commentRepository.Add(comment);
        await _commentRepository.SaveChanges();

        return OperationResult<CommentDto>.Success(ProductCommentMapper.MapTo(comment));
    }

    public async Task<OperationResult> Delete(Guid userId, Guid commentId)
    {
        var comment = await _commentRepository.GetComment(commentId);
        if (comment == null)
            return OperationResult.NotFound("کامنت یافت نشد");

        if (comment.UserId != userId)
            return OperationResult.Unauthorized();

        await _commentRepository.Delete(commentId);
        await _commentRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult> Edit(Guid userId, Guid commentId, EditCommentDto dto)
    {
        var comment = await _commentRepository.GetComment(commentId);
        if (comment == null)
            return OperationResult.NotFound("کامنت یافت نشد");

        if (comment.UserId != userId)
            return OperationResult.Unauthorized();

        if (string.IsNullOrWhiteSpace(dto.Text))
            return OperationResult.Error("کامنت خالی است");

        ProductCommentMapper.MapTo(comment, dto);
        await _commentRepository.Update(comment);
        await _commentRepository.SaveChanges();

        return OperationResult.Success();
    }

    public async Task<OperationResult<CommentDto>> GetComment(Guid id)
    {
        var comment = await _commentRepository.GetComment(id);
        if (comment == null)
            return OperationResult<CommentDto>.NotFound("کامنت یافت نشد");

        return OperationResult<CommentDto>.Success(ProductCommentMapper.MapTo(comment));
    }

    public async Task<OperationResult<BasePagination<CommentDto>>> GetComments(CommentPaginationParam p)
    {
        if (p.PageId <= 0) p.PageId = 1;
        if (p.Take <= 0) p.Take = 10;
        if (!await _productRepository.IsProductExist(p.ProductId))
        {
            return OperationResult<BasePagination<CommentDto>>.BadRequest("محصول وجود ندارد");
        }

        var pagedComments = new BasePagination<CommentDto>();
        var count = await _commentRepository.GetCount(p.ProductId);

        pagedComments.GeneratePaging(count, p.Take, p.PageId);

        var comments = await _commentRepository.GetComments(
            pagedComments.Skip,
            pagedComments.Take,
            p.ProductId);

        pagedComments.Data = comments
            .Select(c => ProductCommentMapper.MapTo(c))
            .ToList();

        return OperationResult<BasePagination<CommentDto>>.Success(pagedComments);
    }

    public async Task<OperationResult> ToggleReaction(Guid commentId, Guid userId, ReactionType type)
    {
        if (!Enum.IsDefined(typeof(ReactionType), type))
            return OperationResult.Error("نوع واکنش نامعتبر است");

        var comment = await _commentRepository.GetComment(commentId);
        if (comment == null)
            return OperationResult.NotFound("کامنت یافت نشد");

        var reaction = await _commentRepository.GetCommentReaction(userId, commentId);

        if (reaction == null)
        {
            if (type == ReactionType.Like)
            {
                comment.LikesCount++;
            }
            if (type == ReactionType.Dislike)
            {
                comment.DislikesCount++;
            }

            await _commentRepository.AddReaction(new CommentReaction
            {
                UserId = userId,
                CommentId = commentId,
                Type = type
            });

            await _commentRepository.Update(comment);
            await _commentRepository.SaveChanges();
            return OperationResult.Success();
        }

        if (reaction.Type != type)
        {
            if (type == ReactionType.Like)
            {
                comment.LikesCount++;
                comment.DislikesCount--;
            }
            if (type == ReactionType.Dislike)
            {
                comment.DislikesCount++;
                comment.LikesCount--;
            }
            reaction.Type = type;
            await _commentRepository.UpdateReaction(reaction);
            await _commentRepository.Update(comment);
            await _commentRepository.SaveChanges();
            return OperationResult.Success();
        }

        if (type == ReactionType.Like)
            {
                comment.LikesCount--;
            }
            if (type == ReactionType.Dislike)
            {
                comment.DislikesCount--;
            }

        await _commentRepository.DeleteReaction(reaction.Id);
        await _commentRepository.Update(comment);
        await _commentRepository.SaveChanges();

        return OperationResult.Success();
    }
}
