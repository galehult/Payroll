namespace PayrollCalculator.Core.Configuration;

public class PayrollRateProfile
{
    public string ProfileName { get; set; } = string.Empty;
    public HolidayRates Holiday { get; set; } = new();
    public OvertimeRates Overtime { get; set; } = new();
    public NightDifferentialRates NightDifferential { get; set; } = new();
}

public class HolidayRates
{
    public decimal SHReg { get; set; } = 0.3000m;
    public decimal LHReg { get; set; } = 1.0000m;
    public decimal RDSHReg { get; set; } = 1.5000m;
    public decimal RDLHReg { get; set; } = 2.6000m;
    public decimal LHSHReg { get; set; } = 1.6000m;
    public decimal RDLHSHReg { get; set; } = 3.0000m;
}

public class OvertimeRates
{
    public decimal Ot { get; set; } = 1.3000m;
    public decimal NDOt { get; set; } = 1.3700m;
    public decimal RDReg { get; set; } = 1.3000m;
    public decimal RDOt { get; set; } = 1.6900m;
    public decimal RDNDOt { get; set; } = 1.8590m;
    public decimal SHOt { get; set; } = 1.6900m;
    public decimal SHNDOt { get; set; } = 1.8590m;
    public decimal LHOt { get; set; } = 2.6000m;
    public decimal LHNDOt { get; set; } = 2.8600m;
    public decimal RDSHOt { get; set; } = 1.9500m;
    public decimal RDSHNDOt { get; set; } = 2.1450m;
    public decimal RDLHOt { get; set; } = 3.3800m;
    public decimal RDLHNDOt { get; set; } = 3.7190m;
    public decimal LHSHOt { get; set; } = 3.3800m;
    public decimal LHSHNDOt { get; set; } = 3.7180m;
    public decimal RDLHSHOt { get; set; } = 3.3800m;
    public decimal RDLHSHNDOt { get; set; } = 4.2900m;
}

public class NightDifferentialRates
{
    public decimal ND { get; set; } = 0.1000m;
    public decimal RDND { get; set; } = 1.4300m;
    public decimal SHND { get; set; } = 0.4300m;
    public decimal LHND { get; set ; } = 1.200m;
    public decimal RDSHND { get; set; } = 1.6500m;
    public decimal RDLHND { get; set; } = 2.8600m;
    public decimal LHSHND { get; set; } = 1.8600m;
    public decimal RDLHSHND { get; set; } = 3.3000m;
}