using System;

namespace MatShop.Domain.OrderAgg;

public enum OrderStatusType
{
    Pending,
    Checkout,
    Finally,
    Cancelled,
    Rejected
}

