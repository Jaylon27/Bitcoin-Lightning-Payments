public interface IPaymentRepository
{
    Task AddPaymentAsync(Payment payment);

    Task UpdatePaymentAsync(Payment payment);

    Task<Payment?> GetPaymentByIdAsync(Guid paymentId);
    Task<IEnumerable<Payment>> GetPaymentsByUserAsync(Guid userId);

    // Task MarkPaymentAsCompletedAsync(Guid paymentId);
    Task MarkPaymentAsFailedAsync(Guid paymentId, FailureReason reason);
    Task SaveChangesAsync();

}