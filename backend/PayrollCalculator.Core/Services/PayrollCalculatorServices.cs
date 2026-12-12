using PayrollCalculator.Core.Interfaces;
using PayrollCalculator.Core.Interfaces.Contributions;
using PayrollCalculator.Core.Interfaces.Tax;
using PayrollCalculator.Core.DTOs;
using PayrollCalculator.Core.Models;

namespace PayrollCalculator.Core.Services;

public class PayrollCalculatorService : IPayrollCalculatorService
{
    private readonly IBasicPayCalculator _basicPay;
    private readonly IAUTCalculator _aut;
    private readonly IOvertimeCalculator _overtime;
    private readonly INightDifferentialCalculator _nd;
    private readonly IHolidayCalculator _holiday;
    private readonly ISSSCalculator _sss;
    private readonly IPHICCalculator _phic;
    private readonly IHDMFCalculator _hdmf;
    private readonly IWHTCalculator _wht;

    public PayrollCalculatorService(
        IBasicPayCalculator basicPay,
        IAUTCalculator aut,
        IOvertimeCalculator overtime,
        INightDifferentialCalculator nd,
        IHolidayCalculator holiday,
        ISSSCalculator sss,
        IPHICCalculator phic,
        IHDMFCalculator hdmf,
        IWHTCalculator wht
    )
    {
        _basicPay = basicPay;
        _aut = aut;
        _overtime = overtime;
        _nd = nd;
        _holiday = holiday;
        _sss = sss;
        _phic = phic;
        _hdmf = hdmf;
        _wht = wht;
    }

    public decimal CalculateBasePay(string paymentScheme, decimal monthlyRate, decimal dailyRate, decimal regHours, decimal parameter) => _basicPay.BasicPay(paymentScheme, monthlyRate, dailyRate, parameter, regHours);

    public decimal CalculateAbsences(string paymentScheme, decimal dailyRate, decimal absDays) => _aut.Absence(paymentScheme, dailyRate, absDays);

    public decimal CalculateUndertime(string paymentScheme, decimal dailyRate, decimal parameter, decimal utMin) => _aut.Undertime(paymentScheme, dailyRate, parameter, utMin);

    public decimal CalculateTardy (string paymentScheme, decimal dailyRate, decimal parameter, decimal tdyMin) => _aut.Tardy(paymentScheme, dailyRate, parameter, tdyMin);

    public decimal CalculateOvertime(decimal dailyRate, decimal parameter, decimal otHours) => _overtime.Overtime(dailyRate, parameter, otHours);

    public decimal CalculateND(decimal dailyRate, decimal parameter, decimal ndHours) => _nd.ND(dailyRate, parameter, ndHours);

    public decimal CalculateNDOt(decimal dailyRate, decimal parameter, decimal ndOtHours) => _overtime.NDOt(dailyRate, parameter, ndOtHours);

    public decimal CalculateRDReg(decimal dailyRate, decimal parameter, decimal rdRegHours) => _overtime.RDReg(dailyRate, parameter, rdRegHours);

    public decimal CalculateRDOt(decimal dailyRate, decimal parameter, decimal rdOtHours) => _overtime.RDOt(dailyRate, parameter, rdOtHours);

    public decimal CalculateRDND(decimal dailyRate, decimal parameter, decimal rdNdHours) => _nd.RDND(dailyRate, parameter, rdNdHours);

    public decimal CalculateRDNDOt(decimal dailyRate, decimal parameter, decimal rdNdOtHours) => _overtime.RDNDOt(dailyRate, parameter, rdNdOtHours);

    public decimal CalculateSHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal shRegHours) => _holiday.SHReg(paymentScheme, dailyRate, parameter, shRegHours);

    public decimal CalculateSHOt(decimal dailyRate, decimal parameter, decimal shOtHours) => _overtime.SHOt(dailyRate, parameter, shOtHours);

    public decimal CalculateSHND(decimal dailyRate, decimal parameter, decimal shNdHours) => _nd.SHND(dailyRate, parameter, shNdHours);

    public decimal CalculateSHNDOt(decimal dailyRate, decimal parameter, decimal shNdOtHours) => _overtime.SHNDOt(dailyRate, parameter, shNdOtHours);

    public decimal CalculateLHReg(string paymentScheme, decimal dailyRate, decimal parameter, decimal lhRegHours) => _holiday.LHReg(paymentScheme, dailyRate, parameter, lhRegHours);

    public decimal CalculateLHOt(decimal dailyRate, decimal parameter, decimal lhOtHours) => _overtime.LHOt(dailyRate, parameter, lhOtHours);

    public decimal CalculateLHND(decimal dailyRate, decimal parameter, decimal lhNdHours) => _nd.LHND(dailyRate, parameter, lhNdHours);

    public decimal CalculateLHNDOt(decimal dailyRate, decimal parameter, decimal lhNdOtHours) => _overtime.LHNDOt(dailyRate, parameter, lhNdOtHours);

    public decimal CalculateRDSHReg(decimal dailyRate, decimal parameter, decimal rdShRegHours) => _holiday.RDSHReg(dailyRate, parameter, rdShRegHours);

    public decimal CalculateRDSHOt(decimal dailyRate, decimal parameter, decimal rdShOtHours) => _overtime.RDSHOt(dailyRate, parameter, rdShOtHours);

    public decimal CalculateRDSHND(decimal dailyRate, decimal parameter, decimal rdShNdHours) => _nd.RDSHND(dailyRate, parameter, rdShNdHours);

    public decimal CalculateRDSHNDOt(decimal dailyRate, decimal parameter, decimal rdShNdOtHours) => _overtime.RDSHNDOt(dailyRate, parameter, rdShNdOtHours);

    public decimal CalculateRDLHReg(decimal dailyRate, decimal parameter, decimal rdLhregHours) => _holiday.RDLHReg(dailyRate, parameter, rdLhregHours);

    public decimal CalculateRDLHOt(decimal dailyRate, decimal parameter, decimal rdLhOtHours) => _overtime.RDLHOt(dailyRate, parameter, rdLhOtHours);

    public decimal CalculateRDLHND(decimal dailyRate, decimal parameter, decimal rdLhNdHours) => _nd.RDLHND(dailyRate, parameter, rdLhNdHours);

    public decimal CalculateRDLHNDOt(decimal dailyRate, decimal parameter, decimal rdLhNdOtHours) => _overtime.RDLHNDOt(dailyRate, parameter, rdLhNdOtHours);

    public decimal CalculateLHSHReg(decimal dailyRate, decimal parameter, decimal lhShRegHours) => _holiday.LHSHReg(dailyRate, parameter, lhShRegHours);

    public decimal CalculateLHSHOt(decimal dailyRate, decimal parameter, decimal lhShOtHours) => _overtime.LHSHOt(dailyRate, parameter, lhShOtHours);

    public decimal CalculateLHSHND(decimal dailyRate, decimal parameter, decimal lhShNdHours) => _nd.LHSHND(dailyRate, parameter, lhShNdHours);
    

    public decimal CalculateLHSHNDOt(decimal dailyRate, decimal parameter, decimal lhShNdOtHours) => _overtime.LHSHNDOt(dailyRate, parameter, lhShNdOtHours);

    public decimal CalculateRDLHSHReg(decimal dailyRate, decimal parameter, decimal rdLhShRegHours) => _holiday.RDLHSHReg(dailyRate, parameter, rdLhShRegHours);

    public decimal CalculateRDLHSHOt(decimal dailyRate, decimal parameter, decimal rdLhShOtHours) => _overtime.RDLHSHOt(dailyRate, parameter, rdLhShOtHours);

    public decimal CalculateRDLHSHND(decimal dailyRate, decimal parameter, decimal rdLhShNdHours) => _nd.RDLHSHND(dailyRate, parameter, rdLhShNdHours);

    public decimal CalculateRDLHSHNDOt(decimal dailyRate, decimal parameter, decimal rdLhShNdOtHours) => _overtime.RDLHSHNDOt(dailyRate, parameter, rdLhShNdOtHours);

    public decimal CalculateSSS(string contributionPeriod, decimal period1SSS, decimal period1Salary, string selectedPeriod, decimal grossIncome) => _sss.SSS(contributionPeriod, period1SSS, period1Salary, selectedPeriod, grossIncome);

    public decimal CalculatePHIC(decimal monthlyRate, string contributionPeriod, string selectedPeriod) => _phic.PHIC(monthlyRate, contributionPeriod, selectedPeriod);

    public decimal CalculateHDMF(string contributionPeriod, string selectedPeriod) => _hdmf.HDMF(contributionPeriod, selectedPeriod);

    public decimal CalculateWHT(decimal preTaxAmount) => _wht.Withholding(preTaxAmount);

    public decimal RoundResult(decimal value)
    {
        return Math.Round(value, 4, MidpointRounding.AwayFromZero);
    }

    public PayrollResponse CalculatePayroll(PayrollRequest request)
    {
        var additionalItems = request.AdditionalPayrollItems ?? new();

        var additionalIncome = additionalItems
            .Where(x => x.Type == "Additional Income")
            .Sum(x => x.Amount);

        var additionalDeduction = additionalItems
            .Where(x => x.Type == "Additional Deductions")
            .Sum(x => x.Amount);
        
        var additionalLoans = additionalItems
            .Where(x => x.Type == "Loans")
            .Sum(x => x.Amount);

        var results = new PayrollResults
        {
            BasePay = RoundResult(CalculateBasePay(request.PaymentScheme, request.MonthlyRate, request.DailyRate, request.RegHours, request.Parameter)),

            Absences = RoundResult(CalculateAbsences(request.PaymentScheme, request.DailyRate, request.AbsDays)),
            Undertime = RoundResult(CalculateUndertime(request.PaymentScheme, request.DailyRate, request.Parameter, request.UtMin)),
            Tardy = RoundResult(CalculateTardy(request.PaymentScheme, request.DailyRate, request.Parameter, request.TdyMin)),

            Overtime = RoundResult(CalculateOvertime(request.DailyRate, request.Parameter, request.OtHours)),
            ND = RoundResult(CalculateND(request.DailyRate, request.Parameter, request.NdHours)),
            NDOt = RoundResult(CalculateNDOt(request.DailyRate, request.Parameter, request.NdOtHours)),

            RDReg = RoundResult(CalculateRDReg(request.DailyRate, request.Parameter, request.RdRegHours)),
            RDOt = RoundResult(CalculateRDOt(request.DailyRate, request.Parameter, request.RdOtHours)),
            RDND = RoundResult(CalculateRDND(request.DailyRate, request.Parameter, request.RdNdHours)),
            RDNDOt = RoundResult(CalculateRDNDOt(request.DailyRate, request.Parameter, request.RdNdOtHours)),

            SHReg = RoundResult(CalculateSHReg(request.PaymentScheme, request.DailyRate, request.Parameter, request.ShRegHours)),
            SHOt = RoundResult(CalculateSHOt(request.DailyRate, request.Parameter, request.ShOtHours)),
            SHND = RoundResult(CalculateSHND(request.DailyRate, request.Parameter, request.ShNdHours)),
            SHNDOt = RoundResult(CalculateSHNDOt(request.DailyRate, request.Parameter, request.ShNdOtHours)),

            LHReg = RoundResult(CalculateLHReg(request.PaymentScheme, request.DailyRate, request.Parameter, request.LhRegHours)),
            LHOt = RoundResult(CalculateLHOt(request.DailyRate, request.Parameter, request.LhOtHours)),
            LHND = RoundResult(CalculateLHND(request.DailyRate, request.Parameter, request.LhNdHours)),
            LHNDOt = RoundResult(CalculateLHNDOt(request.DailyRate, request.Parameter, request.LhNdOtHours)),

            RDSHReg = RoundResult(CalculateRDSHReg(request.DailyRate, request.Parameter, request.RdShRegHours)),
            RDSHOt = RoundResult(CalculateRDSHOt(request.DailyRate, request.Parameter, request.RdShOtHours)),
            RDSHND = RoundResult(CalculateRDSHND(request.DailyRate, request.Parameter, request.RdShNdHours)),
            RDSHNDOt = RoundResult(CalculateRDSHNDOt(request.DailyRate, request.Parameter, request.RdShNdOtHours)),

            RDLHReg = RoundResult(CalculateRDLHReg(request.DailyRate, request.Parameter, request.RdLhRegHours)),
            RDLHOt = RoundResult(CalculateRDLHOt(request.DailyRate, request.Parameter, request.RdLhOtHours)),
            RDLHND = RoundResult(CalculateRDLHND(request.DailyRate, request.Parameter, request.RdLhNdHours)),
            RDLHNDOt = RoundResult(CalculateRDLHNDOt(request.DailyRate, request.Parameter, request.RdLhNdOtHours)),

            LHSHReg = RoundResult(CalculateLHSHReg(request.DailyRate, request.Parameter, request.LhShRegHours)),
            LHSHOt = RoundResult(CalculateLHSHOt(request.DailyRate, request.Parameter, request.LhShOtHours)),
            LHSHND = RoundResult(CalculateLHSHND(request.DailyRate, request.Parameter, request.LhShNdHours)),
            LHSHNDOt = RoundResult(CalculateLHSHNDOt(request.DailyRate, request.Parameter, request.LhShNdOtHours)),

            RDLHSHReg = RoundResult(CalculateRDLHSHReg(request.DailyRate, request.Parameter, request.RdLhShRegHours)),
            RDLHSHOt = RoundResult(CalculateRDLHSHOt(request.DailyRate, request.Parameter, request.RdLhShOtHours)),
            RDLHSHND = RoundResult(CalculateRDLHSHND(request.DailyRate, request.Parameter, request.RdLhShNdHours)),
            RDLHSHNDOt = RoundResult(CalculateRDLHSHNDOt(request.DailyRate, request.Parameter, request.RdLhShNdOtHours)),

            PHIC = RoundResult(CalculatePHIC(request.MonthlyRate, request.PHICContributionPeriod, request.SelectedPeriod)),
            HDMF = RoundResult(CalculateHDMF(request.HDMFContributionPeriod, request.SelectedPeriod)),

            Earnings = new Earnings
            {
                AdditionalIncome = RoundResult(additionalIncome)
            },

            Deductions = new Deductions
            {
                AdditionalDeduction = RoundResult(additionalDeduction),
                Loans = RoundResult(additionalLoans)
            }

        };

        var grossIncome = (results.BasePay - (results.Absences + results.Undertime + results.Tardy)) + results.Overtime + results.ND + results.NDOt + results.RDReg + results.RDOt + results.RDND + results.RDNDOt + results.SHReg + results.SHOt + results.SHND + results.SHNDOt + results.LHReg + results.LHOt + results.LHND + results.LHNDOt + results.RDSHReg + results.RDSHOt + results.RDSHND + results.RDSHNDOt + results.RDLHReg + results.RDLHOt + results.RDLHND + results.RDLHNDOt + results.LHSHReg + results.LHSHOt + results.LHSHND + results.LHSHNDOt + results.RDLHSHReg + results.RDLHSHOt + results.RDLHSHND + results.RDLHSHNDOt + additionalIncome;

        results.SSS = RoundResult(CalculateSSS(request.SSSContributionPeriod, request.Period1SSS, request.Period1Salary, request.SelectedPeriod, grossIncome));

        var preTaxAmount = grossIncome - (results.SSS + results.PHIC + results.HDMF);
        
        results.WHT = RoundResult(CalculateWHT(preTaxAmount));

        var totalDeductions = results.SSS + results.PHIC + results.HDMF + results.WHT + additionalDeduction + additionalLoans;
        var netPay = grossIncome - totalDeductions;

        return new PayrollResponse
        {
            Results = results,
            GrossIncome = grossIncome,
            TotalDeductions = totalDeductions,
            NetPay = netPay
        };
    }
}