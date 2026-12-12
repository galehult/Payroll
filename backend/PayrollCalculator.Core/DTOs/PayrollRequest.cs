using System.ComponentModel.DataAnnotations;
using PayrollCalculator.Core.Models;
namespace PayrollCalculator.Core.DTOs;

public class PayrollRequest
{
    [Required]
    [RegularExpression("^(Monthly|Semi-Monthly|Daily)$")]
    public string PaymentScheme { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal MonthlyRate { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal DailyRate { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RegHours { get; set; }
    [Range(typeof(decimal), "0.0000000000000000000000000001", "79228162514264337593543950335")]
    public decimal Parameter { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal AbsDays { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal UtMin { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal TdyMin { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal OtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal NdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal NdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdNdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ShRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ShOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ShNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ShNdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhNdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdShRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdShOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdShNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdShNdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhNdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhShRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhShOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhShNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LhShNdOtHours { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhShRegHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhShOtHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhShNdHours { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal RdLhShNdOtHours { get; set; }

    [Required]
    [RegularExpression("^(Period 2|Period 1 and 2)$")]
    public string SSSContributionPeriod { get; set; } = string.Empty;
    [Required]
    [RegularExpression("^(Period 1|Period 2|Period 1 and 2)$")]
    public string PHICContributionPeriod { get; set; } = string.Empty;
    [Required]
    [RegularExpression("^(Period 1|Period 2|Period 1 and 2)$")]
    public string HDMFContributionPeriod { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Period1SSS { get; set; }
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Period1Salary { get; set; }
    [Required]
    [RegularExpression("^(Period 1|Period 2)$")]
    public string SelectedPeriod { get; set; } = string.Empty;
    public List<AdditionalPayrollItem> AdditionalPayrollItems { get; set; } = new();
}