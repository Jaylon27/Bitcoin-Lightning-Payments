

public interface ILightningRepository
{
    Task<LightningPaymentResult> PayInvoiceAsync(string bolt11Invoice);
    // Task ListChannelsAsync();

    // Task AddInvoiceAsync();

    Task<DecodedInvoice> DecodeInvoiceAsync(string bolt11Invoice);
    
}

public record LightningPaymentResult(
    bool Success,
    string? PaymentHash = null,
    string? FailureReason = null
);
