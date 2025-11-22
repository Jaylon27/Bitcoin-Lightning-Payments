public class CreatePaymentRequest
{
    public Guid FromUserId { get; set; }
    public Guid ToUserId { get; set; }
    public decimal AmountBtc { get; set; }
}
