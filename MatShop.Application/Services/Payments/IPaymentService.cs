using MatShop.Application.Utilities;

namespace MatShop.Application.Services.Payments;

public interface IPaymentService
{
    Task<OperationResult<string>> StartPaymentAsync(Guid orderId, Guid userId, string callbackUrl);
    Task<OperationResult> VerifyPaymentAsync(string authority, string status);
}
