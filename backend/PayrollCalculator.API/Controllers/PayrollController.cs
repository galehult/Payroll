using Microsoft.AspNetCore.Mvc;
using PayrollCalculator.Core.DTOs;
using PayrollCalculator.Core.Interfaces;

namespace PayrollCalculator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollCalculatorService _payrollService;

    public PayrollController(IPayrollCalculatorService payrollService) {
        _payrollService = payrollService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<PayrollResponse>> CalculatePayroll([FromBody] PayrollRequest request)
    {
        var response = _payrollService.CalculatePayroll(request);

        return Ok(response);
    }
}