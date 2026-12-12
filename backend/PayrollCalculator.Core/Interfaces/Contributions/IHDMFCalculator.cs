namespace PayrollCalculator.Core.Interfaces.Contributions;

public interface IHDMFCalculator
{
    decimal HDMF(string contributionPeriod, string selectedPeriod);
}