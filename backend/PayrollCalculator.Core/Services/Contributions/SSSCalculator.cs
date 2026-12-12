using PayrollCalculator.Core.Interfaces.Contributions;
namespace PayrollCalculator.Core.Services.Contributions;

public class SSSCalculator : ISSSCalculator
{
    public SSSCalculator(){}

    public decimal SSS(string contributionPeriod, decimal period1SSS, decimal period1Salary, string selectedPeriod, decimal grossIncome)
    {
        if (contributionPeriod == "Period 1 and 2")
        {
            if (selectedPeriod == "Period 1")
            {
                if (grossIncome > 0m && grossIncome < 5250.0000m)
                {
                    return 250.0000m;
                } 
                if (grossIncome < 5750.0000m)
                {
                    return 275.0000m;
                }
                if (grossIncome < 6250.0000m)
                {
                    return 300.0000m;
                }
                if (grossIncome < 6750.0000m)
                {
                    return 325.0000m;
                }
                if (grossIncome < 7250.0000m)
                {
                    return 350.0000m;
                }
                if (grossIncome < 7750.0000m)
                {
                    return 375.0000m;
                }
                if (grossIncome < 8250.0000m)
                {
                    return 400.0000m;
                }
                if (grossIncome < 8750.0000m)
                {
                    return 425.0000m;
                }
                if (grossIncome < 9250.0000m)
                {
                    return 450.0000m;
                }
                if (grossIncome < 9750.0000m)
                {
                    return 475.0000m;
                }
                if (grossIncome < 10250.0000m)
                {
                    return 500.0000m;
                }
                if (grossIncome < 10750.0000m)
                {
                    return 525.0000m;
                }
                if (grossIncome < 11250.0000m)
                {
                    return 550.0000m;
                }
                if (grossIncome < 11750.0000m)
                {
                    return 575.0000m;
                }
                if (grossIncome < 12250.0000m)
                {
                    return 600.0000m;
                }
                if (grossIncome < 12750.0000m)
                {
                    return 625.0000m;
                }
                if (grossIncome < 13250.0000m)
                {
                    return 650.0000m;
                }
                if (grossIncome < 13750.0000m)
                {
                    return 675.0000m;
                }
                if (grossIncome < 14250.0000m)
                {
                    return 700.0000m;
                }
                if (grossIncome < 14750.0000m)
                {
                    return 725.0000m;
                }
                if (grossIncome < 15250.0000m)
                {
                    return 750.0000m;
                }
                if (grossIncome < 15750.0000m)
                {
                    return 775.0000m;
                }
                if (grossIncome < 16250.0000m)
                {
                    return 800.0000m;
                }
                if (grossIncome < 16750.0000m)
                {
                    return 825.0000m;
                }
                if (grossIncome < 17250.0000m)
                {
                    return 850.0000m;
                }
                if (grossIncome < 17750.0000m)
                {
                    return 875.0000m;
                }
                if (grossIncome < 18250.0000m)
                {
                    return 900.0000m;
                }
                if (grossIncome < 18750.0000m)
                {
                    return 925.0000m;
                }
                if (grossIncome < 19250.0000m)
                {
                    return 950.0000m;
                }
                if (grossIncome < 19750.0000m)
                {
                    return 975.0000m;
                }
                if (grossIncome < 20250.0000m)
                {
                    return 1000.0000m;
                }
                if (grossIncome < 20750.0000m)
                {
                    return 1025.0000m;
                }
                if (grossIncome < 21250.0000m)
                {
                    return 1050.0000m;
                }
                if (grossIncome < 21750.0000m)
                {
                    return 1075.0000m;
                }
                if (grossIncome < 22250.0000m)
                {
                    return 1100.0000m;
                }
                if (grossIncome < 22750.0000m)
                {
                    return 1125.0000m;
                }
                if (grossIncome < 23250.0000m)
                {
                    return 1150.0000m;
                }
                if (grossIncome < 23750.0000m)
                {
                    return 1175.0000m;
                }
                if (grossIncome < 24250.0000m)
                {
                    return 1200.0000m;
                }
                if (grossIncome < 24750.0000m)
                {
                    return 1225.0000m;
                }
                if (grossIncome < 25250.0000m)
                {
                    return 1250.0000m;
                }
                if (grossIncome < 25750.0000m)
                {
                    return 1275.0000m;
                }
                if (grossIncome < 26250.0000m)
                {
                    return 1300.0000m;
                }
                if (grossIncome < 26750.0000m)
                {
                    return 1325.0000m;
                }
                if (grossIncome < 27250.0000m)
                {
                    return 1350.0000m;
                }
                if (grossIncome < 27750.0000m)
                {
                    return 1375.0000m;
                }
                if (grossIncome < 28250.0000m)
                {
                    return 1400.0000m;
                }
                if (grossIncome < 28750.0000m)
                {
                    return 1425.0000m;
                }
                if (grossIncome < 29250.0000m)
                {
                    return 1450.0000m;
                }
                if (grossIncome < 29750.0000m)
                {
                    return 1475.0000m;
                }
                if (grossIncome < 30250.0000m)
                {
                    return 1500.0000m;
                }
                if (grossIncome < 30750.0000m)
                {
                    return 1525.0000m;
                }
                if (grossIncome < 31250.0000m)
                {
                    return 1550.0000m;
                }
                if (grossIncome < 31750.0000m)
                {
                    return 1575.0000m;
                }
                if (grossIncome < 32250.0000m)
                {
                    return 1600.0000m;
                }
                if (grossIncome < 32750.0000m)
                {
                    return 1625.0000m;
                }
                if (grossIncome < 33250.0000m)
                {
                    return 1650.0000m;
                }
                if (grossIncome < 33750.0000m)
                {
                    return 1675.0000m;
                }
                if (grossIncome < 34250.0000m)
                {
                    return 1700.0000m;
                }
                if (grossIncome < 34750.0000m)
                {
                    return 1725.0000m;
                }
                if (grossIncome >= 34750.0000m)
                {
                    return 1750.0000m;
                }

            }

            if (selectedPeriod == "Period 2")
            {
                var totalContributionAmount  = grossIncome + period1Salary;
                if (totalContributionAmount > 0m && totalContributionAmount < 5250.0000m)
                {
                    return 250.0000m - period1SSS;
                } 
                if (totalContributionAmount < 5750.0000m)
                {
                    return 275.0000m - period1SSS;
                }
                if (totalContributionAmount < 6250.0000m)
                {
                    return 300.0000m - period1SSS;
                }
                if (totalContributionAmount < 6750.0000m)
                {
                    return 325.0000m - period1SSS;
                }
                if (totalContributionAmount < 7250.0000m)
                {
                    return 350.0000m - period1SSS;
                }
                if (totalContributionAmount < 7750.0000m)
                {
                    return 375.0000m - period1SSS;
                }
                if (totalContributionAmount < 8250.0000m)
                {
                    return 400.0000m - period1SSS;
                }
                if (totalContributionAmount < 8750.0000m)
                {
                    return 425.0000m - period1SSS;
                }
                if (totalContributionAmount < 9250.0000m)
                {
                    return 450.0000m - period1SSS;
                }
                if (totalContributionAmount < 9750.0000m)
                {
                    return 475.0000m - period1SSS;
                }
                if (totalContributionAmount < 10250.0000m)
                {
                    return 500.0000m - period1SSS;
                }
                if (totalContributionAmount < 10750.0000m)
                {
                    return  525.0000m - period1SSS;
                }
                if (totalContributionAmount < 11250.0000m)
                {
                    return 550.0000m - period1SSS;
                }
                if (totalContributionAmount < 11750.0000m)
                {
                    return 575.0000m - period1SSS;
                }
                if (totalContributionAmount < 12250.0000m)
                {
                    return 600.0000m - period1SSS;
                }
                if (totalContributionAmount < 12750.0000m)
                {
                    return 625.0000m - period1SSS;
                }
                if (totalContributionAmount < 13250.0000m)
                {
                    return 650.0000m - period1SSS;
                }
                if (totalContributionAmount < 13750.0000m)
                {
                    return 675.0000m - period1SSS;
                }
                if (totalContributionAmount < 14250.0000m)
                {
                    return 700.0000m - period1SSS;
                }
                if (totalContributionAmount < 14750.0000m)
                {
                    return 725.0000m - period1SSS;
                }
                if (totalContributionAmount < 15250.0000m)
                {
                    return 750.0000m - period1SSS;
                }
                if (totalContributionAmount < 15750.0000m)
                {
                    return 775.0000m - period1SSS;
                }
                if (totalContributionAmount < 16250.0000m)
                {
                    return 800.0000m - period1SSS;
                }
                if (totalContributionAmount < 16750.0000m)
                {
                    return 825.0000m - period1SSS;
                }
                if (totalContributionAmount < 17250.0000m)
                {
                    return 850.0000m - period1SSS;
                }
                if (totalContributionAmount < 17750.0000m)
                {
                    return 875.0000m - period1SSS;
                }
                if (totalContributionAmount < 18250.0000m)
                {
                    return 900.0000m - period1SSS;
                }
                if (totalContributionAmount < 18750.0000m)
                {
                    return 925.0000m - period1SSS;
                }
                if (totalContributionAmount < 19250.0000m)
                {
                    return 950.0000m - period1SSS;
                }
                if (totalContributionAmount < 19750.0000m)
                {
                    return 975.0000m - period1SSS;
                }
                if (totalContributionAmount < 20250.0000m)
                {
                    return 1000.0000m - period1SSS;
                }
                if (totalContributionAmount < 20750.0000m)
                {
                    return 1025.0000m - period1SSS;
                }
                if (totalContributionAmount < 21250.0000m)
                {
                    return 1050.0000m - period1SSS;
                }
                if (totalContributionAmount < 21750.0000m)
                {
                    return 1075.0000m - period1SSS;
                }
                if (totalContributionAmount < 22250.0000m)
                {
                    return 1100.0000m - period1SSS;
                }
                if (totalContributionAmount < 22750.0000m)
                {
                    return 1125.0000m - period1SSS;
                }
                if (totalContributionAmount < 23250.0000m)
                {
                    return 1150.0000m - period1SSS;
                }
                if (totalContributionAmount < 23750.0000m)
                {
                    return 1175.0000m - period1SSS;
                }
                if (totalContributionAmount < 24250.0000m)
                {
                    return 1200.0000m - period1SSS;
                }
                if (totalContributionAmount < 24750.0000m)
                {
                    return 1225.0000m - period1SSS;
                }
                if (totalContributionAmount < 25250.0000m)
                {
                    return 1250.0000m - period1SSS;
                }
                if (totalContributionAmount < 25750.0000m)
                {
                    return 1275.0000m - period1SSS;
                }
                if (totalContributionAmount < 26250.0000m)
                {
                    return 1300.0000m - period1SSS;
                }
                if (totalContributionAmount < 26750.0000m)
                {
                    return 1325.0000m - period1SSS;
                }
                if (totalContributionAmount < 27250.0000m)
                {
                    return 1350.0000m - period1SSS;
                }
                if (totalContributionAmount < 27750.0000m)
                {
                    return 1375.0000m - period1SSS;
                }
                if (totalContributionAmount < 28250.0000m)
                {
                    return 1400.0000m - period1SSS;
                }
                if (totalContributionAmount < 28750.0000m)
                {
                    return 1425.0000m - period1SSS;
                }
                if (totalContributionAmount < 29250.0000m)
                {
                    return 1450.0000m - period1SSS;
                }
                if (totalContributionAmount < 29750.0000m)
                {
                    return 1475.0000m - period1SSS;
                }
                if (totalContributionAmount < 30250.0000m)
                {
                    return 1500.0000m - period1SSS;
                }
                if (totalContributionAmount < 30750.0000m)
                {
                    return 1525.0000m - period1SSS;
                }
                if (totalContributionAmount < 31250.0000m)
                {
                    return 1550.0000m - period1SSS;
                }
                if (totalContributionAmount < 31750.0000m)
                {
                    return 1575.0000m - period1SSS;
                }
                if (totalContributionAmount < 32250.0000m)
                {
                    return 1600.0000m - period1SSS;
                }
                if (totalContributionAmount < 32750.0000m)
                {
                    return 1625.0000m - period1SSS;
                }
                if (totalContributionAmount < 33250.0000m)
                {
                    return 1650.0000m - period1SSS;
                }
                if (totalContributionAmount < 33750.0000m)
                {
                    return 1675.0000m - period1SSS;
                }
                if (totalContributionAmount < 34250.0000m)
                {
                    return 1700.0000m - period1SSS;
                }
                    if (totalContributionAmount < 34750.0000m)
                {
                    return 1725.0000m - period1SSS;
                }
                if (totalContributionAmount >= 34750.0000m)
                {
                    return 1750.0000m - period1SSS;
                } 
            }
        }

        if (contributionPeriod == "Period 2")
        {
            if (selectedPeriod == "Period 1")
            {
                return 0m;
            }

            var totalContributionAmount  = grossIncome + period1Salary;
            if (totalContributionAmount < 5250.0000m)
            {
                return 250.0000m;
            } 
            if (totalContributionAmount < 5750.0000m)
            {
                return 275.0000m;
            }
            if (totalContributionAmount < 6250.0000m)
            {
                return 300.0000m;
            }
            if (totalContributionAmount < 6750.0000m)
            {
                return 325.0000m;
            }
            if (totalContributionAmount < 7250.0000m)
            {
                return 350.0000m;
            }
            if (totalContributionAmount < 7750.0000m)
            {
                return 375.0000m;
            }
            if (totalContributionAmount < 8250.0000m)
            {
                return 400.0000m;
            }
            if (totalContributionAmount < 8750.0000m)
            {
                return 425.0000m;
            }
            if (totalContributionAmount < 9250.0000m)
            {
                return 450.0000m;
            }
            if (totalContributionAmount < 9750.0000m)
            {
                return 475.0000m;
            }
            if (totalContributionAmount < 10250.0000m)
            {
                return 500.0000m;
            }
            if (totalContributionAmount < 10750.0000m)
            {
                return 525.0000m;
            }
            if (totalContributionAmount < 11250.0000m)
            {
                return 550.0000m;
            }
            if (totalContributionAmount < 11750.0000m)
            {
                return 575.0000m;
            }
            if (totalContributionAmount < 12250.0000m)
            {
                return 600.0000m;
            }
            if (totalContributionAmount < 12750.0000m)
            {
                return 625.0000m;
            }
            if (totalContributionAmount < 13250.0000m)
            {
                return 650.0000m;
            }
            if (totalContributionAmount < 13750.0000m)
            {
                return 675.0000m;
            }
            if (totalContributionAmount < 14250.0000m)
            {
                return 700.0000m;
            }
            if (totalContributionAmount < 14750.0000m)
            {
                return 725.0000m;
            }
            if (totalContributionAmount < 15250.0000m)
            {
                return 750.0000m;
            }
            if (totalContributionAmount < 15750.0000m)
            {
                return 775.0000m;
            }
            if (totalContributionAmount < 16250.0000m)
            {
                return 800.0000m;
            }
            if (totalContributionAmount < 16750.0000m)
            {
                return 825.0000m;
            }
            if (totalContributionAmount < 17250.0000m)
            {
                return 850.0000m;
            }
            if (totalContributionAmount < 17750.0000m)
            {
                return 875.0000m;
            }                
            if (totalContributionAmount < 18250.0000m)
            {
                return 900.0000m;
            }
            if (totalContributionAmount < 18750.0000m)
            {
                return 925.0000m;
            }
            if (totalContributionAmount < 19250.0000m)
            {
                return 950.0000m;
            }
            if (totalContributionAmount < 19750.0000m)
            {
                return 975.0000m;
            }
            if (totalContributionAmount < 20250.0000m)
            {
                return 1000.0000m;
            }
            if (totalContributionAmount < 20750.0000m)
            {
                return 1025.0000m;
            }
            if (totalContributionAmount < 21250.0000m)
            {
                return 1050.0000m;
            }
            if (totalContributionAmount < 21750.0000m)
            {
                return 1075.0000m;
            }
            if (totalContributionAmount < 22250.0000m)
            {
                return 1100.0000m;
            }
            if (totalContributionAmount < 22750.0000m)
            {
                return 1125.0000m;
            }
            if (totalContributionAmount < 23250.0000m)
            {
                return 1150.0000m;
            }
            if (totalContributionAmount < 23750.0000m)
            {
                return 1175.0000m;
            }
            if (totalContributionAmount < 24250.0000m)
            {
                return 1200.0000m;
            }
            if (totalContributionAmount < 24750.0000m)
            {
                return 1225.0000m;
            }
            if (totalContributionAmount < 25250.0000m)
            {
                return 1250.0000m;
            }
            if (totalContributionAmount < 25750.0000m)
            {
                return 1275.0000m;
            }
            if (totalContributionAmount < 26250.0000m)
            {
                return 1300.0000m;
            }
            if (totalContributionAmount < 26750.0000m)
            {
                return 1325.0000m;
            }
            if (totalContributionAmount < 27250.0000m)
            {
                return 1350.0000m;
            }
            if (totalContributionAmount < 27750.0000m)
            {
                return 1375.0000m;
            }
            if (totalContributionAmount < 28250.0000m)
            {
                return 1400.0000m;
            }
            if (totalContributionAmount < 28750.0000m)
            {
                return 1425.0000m;
            }
            if (totalContributionAmount < 29250.0000m)
            {
                return 1450.0000m;
            }
            if (totalContributionAmount < 29750.0000m)
            {
                return 1475.0000m;
            }
            if (totalContributionAmount < 30250.0000m)
            {
                return 1500.0000m;
            }
            if (totalContributionAmount < 30750.0000m)
            {
                return 1525.0000m;
            }
            if (totalContributionAmount < 31250.0000m)
            {
                return 1550.0000m;
            }
            if (totalContributionAmount < 31750.0000m)
            {
                return 1575.0000m;
            }
            if (totalContributionAmount < 32250.0000m)
            {
                return 1600.0000m;
            }
            if (totalContributionAmount < 32750.0000m)
            {
                return 1625.0000m;
            }
            if (totalContributionAmount < 33250.0000m)
            {
                return 1650.0000m;
            }
            if (totalContributionAmount < 33750.0000m)
            {
                return 1675.0000m;
            }
            if (totalContributionAmount < 34250.0000m)
            {
                return 1700.0000m;
            }
            if (totalContributionAmount < 34750.0000m)
            {
                return 1725.0000m;
            }
            if (totalContributionAmount >= 34750.0000m)
            {
                return 1750.0000m;
            }
        }

        throw new ArgumentException("Contribution period is either outside of accepted range or is invalid.");
    }
}