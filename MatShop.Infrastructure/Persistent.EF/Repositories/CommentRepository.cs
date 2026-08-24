using MatShop.Domain.ProductCommentAgg;
using MatShop.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class CommentRepository(AppDbContext context) : ICommentRepository
{
    public async Task<List<ProductComment>> GetComments(int skip, int take, Guid productId)
    {
        return await context.ProductComments
            .AsNoTracking()
            .Include(comment => comment.User)
            .Where(comment => comment.ProductId == productId)
            .OrderByDescending(comment => comment.CreationDate)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<ProductComment?> GetComment(Guid commentId)
    {
        return await context.ProductComments
            .Include(comment => comment.User)
            .FirstOrDefaultAsync(comment => comment.Id == commentId);
    }

    public async Task<CommentReaction?> GetCommentReaction(Guid userId, Guid commentId)
    {
        return await context.CommentReactions
            .FirstOrDefaultAsync(reaction =>
                reaction.UserId == userId &&
                reaction.CommentId == commentId);
    }

    public async Task<int> GetCount(Guid productId)
    {
        return await context.ProductComments.CountAsync(comment => comment.ProductId == productId);
    }

    public async Task<bool> IsExist(Guid id)
    {
        return await context.ProductComments.AnyAsync(comment => comment.Id == id);
    }

    public ProductComment Add(ProductComment comment)
    {
        context.ProductComments.Add(comment);
        return comment;
    }

    public void Update(ProductComment comment)
    {
        context.ProductComments.Update(comment);
    }

    public void Delete(ProductComment comment)
    {
        context.ProductComments.Remove(comment);
    }

    public CommentReaction AddReaction(CommentReaction reaction)
    {
        context.CommentReactions.Add(reaction);
        return reaction;
    }

    public void UpdateReaction(CommentReaction reaction)
    {
        context.CommentReactions.Update(reaction);
    }

    public void DeleteReaction(CommentReaction reaction)
    {
        context.CommentReactions.Remove(reaction);
    }

    public async Task SaveChanges()
    {
        await context.SaveChangesAsync();
    }
}
