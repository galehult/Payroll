namespace PayrollCalculator.Core.Models;

public class PayrollResults
{
    public decimal BasePay { get; set; }
    public decimal Absences { get; set; }
    public decimal Undertime { get; set; }
    public decimal Tardy { get; set; }

    public decimal Overtime { get; set; }
    public decimal ND { get; set; }
    public decimal NDOt { get; set; }

    public decimal RDReg { get; set; }
    public decimal RDOt { get; set; }
    public decimal RDND { get; set; }
    public decimal RDNDOt { get; set; }

    public decimal SHReg { get; set; }
    public decimal SHOt { get; set; }
    public decimal SHND { get; set; }
    public decimal SHNDOt { get; set; }

    public decimal LHReg { get; set; }
    public decimal LHOt { get; set; }
    public decimal LHND { get; set; }
    public decimal LHNDOt { get; set; }

    public decimal RDSHReg { get; set; }
    public decimal RDSHOt { get; set; }
    public decimal RDSHND { get; set; }
    public decimal RDSHNDOt { get; set; }

    public decimal RDLHReg { get; set; }
    public decimal RDLHOt { get; set; }
    public decimal RDLHND { get; set; }
    public decimal RDLHNDOt { get; set; }

    public decimal LHSHReg { get; set; }
    public decimal LHSHOt { get; set; }
    public decimal LHSHND { get; set; }
    public decimal LHSHNDOt { get; set; }

    public decimal RDLHSHReg { get; set; }
    public decimal RDLHSHOt { get; set; }
    public decimal RDLHSHND { get; set; }
    public decimal RDLHSHNDOt { get; set; }

    public decimal SSS { get; set; }
    public decimal PHIC { get; set; }
    public decimal HDMF { get; set; }
    public decimal WHT { get; set; }

    public Earnings Earnings { get; set; } = new();
    public Deductions Deductions { get; set; } = new();
}