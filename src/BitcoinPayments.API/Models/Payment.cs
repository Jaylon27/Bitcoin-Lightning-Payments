public class Payment
{
    public Guid Id { get; set; }
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public decimal AmountBtc { get; set; }
    public PaymentStatus Status { get; set; }
    public string? LightningPaymentHash { get; set; }
    public string? Reference { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SettledAt { get; set; }
    public FailureReason? FailureReason { get; set; }
    public string TraceId { get; set; }
    public User Sender { get; set; }
    public User Receiver { get; set; }
    public Invoice LightningInvoice { get; set; }
    public ICollection<TransactionLedger> LedgerEntries { get; } = new List<TransactionLedger>();

    public void MarkCompleted()
    {
        Status = PaymentStatus.Completed;
        SettledAt = DateTime.UtcNow;
    }

    public void MarkFailed(FailureReason reason)
    {
        Status = PaymentStatus.Failed;
        FailureReason = reason;
    }
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed
}

public enum FailureReason
{
    InsufficientFunds,
    InvalidAmount,
    InvalidCurrency,
    InvalidPaymentMethod,

}

public enum PaymentType
{
    Lightning,
    OnChain,
    Fiat,  // Internal
}

