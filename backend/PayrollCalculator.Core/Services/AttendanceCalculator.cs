using PayrollCalculator.Core.Interfaces;
namespace PayrollCalculator.Core.Services;

public class AttendanceCalculator : IAUTCalculator
{    
    public AttendanceCalculator()
    {}

    public decimal Absence(string paymentScheme, decimal dailyRate, decimal absences)
    {
        if (paymentScheme == "Daily")
        {
            return 0m;
        }
        
        return dailyRate * absences;
    }
    public decimal Undertime(string paymentScheme, decimal dailyRate, decimal parameter, decimal undertime)
    {
        if (paymentScheme == "Daily")
        {
            return 0m;
        }
        
        return ((dailyRate / parameter) / 60) * undertime;
    } 
    public decimal Tardy(string paymentScheme, decimal dailyRate, decimal parameter, decimal tardy)
    {
        if (paymentScheme == "Daily")
        {
            return 0m;
        }

        return ((dailyRate / parameter) / 60) * tardy;
    }
}