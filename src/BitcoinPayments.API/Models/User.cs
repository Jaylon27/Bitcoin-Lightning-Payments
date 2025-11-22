public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public decimal BalanceBtc { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Payment> SentPayments { get; } = new List<Payment>();
    public ICollection<Payment> ReceivedPayments { get; } = new List<Payment>();
    public ICollection<TransactionLedger> LedgerEntries { get; } = new List<TransactionLedger>();
    
    public void Debit(decimal amountBtc)
    {
        BalanceBtc -= amountBtc;
    }

    public void Credit(decimal amountBtc)
    {
        BalanceBtc += amountBtc;
    }
}