namespace Remotra.Application.Settings;

public class BusinessSettings
{
    public const string SectionName = "BusinessSettings";

    // Transaction fees
    public int TransactionFeePercentage { get; set; } = 10;
    public int WithdrawalFeePercentage { get; set; } = 6;

    // Time intervals (in hours)
    public int AutoConfirmationHours { get; set; } = 48;
    public int BoostIntervalHours { get; set; } = 2;
    public int BoostedListingWindowHours { get; set; } = 1;
    public int DisputeDeadlineHours { get; set; } = 72;
    public int ReviewEligibilityDays { get; set; } = 7;
    public int NonKycWithdrawalDelayDays { get; set; } = 2;

    // Online status
    public int OnlineThresholdMinutes { get; set; } = 5;

    // Payment settings
    public int PaymentExpirationMinutes { get; set; } = 30;
    public int DefaultCacheMinutes { get; set; } = 30;

    // Seller limits
    public int MaxListingsPerSeller { get; set; } = 25;

    // Crypto payment tolerance (percentage below expected amount to accept)
    public decimal CryptoPaymentTolerancePercent { get; set; } = 1m;
}
