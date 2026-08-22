namespace MatShop.Contract;

public interface IZarinPalService
{
    Task<string> RequestPaymentAsync(long amount, string description, string callbackUrl, object? metadata = null);
    Task<(bool IsSuccess, string? RefId, string? Message)> VerifyPaymentAsync(string authority, long amount);
}

