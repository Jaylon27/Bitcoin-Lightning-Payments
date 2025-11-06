public class TransactionLedger
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PaymentId { get; set; }
    public TransactionType TransactionType { get; set; }
    public decimal AmountBtc { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public DateTime CreatedAt { get; set; }

}

public enum TransactionType
{
    Deposit,
    Credit
}