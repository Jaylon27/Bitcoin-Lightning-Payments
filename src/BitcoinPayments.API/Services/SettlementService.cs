public class SettlementService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly PaymentService _paymentService;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUserRepository _userRepository;

    public SettlementService(IPaymentRepository paymentRepository, ILedgerRepository ledgerRepository, PaymentService paymentService, IUserRepository userRepository)
    {
        _paymentRepository = paymentRepository;
        _ledgerRepository = ledgerRepository;
        _paymentService = paymentService;
        _userRepository = userRepository;
    }

    public async Task<Payment> SettlePaymentAsync(Guid paymentId)
    {
        var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);

        if (payment == null)
        {
            throw new Exception("Payment not found");
        }

        if (payment.Status != PaymentStatus.Pending)
        {
            throw new Exception("Only pending payments can be settled");
        }
        
        var sender = await _userRepository.GetUserByIdAsync(payment.FromUserId);
        var receiver = await _userRepository.GetUserByIdAsync(payment.ToUserId);



        if (sender == null || receiver == null)
        {
            throw new Exception("Sender or receiver not found");
        }

        var senderBalanceBefore = sender.BalanceBtc;
        var receiverBalanceBefore = receiver.BalanceBtc;

        sender.Debit(payment.AmountBtc);
        receiver.Credit(payment.AmountBtc);

        await _userRepository.UpdateUserAsync(sender);
        await _userRepository.UpdateUserAsync(receiver);
        await _userRepository.SaveChangesAsync();

        await _ledgerRepository.AddEntryAsync(new TransactionLedger
        {
            Id = Guid.NewGuid(),
            UserId = payment.FromUserId,
            PaymentId = payment.Id,
            TransactionType = TransactionType.Debit,
            AmountBtc = payment.AmountBtc,
            BalanceBefore = senderBalanceBefore,
            BalanceAfter = sender.BalanceBtc,
            CreatedAt = DateTime.UtcNow,
            
        });

        await _ledgerRepository.SaveChangesAsync();

        await _ledgerRepository.AddEntryAsync(new TransactionLedger
        {
            Id = Guid.NewGuid(),
            UserId = payment.ToUserId,
            PaymentId = payment.Id,
            TransactionType = TransactionType.Credit,
            AmountBtc = payment.AmountBtc,
            BalanceBefore = receiverBalanceBefore,
            BalanceAfter = receiver.BalanceBtc, 
            CreatedAt = DateTime.UtcNow,
        });

        await _ledgerRepository.SaveChangesAsync();
        await _paymentService.MarkPaymentAsCompletedAsync(paymentId);

        return payment;
    }
}