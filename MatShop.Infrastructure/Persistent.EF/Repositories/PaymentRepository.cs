using MatShop.Domain.OrderAgg;
using MatShop.Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace MatShop.Infrastructure.Persistent.EF.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _db;
    private readonly DbSet<Payment> _payments;

    public PaymentRepository(AppDbContext db)
    {
        _db = db;
        _payments = db.Set<Payment>();
    }

    public async Task<List<Payment>> GetPayments(int skip, int take, Guid? uid, Guid? oid, PaymentStatus? type)
    {
        var query = BuildQuery(uid, oid, type);

        return await query
            .OrderByDescending(p => p.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Payment?> GetPaymentById(Guid id)
    {
        return await _payments
            .AsNoTracking()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
    public async Task<Payment?> GetPaymentByAuthority(string authority)
    {
        return await _payments
            .AsNoTracking()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Authority == authority);
    }

    public async Task<bool> IsPaymentExist(Guid id)
    {
        return await _payments.AnyAsync(p => p.Id == id);
    }

    public async Task<int> GetPaymentsCount(Guid? uid, Guid? oid, PaymentStatus? type)
    {
        var query = BuildQuery(uid, oid, type);
        return await query.CountAsync();
    }

    public Payment Add(Payment p)
    {
        _payments.Add(p);
        return p;
    }

    public void Update(Payment p)
    {
        _payments.Update(p);
    }

    public void Remove(Payment payment)
    {
        _payments.Remove(payment);
    }

    public async Task SaveChanges()
    {
        await _db.SaveChangesAsync();
    }

    private IQueryable<Payment> BuildQuery(Guid? uid, Guid? oid, PaymentStatus? type)
    {
        var query = _payments.AsNoTracking().AsQueryable();

        if (uid.HasValue)
            query = query.Where(p => p.UserId == uid.Value);

        if (oid.HasValue)
            query = query.Where(p => p.OrderId == oid.Value);

        if (type.HasValue)
            query = query.Where(p => p.Status == type.Value);

        return query;
    }

}
