using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Services;
using Xunit;

public class OvertimeCalculatorTests
{
    private readonly OvertimeCalculator _calculator;

    public OvertimeCalculatorTests()
    {
        var rates = new OvertimeRates();
        _calculator = new OvertimeCalculator(rates);
    }

    [Theory]
    [InlineData(958.4665, 8, 2, 311.5016)]
    [InlineData(958.4665, 8.5, 2, 293.1780)]
    [InlineData(958.4665, 9, 2, 276.8903)]
    // OT - 1.3
    public void OT_ReturnOTRate(decimal dailyRate, decimal parameter, decimal otHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.Overtime(dailyRate, parameter, otHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 2, 328.2748)]
    [InlineData(958.4665, 8.5, 2, 308.9645)]
    [InlineData(958.4665, 9, 2, 276.8903)]
    // NDOT - 1.37
    public void NDOT_ReturnsNDOTRate(decimal dailyRate, decimal parameter, decimal ndOtHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.NDOt(dailyRate, parameter, ndOtHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 8, 1246.0065)]
    [InlineData(958.4665, 8.5, 8, 1172.7120)]
    [InlineData(958.4665, 9, 8, 1107.5613)]
    // RDREG - 1.3
    public void RDReg_ReturnsRDReg(decimal dailyRate, decimal parameter, decimal rdRegHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDReg(dailyRate, parameter, rdRegHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 2, 404.9521)]
    [InlineData(958.4665, 8.5, 2, 381.1314)]
    [InlineData(958.4665, 9, 2, 359.9574)]
    // RDOT - 1.69
    public void RDOT_ReturnsRDOTRate(decimal dailyRate, decimal parameter, decimal rdOtHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDOt(dailyRate, parameter, rdOtHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 2, 445.4473)]
    [InlineData(958.4665, 8.5, 2, 419.2445)]
    [InlineData(958.4665, 9, 2, 395.9532)]
    // RDNDOT - 1.859
    public void RDNDOT_ReturnsRDNDOTRate(decimal dailyRate, decimal parameter, decimal rdNdOtHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.RDNDOt(dailyRate, parameter, rdNdOtHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(958.4665, 8, 2, 404.9521)]
    [InlineData(958.4665, 8.5, 2, 381.1314)]
    [InlineData(958.4665, 9, 2, 359.9574)]
    // SHOT - 1.69
    public void SHOT_ReturnsSHOTRate(decimal dailyRate, decimal parameter, decimal shOtHours, decimal expected)
    {
        decimal actual = Math.Round(_calculator.SHOt(dailyRate, parameter, shOtHours), 4, MidpointRounding.AwayFromZero);

        Assert.Equal(expected, actual);
    }

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // LHOT - 2.6

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // LHNDOT - 2.86

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // RDSHOT - 1.95

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // RDSHNDOT - 2.145

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // RDLHOT - 3.38

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // RDLHNDOT - 3.719

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // LHSHOT - 3.38

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // LHSHNDOT - 3.718

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // // RDLHSHOT - 3.38

    // [Theory]
    // [InlineData(958.4665, 8, 2, )]
    // [InlineData(958.4665, 8.5, 2, )]
    // [InlineData(958.4665, 9, 2, )]
    // RDLHSHNDOT - 4.29
}