
using Microsoft.EntityFrameworkCore;

public class PaymentRepository : IPaymentRepository
{
    private readonly DBContext _context;

    public PaymentRepository(DBContext context) => _context = context;
    public async Task AddPaymentAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByUserAsync(Guid userId) => await _context.Payments.Where(p => p.ToUserId == userId || p.FromUserId == userId).ToListAsync();

    public async Task<Payment?> GetPaymentByIdAsync(Guid paymentId) => 
        await _context.Payments
            .Include(p => p.Sender)
            .Include(p => p.Receiver)
            .FirstOrDefaultAsync(p => p.Id == paymentId);

    public async Task<Payment?> SettlePaymentAsync(Guid paymentId) => await _context.Payments.FindAsync(paymentId);
    
    // SettleLightningPaymentAsync();
    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

    public async Task UpdatePaymentAsync(Payment payment) => _context.Payments.Update(payment);

    // public async Task MarkPaymentAsCompletedAsync(Guid paymentId) => await _context.Payments.FindAsync(paymentId);
    public async Task MarkPaymentAsFailedAsync(Guid paymentId, FailureReason reason) => await _context.Payments.FindAsync(paymentId);

    
}