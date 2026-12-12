using PayrollCalculator.Core.Models;
namespace PayrollCalculator.Core.DTOs;

public class PayrollResponse
{
    public PayrollResults Results { get; set; } = new();

    public decimal GrossIncome  { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPay { get; set; }
}