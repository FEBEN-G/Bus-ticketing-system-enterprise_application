using Microsoft.EntityFrameworkCore;
using Payment.Domain.Entities;
using Payment.Domain.Repositories;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _context;

    public PaymentRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public Task<PaymentEntity?> GetByIdAsync(Guid id) =>
        _context.Payments.FirstOrDefaultAsync(p => p.Id == id);

    public Task<PaymentEntity?> GetByBookingIdAsync(Guid bookingId) =>
        _context.Payments
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync(p => p.BookingId == bookingId);

    public async Task<IReadOnlyList<PaymentEntity>> ListByStatusAsync(string status) =>
        await _context.Payments
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.ReceiptUploadedAtUtc ?? p.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(PaymentEntity payment) =>
        await _context.Payments.AddAsync(payment);

    public Task SaveChangesAsync() => _context.SaveChangesAsync();
}
