using System;

namespace MatShop.Domain.Shared.Exceptions;

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException():base("product not found")
    {
        
    }
}
