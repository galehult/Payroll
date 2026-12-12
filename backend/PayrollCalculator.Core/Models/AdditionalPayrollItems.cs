namespace PayrollCalculator.Core.Models;

public class AdditionalPayrollItem
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}