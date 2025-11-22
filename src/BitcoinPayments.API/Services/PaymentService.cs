public class PaymentService
{
    private readonly IUserRepository _userRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ValidationService _validationService;

    public PaymentService(IUserRepository userRepository, IPaymentRepository paymentRepository, ValidationService validationService)
    {
        _userRepository = userRepository;
        _paymentRepository = paymentRepository;
        _validationService = validationService;
    }

    public async Task<Payment> CreatePaymentAsync(Guid fromUserId, Guid toUserId, decimal amount)
    {
        var sender = await _userRepository.GetUserByIdAsync(fromUserId);
        _validationService.ValidateSenderExists(sender);

        var receiver = await _userRepository.GetUserByIdAsync(toUserId);
        _validationService.ValidateReceiverExists(receiver);

        _validationService.ValidateSelfPayment(sender, receiver);

        _validationService.ValidateAmount(amount, sender);

        var payment = new Payment
        {
            FromUserId = sender.Id,
            ToUserId = receiver.Id,
            AmountBtc = amount,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            TraceId = Guid.NewGuid().ToString(),
        };

        await _paymentRepository.AddPaymentAsync(payment);
        await _paymentRepository.SaveChangesAsync();

        return payment;
    }

    public async Task MarkPaymentAsCompletedAsync(Guid paymentId)
    {
        var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);

        _validationService.ValidatePaymentExists(payment);

        _validationService.ValidatePaymentStatus(payment);

        payment.Status = PaymentStatus.Completed;
        payment.SettledAt = DateTime.UtcNow;

        await _paymentRepository.UpdatePaymentAsync(payment);
        await _paymentRepository.SaveChangesAsync();
    }

    public async Task MarkPaymentAsFailedAsync(Guid paymentId, FailureReason reason)
    {
        var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);

        _validationService.ValidatePaymentExists(payment);

        _validationService.ValidatePaymentStatus(payment);

        payment.MarkFailed(reason);
        var sender = await _userRepository.GetUserByIdAsync(payment.FromUserId);
        _validationService.ValidateSenderExists(sender);

        // sender.Credit(payment.AmountBtc);
        payment.SettledAt = DateTime.UtcNow;

        await _paymentRepository.UpdatePaymentAsync(payment);
        await _userRepository.UpdateUserAsync(sender);
        await _paymentRepository.SaveChangesAsync();
    }

    public async Task<Payment> GetPaymentByIdAsync(Guid paymentId)
    {
        var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);

        _validationService.ValidatePaymentExists(payment);

        return payment;
    }

    public async Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(Guid userId)
    {
        var payments = await _paymentRepository.GetPaymentsByUserAsync(userId);

        return payments;
    }
}