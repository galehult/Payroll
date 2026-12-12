using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Interfaces;
namespace PayrollCalculator.Core.Services;

public class OvertimeCalculator : IOvertimeCalculator
{
    private readonly OvertimeRates _rates;

    public OvertimeCalculator(OvertimeRates rates)
    {
        _rates = rates;
    }

    public decimal Overtime(decimal dailyRate, decimal parameter, decimal otHours) => ((dailyRate / parameter) * _rates.Ot) * otHours;

    public decimal NDOt(decimal dailyRate, decimal parameter, decimal ndOtHours) => ((dailyRate / parameter) * _rates.NDOt) * ndOtHours;

    public decimal RDReg(decimal dailyRate, decimal parameter, decimal rdRegHours) => ((dailyRate / parameter) * _rates.RDReg) * rdRegHours;

    public decimal RDOt(decimal dailyRate, decimal parameter, decimal rdOtHours) => ((dailyRate / parameter) * _rates.RDOt) * rdOtHours;

    public decimal RDNDOt(decimal dailyRate, decimal parameter, decimal rdNdOtHours) => ((dailyRate / parameter) * _rates.RDNDOt) * rdNdOtHours;

    public decimal SHOt(decimal dailyRate, decimal parameter, decimal shOtHours) => ((dailyRate / parameter) * _rates.SHOt) * shOtHours;

    public decimal SHNDOt(decimal dailyRate, decimal parameter, decimal shNdOtHours) => ((dailyRate / parameter) * _rates.SHNDOt) * shNdOtHours;

    public decimal LHOt(decimal dailyRate, decimal parameter, decimal lhOtHours) => ((dailyRate / parameter) * _rates.LHOt) * lhOtHours;

    public decimal LHNDOt(decimal dailyRate, decimal parameter, decimal lhNdOtHours) => ((dailyRate / parameter) * _rates.LHNDOt) * lhNdOtHours;

    public decimal RDSHOt(decimal dailyRate, decimal parameter, decimal rdShOtHours) => ((dailyRate / parameter) * _rates.RDSHOt) * rdShOtHours;

    public decimal RDSHNDOt(decimal dailyRate, decimal parameter, decimal rdShNdOtHours) => ((dailyRate / parameter) * _rates.RDSHNDOt) * rdShNdOtHours;

    public decimal RDLHOt(decimal dailyRate, decimal parameter, decimal rdLhOtHours) => ((dailyRate / parameter) * _rates.RDLHOt) * rdLhOtHours;

    public decimal RDLHNDOt(decimal dailyRate, decimal parameter, decimal rdLhNdOtHours) => ((dailyRate / parameter)*  _rates.RDLHNDOt)  * rdLhNdOtHours;

    public decimal LHSHOt(decimal dailyRate, decimal parameter, decimal lhShOtHours) => ((dailyRate / parameter) * _rates.LHSHOt) * lhShOtHours;

    public decimal LHSHNDOt(decimal dailyRate, decimal parameter, decimal lhShNdOtHours) => ((dailyRate / parameter) * _rates.LHSHNDOt) * lhShNdOtHours;

    public decimal RDLHSHOt(decimal dailyRate, decimal parameter, decimal rdLhShOtHours) => ((dailyRate / parameter) * _rates.RDLHSHOt) * rdLhShOtHours;

    public decimal RDLHSHNDOt(decimal dailyRate, decimal parameter, decimal rdLhShNdOtHours) => ((dailyRate / parameter) * _rates.RDLHSHNDOt) * rdLhShNdOtHours;
}