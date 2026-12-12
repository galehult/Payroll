namespace PayrollCalculator.Core.Interfaces;

public interface INightDifferentialCalculator
{
    decimal ND(decimal dailyRate, decimal parameter, decimal ndHours);
    decimal RDND(decimal dailyRate, decimal parameter, decimal rdNdHours);
    decimal SHND(decimal dailyRate, decimal parameter, decimal shNdHours);
    decimal LHND(decimal dailyRate, decimal parameter, decimal lhNdHours);
    decimal RDSHND(decimal dailyRate, decimal parameter, decimal rdShNdHours);
    decimal RDLHND(decimal dailyRate, decimal parameter, decimal rdLhNdHours);
    decimal LHSHND(decimal dailyRate, decimal parameter, decimal lhShNdHours);
    decimal RDLHSHND(decimal dailyRate, decimal parameter, decimal rdLhShNdHours);
}