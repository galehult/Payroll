using PayrollCalculator.Core.Interfaces.Contributions;
namespace PayrollCalculator.Core.Services.Contributions;

public class HDMFCalculator : IHDMFCalculator
{
    public HDMFCalculator(){}

    public decimal HDMF(string contributionPeriod, string selectedPeriod)
    {
        if (contributionPeriod == "Period 1")
        {
            if (selectedPeriod == "Period 2")
            {
                return 0m;
            } 
            return 200m;
        }

        if (contributionPeriod == "Period 2")
        {
            if (selectedPeriod == "Period 1")
            {
                return 0m;
            } else
            return 200m;   
        }

        if (contributionPeriod == "Period 1 and 2")
        {
            return 100m;
        }

        throw new ArgumentException("Contribution Period for HDMF is outside of accepted range.");
    }
}