using PayrollCalculator.Core.Interfaces.Tax;
using PayrollCalculator.Core.Configuration;
namespace PayrollCalculator.Core.Services.Tax;

public class WHTCalculator : IWHTCalculator
{
    public WHTCalculator(){}

    public decimal Withholding(decimal preTaxAmount)
    {
        if (preTaxAmount > 0m && preTaxAmount < 10417.0000m)
        {
            return 0.0000m;
        }

        if (preTaxAmount <= 16666.9999m)
        {
            return .15m * (preTaxAmount - 10417.0000m);
        }

        if (preTaxAmount <= 33332.9999m)
        {
            return 937.5000m + (.20m * (preTaxAmount - 16667.0000m));
        }

        if (preTaxAmount <= 83332.9999m)
        {
            return 4270.7000m + (.25m * (preTaxAmount - 33333.0000m));
        }

        if (preTaxAmount <= 333332.9999m)
        {
            return 16770.7000m + (.30m * (preTaxAmount - 83333.0000m));
        }

        return 91770.7000m + (.35m * (preTaxAmount - 333333.0000m));
    }
}