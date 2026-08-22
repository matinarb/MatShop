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

    public async Task<ProductComment> Add(ProductComment comment)
    {
        await context.ProductComments.AddAsync(comment);
        return comment;
    }

    public async Task Update(ProductComment comment)
    {
        context.ProductComments.Update(comment);
        // return Task.CompletedTask;
    }

    public async Task<bool> Delete(Guid commentId)
    {
        var comment = await context.ProductComments.FindAsync(commentId);
        if (comment == null)
            return false;

        context.ProductComments.Remove(comment);
        return true;
    }

    public async Task<CommentReaction> AddReaction(CommentReaction reaction)
    {
        await context.CommentReactions.AddAsync(reaction);
        return reaction;
    }

    public Task UpdateReaction(CommentReaction reaction)
    {
        context.CommentReactions.Update(reaction);
        return Task.CompletedTask;
    }

    public async Task<bool> DeleteReaction(Guid id)
    {
        var reaction = await context.CommentReactions.FindAsync(id);
        if (reaction == null)
            return false;

        context.CommentReactions.Remove(reaction);
        return true;
    }

    public Task SaveChanges()
    {
        return context.SaveChangesAsync();
    }
}
