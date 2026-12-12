namespace PayrollCalculator.Core.Interfaces;

public interface IOvertimeCalculator
{
    decimal Overtime(decimal dailyRate, decimal parameter, decimal otHours);
    decimal NDOt(decimal dailyRate, decimal parameter, decimal ndOtHours);
    decimal RDReg(decimal dailyRate, decimal parameter, decimal rdRegHours);
    decimal RDOt(decimal dailyRate, decimal parameter, decimal rdOtHours);
    decimal RDNDOt(decimal dailyRate, decimal parameter, decimal rdNdOtHours);
    decimal SHOt(decimal dailyRate, decimal parameter, decimal shOtHours);
    decimal SHNDOt(decimal dailyRate, decimal parameter, decimal shNdOtHours);
    decimal LHOt(decimal dailyRate, decimal parameter, decimal lhOtHours);
    decimal LHNDOt(decimal dailyRate, decimal parameter, decimal lhNdOtHours);
    decimal RDSHOt(decimal dailyRate, decimal parameter, decimal rdShOtHours);
    decimal RDSHNDOt(decimal dailyRate, decimal parameter, decimal rdShNdOtHours);
    decimal RDLHOt(decimal dailyRate, decimal parameter, decimal rdLhOtHours);
    decimal RDLHNDOt(decimal dailyRate, decimal parameter, decimal rdLhNdOtHours);
    decimal LHSHOt(decimal dailyRate, decimal parameter, decimal lhShOtHours);
    decimal LHSHNDOt(decimal dailyRate, decimal parameter, decimal lhShNdOtHours);
    decimal RDLHSHOt(decimal dailyRate, decimal parameter, decimal rdLhShOtHours);
    decimal RDLHSHNDOt(decimal dailyRate, decimal parameter, decimal rdLhShNdOtHours);
}