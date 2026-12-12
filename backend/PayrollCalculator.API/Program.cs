using PayrollCalculator.API.Middleware;
using PayrollCalculator.Core.Configuration;
using PayrollCalculator.Core.Interfaces;
using PayrollCalculator.Core.Interfaces.Contributions;
using PayrollCalculator.Core.Interfaces.Tax;
using PayrollCalculator.Core.Services;
using PayrollCalculator.Core.Services.Contributions;
using PayrollCalculator.Core.Services.Tax;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault;
    });

builder.Services.AddScoped<IBasicPayCalculator, BasicPayCalculator>();
builder.Services.AddScoped<IAUTCalculator, AttendanceCalculator>();
builder.Services.AddScoped<IOvertimeCalculator, OvertimeCalculator>();
builder.Services.AddScoped<INightDifferentialCalculator, NightDifferentialCalculator>();
builder.Services.AddScoped<IHolidayCalculator, HolidayCalculator>();

builder.Services.AddScoped<ISSSCalculator, SSSCalculator>();
builder.Services.AddScoped<IPHICCalculator, PHICCalculator>();
builder.Services.AddScoped<IHDMFCalculator, HDMFCalculator>();
builder.Services.AddScoped<IWHTCalculator, WHTCalculator>();

builder.Services.AddScoped<IPayrollCalculatorService, PayrollCalculatorService>();

builder.Services.AddSingleton<OvertimeRates>();
builder.Services.AddSingleton<NightDifferentialRates>();
builder.Services.AddSingleton<HolidayRates>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", 
        "https://payroll-gqs32bodo-gale-s-personal-projects.vercel.app", "https://frankypay-payroll.vercel.app")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleWare>();

app.UseCors("Frontend");

app.MapControllers();

app.Run();