using PayrollCalculator.Core.Services;
using Xunit;

namespace PayrollCalculator.UnitTests;

public class BasicPayCalculatorTests
{
    private readonly BasicPayCalculator _calculator = new();

    [Theory]
    [InlineData("Monthly", 25000, 958.4665, 8, 80, 12500)]
    [InlineData("Semi-Monthly", 25000, 958.4665, 8, 80, 12500)]
    public void BasicPay_MonthlyAndSemiMonthly_ReturnHalfMonthlyRate(string paymentScheme, decimal monthlyRate, decimal dailyRate, decimal parameter, decimal regHours, decimal expected)
    {
        decimal actual = _calculator.BasicPay(paymentScheme, monthlyRate, dailyRate, parameter, regHours);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(8, 8, 1000)]
    [InlineData(8.5, 8.5, 1000)]
    [InlineData(9, 9, 1000)]
    public void BasicPay_Daily_ReturnsCalculatedDailyPay(decimal parameter, decimal regHours, decimal expected)
    {
        decimal dailyRate = 1000;
        
        decimal actual = _calculator.BasicPay("Daily", 0, dailyRate, parameter, regHours);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void BasicPay_InvalidPaymentScheme_ThrowasArgumentException()
    {
        string paymentScheme = "Weekly";

        Action act =() => _calculator.BasicPay(paymentScheme, 25000, 1000, 8, 8);

        Assert.Throws<ArgumentException>(act);
    }
}