namespace PayrollCalculator.Core.Interfaces.Contributions;

public interface ISSSCalculator
{
    decimal SSS(string contributionPeriod, decimal period1SSS, decimal period1Salary, string selectedPeriod, decimal grossIncome);
}