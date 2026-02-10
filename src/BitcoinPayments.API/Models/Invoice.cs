public class Invoice
{
    public string Value { get; set; }
    public string Memo { get; set; }
    public string Expiry { get; set; }
    public string? DescriptionHash { get; set; } 
    public bool? Private { get; set; }
    public string? FallbackAddr { get; set; }
    public string? CltvExpiry { get; set; }
    // public RouteHint[]? RouteHints { get; set; }
    
}

public class DecodedInvoice
{
    public string Destination { get; set; }
    public string PaymentHash { get; set; }
    public string NumSatoshis { get; set; }
    public string Timestamp { get; set; }  // or AmountMsat for millisats
    public string Expiry { get; set; }
    public string Description { get; set; }  // Node pubkey
    public string DescriptionHash { get; set; }
    public string FallbackAddr { get; set; }
    public string CltvExpiry { get; set; }
    // public RouteHint[] RouteHints { get; set; }
    public string PaymentAddr { get; set; } 
    public string NumMsat { get; set; }
    // public FeaturesEntry[] Features { get; set; }

    // public BlindPaymentPath[] BlindedPaths { get; set; }
}