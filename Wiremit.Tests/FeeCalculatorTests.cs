using Wiremit.Api;
using Xunit;

namespace Wiremit.Tests;

public class FeeCalculatorTests
{
    [Theory]
    [InlineData(2.00, 2.00)]     // Below $10 transfer min, still hits $2.00 fee floor in fee calc
    [InlineData(10.00, 2.00)]    // 3% = 0.30 -> min fee 2.00
    [InlineData(30.00, 2.00)]    // 3% = 0.90 -> min fee 2.00
    [InlineData(50.00, 2.00)]    // 3% = 1.50 -> min fee 2.00
    [InlineData(66.67, 2.00)]    // 3% = 2.0001 -> rounds to 2.00
    [InlineData(100.00, 3.00)]   // 3% = 3.00
    [InlineData(1000.00, 30.00)] // 3% = 30.00
    public void CalculateFee_ReturnsExpectedFee_ForBriefCases(double amountDouble, double expectedFeeDouble)
    {
        decimal amount = Convert.ToDecimal(amountDouble);
        decimal expectedFee = Convert.ToDecimal(expectedFeeDouble);

        decimal actualFee = FeeCalculator.CalculateFee(amount);

        Assert.Equal(expectedFee, actualFee);
    }

    [Theory]
    [InlineData(66.66, 2.00)]    // 1.9998 -> 2.00
    [InlineData(67.00, 2.01)]    // 2.01
    [InlineData(250.00, 7.50)]   // 7.50
    [InlineData(0.00, 2.00)]     // 0 -> min fee 2.00
    public void CalculateFee_HandlesRoundingAndBoundaries(double amountDouble, double expectedFeeDouble)
    {
        decimal amount = Convert.ToDecimal(amountDouble);
        decimal expectedFee = Convert.ToDecimal(expectedFeeDouble);

        decimal actualFee = FeeCalculator.CalculateFee(amount);

        Assert.Equal(expectedFee, actualFee);
    }

    [Fact]
    public void CalculateFee_ThrowsArgumentOutOfRangeException_ForNegativeAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FeeCalculator.CalculateFee(-10.00m));
    }

    [Theory]
    [InlineData(9.99, false)]
    [InlineData(10.00, true)]
    [InlineData(500.00, true)]
    [InlineData(1000.00, true)]
    [InlineData(1000.01, false)]
    public void IsValidAmount_EnforcesAllowedTransferBounds(double amountDouble, bool expectedValid)
    {
        decimal amount = Convert.ToDecimal(amountDouble);

        bool actualValid = FeeCalculator.IsValidAmount(amount);

        Assert.Equal(expectedValid, actualValid);
    }
}