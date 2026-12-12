using PayrollCalculator.Core.Interfaces;
namespace PayrollCalculator.Core.Services;

public class BasicPayCalculator : IBasicPayCalculator
{
    public BasicPayCalculator()
    {}

    public decimal BasicPay(string paymentScheme, decimal monthlyRate, decimal dailyRate, decimal parameter, decimal regHours)
    {
        if (paymentScheme == "Monthly" || paymentScheme == "Semi-Monthly")
        {
            return monthlyRate / 2;
        }

        if (paymentScheme == "Daily")
        {
            return regHours * (dailyRate / parameter);
        }

        throw new ArgumentException("Invalid Payment Scheme.");
    }
}