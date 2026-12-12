using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Interfaces;
namespace PayrollCalculator.Core.Services;

public class NightDifferentialCalculator : INightDifferentialCalculator
{
    private readonly NightDifferentialRates _rates;

    public NightDifferentialCalculator(NightDifferentialRates rates)
    {
        _rates = rates;
    }

    public decimal ND(decimal dailyRate, decimal parameter, decimal ndHours) => ((dailyRate / parameter) * _rates.ND) * ndHours;

    public decimal RDND(decimal dailyRate, decimal parameter, decimal rdNdHours) => ((dailyRate / parameter) * _rates.RDND) * rdNdHours;

    public decimal SHND(decimal dailyRate, decimal parameter, decimal shNdHours) => ((dailyRate / parameter) * _rates.SHND) * shNdHours;

    public decimal LHND(decimal dailyRate, decimal parameter, decimal lhNdHours) => ((dailyRate / parameter) * _rates.LHND) * lhNdHours;

    public decimal RDSHND(decimal dailyRate, decimal parameter, decimal rdShNdHours) => ((dailyRate / parameter) * _rates.RDSHND) * rdShNdHours;

    public decimal RDLHND(decimal dailyRate, decimal parameter, decimal rdLhNdHours) => ((dailyRate / parameter) * _rates.RDLHND) * rdLhNdHours;

    public decimal LHSHND(decimal dailyRate, decimal parameter, decimal lhShNdHours) => ((dailyRate / parameter) * _rates.LHSHND) * lhShNdHours;

    public decimal RDLHSHND(decimal dailyRate, decimal parameter, decimal rdLhShNdHours) => ((dailyRate / parameter) * _rates.RDLHSHND) * rdLhShNdHours;
}