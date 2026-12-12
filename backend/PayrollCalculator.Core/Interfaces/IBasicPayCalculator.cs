namespace PayrollCalculator.Core.Interfaces;

public interface IBasicPayCalculator
{
    decimal BasicPay(
        string paymentScheme,
        decimal monthlyRate,
        decimal dailyRate,
        decimal parameter,
        decimal regHours
    );
}