namespace PayrollCalculator.Core.Interfaces.Tax;

public interface IWHTCalculator
{
    decimal Withholding(decimal preTaxAmount);
}