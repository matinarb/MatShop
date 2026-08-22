using System;

namespace MatShop.Domain.Shared.Exceptions;

public class NullOrEmptyDomainDataException : Exception
{
    public NullOrEmptyDomainDataException()
    {

    }
    public NullOrEmptyDomainDataException(string message) : base(message)
    {

    }
    public static void CheckString(string text,string nameOfField)
    {
        if (String.IsNullOrWhiteSpace(text))
            throw new NullOrEmptyDomainDataException($"{nameOfField} is null or empty");
    }
}
