using System;
using MatShop.Domain.ProductAgg;
using MatShop.Domain.ProductCommentAgg;

namespace MatShop.Domain.Repository;

public interface ICommentRepository
{
    Task<List<ProductComment>> GetComments(int skip,int take,Guid pid);
    Task<ProductComment?> GetComment(Guid cid);
    Task<CommentReaction?> GetCommentReaction(Guid uid,Guid cid);
    Task<int> GetCount(Guid pid);
    Task<bool> IsExist(Guid id);
    Task<ProductComment> Add(ProductComment c);
    Task Update(ProductComment c);
    Task<bool> Delete(Guid cid);
    
    Task<CommentReaction> AddReaction(CommentReaction cr);
    Task UpdateReaction(CommentReaction cr);
    Task<bool> DeleteReaction(Guid id);
    Task SaveChanges();
}
