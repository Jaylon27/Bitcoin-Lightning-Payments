public class ValidationService
{
    public void ValidateAmount(decimal amount, User sender)
    {
        if (amount <= 0)
        {
            throw new Exception("Amount must be greater than 0");
        }

        if (sender.BalanceBtc < amount)
        {
            throw new Exception("Sender does not have enough balance");
        }

        if (amount < 0.00001m || amount > 1.0m)
        {
            throw new ArgumentException("Invalid amount. Must be between 0.00001 and 1 BTC.");
        }

        if (Decimal.Round(amount, 8) != amount)
        {
            throw new ArgumentException("Invalid precision. Bitcoin supports up to 8 decimal places.");
        }
    }

    public void ValidateSelfPayment(User sender, User receiver)
    {
        if (sender == receiver)
        {
            throw new Exception("Sender and receiver cannot be the same");
        }

    }

    // public Task ValidateIdempotencyKey(string idempotencyKey, IPaymentRepository payments)
    // {

    // }

    public void ValidatePaymentStatus(Payment payment)
    {
        if (payment.Status != PaymentStatus.Pending)
        {
            throw new Exception("Only pending payments can be settled");

        }
    }

    public void ValidatePaymentExists(Payment payment)
    {
        if (payment == null)
        {
            throw new Exception("Payment not found");
        }
    }

    public void ValidateSenderExists(User sender)
    {
        if (sender == null)
        {
            throw new Exception("Sender not found");
        }
    }

    public void ValidateReceiverExists(User receiver)
    {
        if (receiver == null)
        {
            throw new Exception("Receiver not found");
        }
    }
}