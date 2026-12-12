using PayrollCalculator.Core.DTOs;
namespace PayrollCalculator.Core.Interfaces;

public interface IPayrollCalculatorService
{
    decimal CalculateBasePay(string paymentScheme, decimal monthlyRate, decimal dailyRate, decimal regHours, decimal parameter);
    decimal CalculateAbsences(string paymentScheme, decimal dailyRate, decimal absDays);
    decimal CalculateUndertime(string paymentScheme, decimal dailyRate, decimal parameter, decimal utMin);
    decimal CalculateTardy(string paymentScheme, decimal dailyRate, decimal parameter, decimal tdyMin);
    decimal CalculateOvertime(decimal dailyRate, decimal parameter, decimal otHours);
    decimal CalculateND(decimal dailyRate, decimal parameter, decimal ndHours);
    decimal CalculateNDOt(decimal dailyRate, decimal parameter, decimal ndOtHours);
    decimal CalculateRDReg(decimal dailyRate, decimal parameter, decimal rdRegHours);
    decimal CalculateRDOt(decimal dailyRate, decimal parameter, decimal rdOtHours);
    decimal CalculateRDND(decimal dailyRate, decimal parameter, decimal rdNdHours);
    decimal CalculateRDNDOt(decimal dailyRate, decimal parameter, decimal rdNdOtHours);
    decimal CalculateSHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal shRegHours);
    decimal CalculateSHOt(decimal dailyRate, decimal parameter, decimal shOtHours);
    decimal CalculateSHND(decimal dailyRate, decimal parameter, decimal shNdHours);
    decimal CalculateSHNDOt(decimal dailyRate, decimal parameter, decimal shNdOtHours);
    decimal CalculateLHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal lhRegHours);
    decimal CalculateLHOt(decimal dailyRate, decimal parameter, decimal lhOtHours);
    decimal CalculateLHND(decimal dailyRate, decimal parameter, decimal lhNdHours);
    decimal CalculateLHNDOt(decimal dailyRate, decimal parameter, decimal lhNdOtHours);
    decimal CalculateRDSHReg(decimal dailyRate, decimal parameter, decimal rdShRegHours);
    decimal CalculateRDSHOt(decimal dailyRate, decimal parameter, decimal rdShOtHours);
    decimal CalculateRDSHND(decimal dailyRate, decimal parameter, decimal rdShNdHours);
    decimal CalculateRDSHNDOt(decimal dailyRate, decimal parameter, decimal rdShNdOtHours);
    decimal CalculateRDLHReg(decimal dailyRate, decimal parameter, decimal rdLhregHours);
    decimal CalculateRDLHOt(decimal dailyRate, decimal parameter, decimal rdLhOtHours);
    decimal CalculateRDLHND(decimal dailyRate, decimal parameter, decimal rdLhNdHours);
    decimal CalculateRDLHNDOt(decimal dailyRate, decimal parameter, decimal rdLhNdOtHours);
    decimal CalculateLHSHReg(decimal dailyRate, decimal parameter, decimal lhShRegHours);
    decimal CalculateLHSHOt(decimal dailyRate, decimal parameter, decimal lhShOtHours);
    decimal CalculateLHSHND(decimal dailyRate, decimal parameter, decimal lhShNdHours);
    decimal CalculateLHSHNDOt(decimal dailyRate, decimal parameter, decimal lhShNdOtHours);
    decimal CalculateRDLHSHReg(decimal dailyRate, decimal parameter, decimal rdLhShRegHours);
    decimal CalculateRDLHSHOt(decimal dailyRate, decimal parameter, decimal rdLhShOtHours);
    decimal CalculateRDLHSHND(decimal dailyRate, decimal parameter, decimal rdLhShNdHours);
    decimal CalculateRDLHSHNDOt(decimal dailyRate, decimal parameter, decimal rdLhShNdOtHours);
    decimal CalculateSSS(string contributionPeriod, decimal Period1SSS, decimal period1Salary, string selectedPeriod, decimal grossIncome);
    decimal CalculatePHIC(decimal monthlyRate, string contributionPeriod, string selectedPeriod);
    decimal CalculateHDMF(string contributionPeriod, string selectedPeriod);
    decimal CalculateWHT(decimal preTaxAmount);
    PayrollResponse CalculatePayroll(PayrollRequest request);
}