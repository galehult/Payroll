using PayrollCalculator.Core.Services;
using Xunit;

namespace PayrollCalculator.UnitTests;

public class AttendanceCalculatorTests
{
    private readonly AttendanceCalculator _calculator = new();


    [Theory]
    [InlineData("Monthly", 958.4665, 1, 958.4665)]
    [InlineData("Semi-Monthly", 958.4665, 2, 1916.9330)]
    public void Absence_MonthlyAndSemiMonthly_ReturnsAbsenceAmount(string paymentScheme, decimal dailyRate, decimal parameter, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Absence(paymentScheme, dailyRate, parameter), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Daily", 958.4665, 1, 0)]
    public void Absence_Daily_ReturnsZero(string paymentScheme, decimal dailyRate, decimal parameter, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Absence(paymentScheme, dailyRate, parameter), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Monthly", 958.4665, 8, 30, 59.9042)]
    [InlineData("Semi-Monthly", 958.4665, 8, 30, 59.9042)]
    public void Undertime_MonthlyAndSemiMonthly_ReturnsUndertimeAmount(string paymentScheme, decimal dailyRate, decimal parameter, decimal undertime, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Undertime(paymentScheme, dailyRate, parameter, undertime), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Daily", 958.4665, 8, 30, 0)]
    public void Undertime_Daily_ReturnsZero(string paymentScheme, decimal dailyRate, decimal parameter, decimal undertime, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Undertime(paymentScheme, dailyRate, parameter, undertime), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Monthly", 958.4665, 8, 30, 59.9042)]
    [InlineData("Semi-Monthly", 958.4665, 8, 30, 59.9042)]
    public void Tardy_MonthlyAndSemiMonthly_ReturnsTardyAmount(string paymentScheme, decimal dailyRate, decimal parameter, decimal tardy, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Tardy(paymentScheme, dailyRate, parameter, tardy), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Daily", 958.4665, 8, 30, 0)]
    public void Tardy_Daily_ReturnsZero(string paymentScheme, decimal dailyRate, decimal parameter, decimal tardy, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Tardy(paymentScheme, dailyRate, parameter, tardy), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }
}