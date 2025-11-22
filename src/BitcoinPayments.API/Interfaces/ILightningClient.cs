

public interface ILightningClient
{
    Task<LightningPaymentResult> SendPaymentAsync(Payment payment);
}

public record LightningPaymentResult(
    bool Success,
    string? PaymentHash = null,
    string? FailureReason = null
);
