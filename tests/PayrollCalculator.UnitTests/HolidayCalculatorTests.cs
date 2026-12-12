using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Services;
using Xunit;

namespace PayrollCalculator.UnitTests;

public class HolidayCalculatorTests
{
    private readonly HolidayCalculator _calculator;

    public HolidayCalculatorTests()
    {
        var rates = new HolidayRates();
        _calculator = new HolidayCalculator(rates);
    }

    [Theory]
    [InlineData("Monthly", 958.4665, 8, 8, 287.5400)]
    [InlineData("Monthly", 958.4665, 8.5, 8, 270.6258) ]
    [InlineData("Monthly", 958.4665, 9, 8, 255.5911)]
    [InlineData("Semi-Monthly", 958.4665, 8, 8, 287.5400)]
    [InlineData("Semi-Monthly", 958.4665, 8.5, 8, 270.6258)]
    [InlineData("Semi-Monthly", 958.4665, 9, 8, 255.5911)]

    public void SHREG_MonthlyAndSemiMonthly_ReturnsShregRate(string paymentScheme, decimal dailyRate, decimal parameter, decimal shregHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.SHReg(paymentScheme, dailyRate, parameter, shregHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Daily", 958.4665, 8, 8, 1246.0065)]
    [InlineData("Daily", 958.4665, 8.5, 8, 1172.7120)]
    [InlineData("Daily", 958.4665, 9, 8, 1107.5613)]
    public void SHREG_Daily_ReturnsShregRate(string paymentScheme, decimal dailyRate, decimal parameter, decimal shregHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.SHReg(paymentScheme, dailyRate, parameter, shregHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SHREG_InvalidPaymentScheme_ThrowArgumentException()
    {
        string paymentScheme = "Weekly";

        Action act = () => _calculator.SHReg(paymentScheme, 958.4665m, 8m, 8m);

        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData("Monthly", 958.4665, 8, 8, 958.4665)]
    [InlineData("Monthly", 958.4665, 8.5, 8, 902.0861)]
    [InlineData("Monthly", 958.4665, 9, 8, 851.9702)]
    [InlineData("Semi-Monthly", 958.4665, 8, 8, 958.4665)]
    [InlineData("Semi-Monthly", 958.4665, 8.5, 8, 902.0861)]
    [InlineData("Semi-Monthly", 958.4665, 9, 8, 851.9702)]
    public void LHREG_MonthyAndSemiMonthly_ReturnsLHRegRate(string paymentScheme, decimal dailyRate, decimal parameter, decimal lhRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.LHReg(paymentScheme, dailyRate, parameter, lhRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Daily", 958.4665, 8, 8, 1916.9330)]
    [InlineData("Daily", 958.4665, 8.5, 8, 1804.1722)]
    [InlineData("Daily", 958.4665, 9, 8, 1703.9404)]
    public void LHREG_Daily_ReturnLHRegRate(string paymentScheme, decimal dailyRate, decimal parameter, decimal lhRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.LHReg(paymentScheme, dailyRate, parameter, lhRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void LHREG_InvalidPaymentScheme_ThrowArgumentException()
    {
        string paymentScheme = "Weekly";

        Action act = () => _calculator.LHReg(paymentScheme, 958.4665m, 8m, 8m);

        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(958.4665, 8, 8, 1437.6998)]
    [InlineData(958.4665, 8.5, 8, 1353.1292)]
    [InlineData(958.4665, 9, 8, 1277.9553)]
    public void RDSHREG_ReturnsRDSHRegRates(decimal dailyRate, decimal parameter, decimal rdShRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDSHReg(dailyRate, parameter, rdShRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 8, 2492.0129)]
    [InlineData(958.4665, 8.5, 8, 2345.4239)]
    [InlineData(958.4665, 9, 8, 2215.1226)]
    public void RDLHREG_ReturnsRDLHRegRates(decimal dailyRate, decimal parameter, decimal rdSHRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDLHReg(dailyRate, parameter, rdSHRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 8, 1533.5464)]
    [InlineData(958.4665, 8.5, 8, 1443.3378)]
    [InlineData(958.4665, 9, 8, 1363.1524)]
    public void LHSHREG_ReturnsLSHSRegRates(decimal dailyRate, decimal parameter, decimal lhShRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.LHSHReg(dailyRate, parameter, lhShRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 8, 2875.3995)]
    [InlineData(958.4665, 8.5, 8, 2706.2584)]
    [InlineData(958.4665, 9, 8, 2555.9107)]
    public void RDLHSHREG_ReturnsRDLHSHReg(decimal dailyRate, decimal parameter, decimal rdLhShRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDLHSHReg(dailyRate, parameter, rdLhShRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }
}