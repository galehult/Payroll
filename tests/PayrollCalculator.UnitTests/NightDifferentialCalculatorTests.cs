using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Services;
using Xunit;

public class NightDifferentialCalculatorTests
{
    private readonly NightDifferentialCalculator _calculator;

    public NightDifferentialCalculatorTests()
    {
        var rates = new NightDifferentialRates();
        _calculator = new NightDifferentialCalculator(rates);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 83.8658)]
    [InlineData(958.4665, 8.5, 7, 78.9325)]
    [InlineData(958.4665, 9, 7, 74.5474)]
    public void ND_ReturnsNDRate(decimal dailyRate, decimal parameter, decimal ndHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.ND(dailyRate, parameter, ndHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 1199.2812)]
    [InlineData(958.4665, 8.5, 7, 1128.7353)]
    [InlineData(958.4665, 9, 7, 1066.0277)]
    public void RDND_ReturnsRDNDRate(decimal dailyRate, decimal parameter, decimal rdNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDND(dailyRate, parameter, rdNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 360.6230)]
    [InlineData(958.4665, 8.5, 7, 339.4099)]
    [InlineData(958.4665, 9, 7, 320.5538)]
    public void SHND_ReturnsSHNDRate(decimal dailyRate, decimal parameter, decimal shNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.SHND(dailyRate, parameter, shNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 1006.3898)]
    [InlineData(958.4665, 8.5, 7, 947.1904)]
    [InlineData(958.4665, 9, 7, 894.5687)]
    public void LHND_ReturnsLHNDRate(decimal dailyRate, decimal parameter, decimal lhNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.LHND(dailyRate, parameter, lhNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 1383.7860)]
    [InlineData(958.4665, 8.5, 7, 1302.3868)]
    [InlineData(958.4665, 9, 7, 1230.0320)]
    public void RDSHND_ReturnsRDSHNDRate(decimal dailyRate, decimal parameter, decimal rdShNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDSHND(dailyRate, parameter, rdShNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 2398.5624)]
    [InlineData(958.4665, 8.5, 7, 2257.4705)]
    [InlineData(958.4665, 9, 7, 2132.0555)]

    public void RDLHND_ReturnsRDLHNDRate(decimal dailyRate, decimal parameter, decimal rdLhNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDLHND(dailyRate, parameter, rdLhNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 1559.9042)]
    [InlineData(958.4665, 8.5, 7, 1468.1452)]
    [InlineData(958.4665, 9, 7, 1386.5815)]
    public void LHSHND_ReturnsLHSHNDRate(decimal dailyRate, decimal parameter, decimal lhShNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.LHSHND(dailyRate, parameter, lhShNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 7, 2767.5720)]
    [InlineData(958.4665, 8.5, 7, 2604.7737)]
    [InlineData(958.4665, 9, 7, 2460.0640)]
    public void RDLHSHND_ReturnsRDLHSHNDRate(decimal dailyRate, decimal parameter, decimal rdLhShNdHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDLHSHND(dailyRate, parameter, rdLhShNdHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }
}