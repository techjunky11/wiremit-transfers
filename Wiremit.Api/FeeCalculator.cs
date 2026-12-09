namespace Wiremit.Api;

public static class FeeCalculator
{
    public const decimal FeeRate = 0.03m;
    public const decimal MinimumFee = 2.00m;
    public const decimal MinTransferAmount = 10.00m;
    public const decimal MaxTransferAmount = 1000.00m;

    public static bool IsValidAmount(decimal amount) =>
        amount >= MinTransferAmount && amount <= MaxTransferAmount;

    public static decimal CalculateFee(decimal amount)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        decimal rawFee = Math.Round(amount * FeeRate, 2, MidpointRounding.AwayFromZero);
        return Math.Max(MinimumFee, rawFee);
    }

    public static decimal CalculateTotal(decimal amount, decimal fee) => amount + fee;
}