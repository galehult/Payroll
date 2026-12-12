namespace PayrollCalculator.Core.Interfaces;

public interface IAUTCalculator
{
    decimal Absence(string paymentScheme, decimal dailyRate, decimal absences);
    decimal Undertime(string paymentScheme, decimal dailyRate, decimal parameter, decimal undertime);
    decimal Tardy(string paymentScheme, decimal dailyRate, decimal parameter, decimal tardy);
}