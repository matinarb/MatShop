using MatShop.Application.Utilities;
using MatShop.Contract;
using MatShop.Domain.OrderAgg;
using MatShop.Domain.Repository;

namespace MatShop.Application.Services.Payments;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IZarinPalService _zarinPalService;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IZarinPalService zarinPalService)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _zarinPalService = zarinPalService;
    }

    public async Task<OperationResult<string>> StartPaymentAsync(
        Guid orderId,
        Guid userId,
        string callbackUrl)
    {
        if (orderId == Guid.Empty)
            return OperationResult<string>.BadRequest(
                "شناسه سفارش نامعتبر است.");

        if (userId == Guid.Empty)
            return OperationResult<string>.Unauthorized(
                "کاربر احراز هویت نشده است.");

        if (string.IsNullOrWhiteSpace(callbackUrl))
            return OperationResult<string>.BadRequest(
                "آدرس بازگشت نامعتبر است.");

        var order = await _orderRepository.GetOrderById(orderId);

        if (order == null)
            return OperationResult<string>.NotFound(
                "سفارش پیدا نشد.");

        if (order.UserId != userId)
            return OperationResult<string>.Forbidden(
                "این سفارش متعلق به شما نیست.");

        if (order.Status == OrderStatusType.Finally)
            return OperationResult<string>.BadRequest(
                "این سفارش قبلاً نهایی شده است.");

        if (order.Status == OrderStatusType.Cancelled ||
            order.Status == OrderStatusType.Rejected)
            return OperationResult<string>.BadRequest(
                "برای این سفارش امکان پرداخت وجود ندارد.");

        if (order.TotalPrice! == null! ||
            order.TotalPrice.RialValue <= 0)
            return OperationResult<string>.BadRequest(
                "مبلغ سفارش نامعتبر است.");

        // جلوگیری از پرداخت مجدد موفق
        var existingVerified =
            await _paymentRepository.GetPayments(
                0,
                1,
                userId,
                orderId,
                PaymentStatus.Verified);

        if (existingVerified.Any())
            return OperationResult<string>.BadRequest(
                "این سفارش قبلاً پرداخت شده است.");

        var amount = order.TotalPrice.RialValue;

        var payment = new Payment
        {
            OrderId = order.Id,
            UserId = userId,
            Amount = amount,
            Status = PaymentStatus.Pending
        };

        payment = _paymentRepository.Add(payment);
        await _paymentRepository.SaveChanges();

        try
        {
            var authority =
                await _zarinPalService.RequestPaymentAsync(
                    amount,
                    $"پرداخت سفارش شماره {order.Id}",
                    callbackUrl,
                    new
                    {
                        order_id = order.Id,
                        payment_id = payment.Id
                    });

            if (string.IsNullOrWhiteSpace(authority))
            {
                payment.Status = PaymentStatus.Failed;
                _paymentRepository.Update(payment);
                await _paymentRepository.SaveChanges();

                return OperationResult<string>.Error(
                    "Authority از زرین‌پال دریافت نشد.");
            }

            payment.Authority = authority;
            payment.Status = PaymentStatus.Redirected;

            _paymentRepository.Update(payment);
            await _paymentRepository.SaveChanges();

            return OperationResult<string>.Success(authority);
        }
        catch (Exception ex)
        {
            payment.Status = PaymentStatus.Failed;

            _paymentRepository.Update(payment);
            await _paymentRepository.SaveChanges();

            return OperationResult<string>.Error(ex.Message);
        }
    }

    public async Task<OperationResult> VerifyPaymentAsync(
        string authority,
        string status)
    {

        if (string.IsNullOrWhiteSpace(authority))
            return OperationResult.BadRequest(
                "Authority نامعتبر است.");

        var payment =
            await _paymentRepository.GetPaymentByAuthority(authority);

        if (payment == null)
            return OperationResult.NotFound(
                "پرداخت پیدا نشد.");

        // idempotency: پاسخ مکرر زرین‌پال را بی‌خطر می‌کند
        if (payment.Status == PaymentStatus.Verified)
            return OperationResult.Success(
                "پرداخت قبلاً تأیید شده است.");

        if (!string.Equals(
                status,
                "OK",
                StringComparison.OrdinalIgnoreCase))
        {
            payment.Status = PaymentStatus.Failed;

            _paymentRepository.Update(payment);
            await _paymentRepository.SaveChanges();

            return OperationResult.BadRequest(
                "پرداخت توسط کاربر لغو شد یا ناموفق بود.");
        }

        if (payment.Status != PaymentStatus.Redirected)
            return OperationResult.BadRequest(
                "وضعیت پرداخت برای تأیید معتبر نیست.");

        if (!string.Equals(
                payment.Authority,
                authority,
                StringComparison.Ordinal))
            return OperationResult.BadRequest(
                "Authority معتبر نیست.");

        var order =
            await _orderRepository.GetOrderById(payment.OrderId);

        if (order == null)
            return OperationResult.NotFound(
                "سفارش مرتبط با پرداخت پیدا نشد.");

        if (order.UserId != payment.UserId)
            return OperationResult.Forbidden(
                "پرداخت متعلق به این سفارش نیست.");

        if (order.Status == OrderStatusType.Cancelled ||
            order.Status == OrderStatusType.Rejected)
            return OperationResult.BadRequest(
                "این سفارش قابل نهایی‌سازی نیست.");

        if (order.Status == OrderStatusType.Finally)
            return OperationResult.BadRequest(
                "سفارش قبلاً نهایی شده است.");

        // verify با مبلغ ذخیره‌شده در Payment (نه ورودی کاربر)
        var (isSuccess, refId, message) =
            await _zarinPalService.VerifyPaymentAsync(
                authority,
                payment.Amount);

        if (!isSuccess)
        {
            payment.Status = PaymentStatus.Failed;

            _paymentRepository.Update(payment);
            await _paymentRepository.SaveChanges();

            return OperationResult.BadRequest(
                message ?? "پرداخت تأیید نشد.");
        }

        var now = DateTime.UtcNow;

        payment.Status = PaymentStatus.Verified;
        payment.RefId = refId;
        payment.VerifiedAt = now;

        order.Status = OrderStatusType.Finally;
        order.FinalizedAt = now;
        order.Authority = authority;

        _paymentRepository.Update(payment);
        _orderRepository.Update(order);

        await _paymentRepository.SaveChanges();
        await _orderRepository.SaveChanges();

        return OperationResult.Success(
            $"پرداخت موفق بود. RefId: {refId}");
    }
}
