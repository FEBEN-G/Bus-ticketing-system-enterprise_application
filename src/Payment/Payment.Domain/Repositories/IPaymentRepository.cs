using Payment.Domain.Entities;

namespace Payment.Domain.Repositories;

public interface IPaymentRepository
{
    Task<PaymentEntity?> GetByIdAsync(Guid id);
    Task<PaymentEntity?> GetByBookingIdAsync(Guid bookingId);
    Task<IReadOnlyList<PaymentEntity>> ListByStatusAsync(string status);
    Task AddAsync(PaymentEntity payment);
    Task SaveChangesAsync();
}
