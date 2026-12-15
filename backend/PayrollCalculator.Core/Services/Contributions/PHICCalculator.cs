using PayrollCalculator.Core.Interfaces.Contributions;
namespace PayrollCalculator.Core.Services.Contributions;

public class PHICCalculator : IPHICCalculator
{
    public PHICCalculator(){}

    public decimal PHIC(decimal monthlyRate, string contributionPeriod, string selectedPeriod)
    {
        if (contributionPeriod == "Period 1")
        {
            if (selectedPeriod == "Period 2")
            {
                return 0m;
            }

            if (monthlyRate > 0m && (monthlyRate / 2) < 10000m)
            {
                return 500m;
            }
            if ((monthlyRate / 2) >= 10000.0000m && (monthlyRate / 2) <= 99999.9999m)
            {
                return (monthlyRate * .05m) / 2;
            }
            if ((monthlyRate / 2) >= 100000m)
            {
                return 5000m;
            }
        }

        if (contributionPeriod == "Period 2")
        {
            if (selectedPeriod == "Period 1")
            {
                return 0m;
            }
            if (monthlyRate > 0 && (monthlyRate / 2) < 10000.0000m)
            {
                return 500.0000m;
            } 
            if ((monthlyRate / 2) >= 10000.0000m && (monthlyRate / 2) <= 99999.9999m)
            {
                return (monthlyRate * .05m) / 2;
            }
            if ((monthlyRate / 2) >= 100000.0000m)
            {
                return 5000.0000m;
            }
        }

        if (contributionPeriod == "Period 1 and 2")
        {
            if (monthlyRate > 0m && (monthlyRate / 2) < 10000.0000m)
            {
                return 250.0000m;
            }
            if ((monthlyRate / 2) >= 10000.0000m && (monthlyRate / 2) <= 99999.9999m)
            {
                return ((monthlyRate * .05m) / 2 ) / 2;
            }
            if (monthlyRate / 2 >= 100000.0000m)
            {
                return 2500.0000m;
            }
        }

        throw new ArgumentException("Contribution Period for PHIC is outside of accepted range.");
    }
}