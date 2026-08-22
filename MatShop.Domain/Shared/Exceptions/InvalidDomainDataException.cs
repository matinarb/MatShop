using System;

namespace MatShop.Domain.Shared.Exceptions;

public class InvalidDomainDataException : Exception
{
    public InvalidDomainDataException()
    {

    }

    public InvalidDomainDataException(string message) : base(message)
    {

    }
}
