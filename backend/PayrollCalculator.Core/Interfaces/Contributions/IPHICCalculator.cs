namespace PayrollCalculator.Core.Interfaces.Contributions;

public interface IPHICCalculator
{
    decimal PHIC(decimal monthlyRate, string contributionPeriod, string selectedPeriod);
}