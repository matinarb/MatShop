using System;

namespace MatShop.Application.Utilities;

public class BasePagination<T>
{
    public List<T> Data { get; set; } = new List<T>();
    public int EntityCount { get; set; }
    public int PageId { get; set; }
    public int Take { get; set; }
    public int PageCount { get; set; }
    public int Skip { get; set; }
    public void GeneratePaging(int count, int take, int pageId)
    {
        EntityCount = count;
        var pageCount = (int)Math.Ceiling(EntityCount / (double)take);
        PageCount = pageCount;
        PageId = pageId;
        PageId = (pageId > PageCount) ? PageCount : pageId;
        PageId = (pageId < 1) ? 1 : pageId;
        Take = take;
        Skip = (PageId - 1) * take;
    }
}
