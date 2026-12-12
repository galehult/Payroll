using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Interfaces;
namespace PayrollCalculator.Core.Services;

public class HolidayCalculator : IHolidayCalculator
{
    private readonly HolidayRates _rates;

    public HolidayCalculator(HolidayRates rates)
    {
        _rates = rates;
    }

    public decimal SHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal shRegHours)
    {
        if (paymentScheme == "Monthly" || paymentScheme == "Semi-Monthly")
        {
            return ((dailyRate / parameter) * _rates.SHReg) * shRegHours;
        }

        if (paymentScheme == "Daily")
        {
            return ((dailyRate / parameter) * (_rates.SHReg + 1)) * shRegHours;
        }

        throw new ArgumentException("Invalid Payment Scheme.");
    }

    public decimal LHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal lhRegHours)
    {
        if (paymentScheme == "Monthly" || paymentScheme == "Semi-Monthly")
        {
            return ((dailyRate / parameter) * _rates.LHReg) * lhRegHours;
        }

        if (paymentScheme == "Daily")
        {
            return ((dailyRate / parameter) * (_rates.LHReg + 1)) * lhRegHours;
        }

        throw new ArgumentException("Invalid Payment Scheme.");
    }

    public decimal RDSHReg(decimal dailyRate, decimal parameter, decimal rdShRegHours) => ((dailyRate / parameter) * _rates.RDSHReg) * rdShRegHours;

    public decimal RDLHReg(decimal dailyRate, decimal parameter, decimal rdLhRegHours) => ((dailyRate / parameter) * _rates.RDLHReg) * rdLhRegHours;

    public decimal LHSHReg(decimal dailyRate, decimal parameter, decimal lhShRegHours) => ((dailyRate / parameter) * _rates.LHSHReg) * lhShRegHours;

    public decimal RDLHSHReg(decimal dailyRate, decimal parameter, decimal rdLhShRegHours) => ((dailyRate / parameter) * _rates.RDLHSHReg) * rdLhShRegHours;
}