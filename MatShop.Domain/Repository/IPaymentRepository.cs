using MatShop.Domain.OrderAgg;

namespace MatShop.Domain.Repository;

public interface IPaymentRepository
{
    // Queries
    Task<List<Payment>> GetPayments(int skip, int take, Guid? uid, Guid? oid, PaymentStatus? type);
    Task<Payment?> GetPaymentById(Guid id);
    Task<Payment?> GetPaymentByAuthority(string authority);
    Task<bool> IsPaymentExist(Guid id);
    Task<int> GetPaymentsCount(Guid? uid, Guid? oid, PaymentStatus? type);

    // Order
    Task Update(Payment p);
    Task Remove(Guid id);
    Task<Payment> Add(Payment p);


    Task Save();
}
