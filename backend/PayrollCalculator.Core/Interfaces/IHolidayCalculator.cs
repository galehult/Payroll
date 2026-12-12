namespace PayrollCalculator.Core.Interfaces;

public interface IHolidayCalculator
{
    decimal SHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal shRegHours);
    decimal LHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal lhRegHours);
    decimal RDSHReg(decimal dailyRate, decimal parameter, decimal rdShRegHours);
    decimal RDLHReg(decimal dailyRate, decimal parameter, decimal rdLhRegHours);
    decimal LHSHReg(decimal dailyRate, decimal parameter, decimal lhShRegHours);
    decimal RDLHSHReg(decimal dailyRate, decimal parameter, decimal rdLhShRegHours);
}