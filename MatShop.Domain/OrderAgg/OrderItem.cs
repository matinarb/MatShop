using System;
using MatShop.Domain.ProductAgg;
using MatShop.Domain.Shared;
using MatShop.Domain.Shared.Exceptions;
using MatShop.Domain.Shared.Services;
using MatShop.Domain.Shared.ValueObject;

namespace MatShop.Domain.OrderAgg;

public class OrderItem : BaseEntity
{

    public Order? Order { get; set; }
    public Product? Product { get; set; }
    public required Money Price { get; set; }
    public int Quantity { get; set; }


    #region Relation
    public Guid ProductId { get; set; }
    public Guid OrderId { get; set; }
    #endregion
}
