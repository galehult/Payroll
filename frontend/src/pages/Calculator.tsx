import { useState, type ChangeEvent } from "react";
import '../styles/calculator.css';
import FPLogo from '/src/assets/FP-Logo.png';

const workingDaysPerYear = 313;

interface PayrollEarnings {
    additionalIncome: number;
}

interface PayrollDeductions {
    additionalDeduction: number;
    loans: number;
}

interface PayrollResults {
    basePay: number;
    absences: number;
    undertime: number;
    tardy: number;

    overtime: number;
    nd: number;
    ndOt: number;

    rdReg: number;
    rdOt: number;
    rdnd: number;
    rdndOt: number;

    shReg: number;
    shOt: number;
    shNd: number;
    shNdOt: number;

    lhReg: number;
    lhOt: number;
    lhNd: number;
    lhNdOt: number;

    rdshReg: number;
    rdshOt: number;
    rdshNd: number;
    rdshNdOt: number;

    rdlhReg: number;
    rdlhOt: number;
    rdlhNd: number;
    rdlhndOt: number;

    lhshReg: number;
    lhshOt: number;
    lhshNd: number;
    lhshNdOt: number;

    rdlhshReg: number;
    rdlhshOt: number;
    rdlhshNd: number;
    rdlhshNdOt: number;

    sss: number;
    phic: number;
    hdmf: number;
    wht: number;

    earnings: PayrollEarnings;
    deductions: PayrollDeductions;
}

interface PayrollResponse {
    results: PayrollResults;
    grossIncome: number;
    totalDeductions: number;
    netPay: number;
}

interface SubmittedPayrollItem{
    Type: string;
    Description: string;
    Amount: number;
}

interface SubmittedPayrollItem {
    Type: string;
    Description: string;
    Amount: number;
}

interface PayslipRow {
    label: string;
    amount: number;
}

interface CalculatorProps {
    sssSelectedPeriod: string;
    phicSelectedPeriod: string;
    hdmfSelectedPeriod: string;
}

function Calculator({ sssSelectedPeriod, phicSelectedPeriod, hdmfSelectedPeriod}: CalculatorProps) {
    const [payrollPeriod, setPayrollPeriod] = useState('Period 1');
    const payrollPeriodHandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setPayrollPeriod(e.target.value) };
    const [period1Salary, setPeriod1Salary] = useState<number | ''>(0.0);
    const [period1SssAmount, setPeriod1SssAmount] = useState<number | ''>(0.0);

    const [paymentScheme, setPaymentScheme] = useState('Daily');
    const paymentSchemeHandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setPaymentScheme(e.target.value) };
    const [monthlyRate, setMonthlyRate] = useState<number | ''>(0.0);
    const dailyRate = monthlyRate === '' ? '' : (monthlyRate * 12) / workingDaysPerYear;
    const [workHours, setWorkHours] = useState<number | ''>(0.0);
    
    const [regHours, setRegHours] = useState<number | ''>(0.0);
    const [daysAbsent, setDaysAbsent] = useState<number | ''>(0.0);
    const [minUndertime, setMinUndertime] = useState<number | ''>(0.0);
    const [minTardy, setMinTardy] = useState<number | ''>(0.0);

    const [otHours, setOtHours] = useState<number | ''>(0.0);
    const [ndHours, setNdHours] = useState<number | ''>(0.0);
    const [ndOtHours, setNdOtHours] = useState<number | ''>(0.0);

    const [rdRegHours, setRdRegHours] = useState<number | ''>(0.0);
    const [rdOtHours, setRdOtHours] = useState<number | ''>(0.0);
    const [rdNdHours, setRdNdHours] = useState<number | ''>(0.0);
    const [rdNdOtHours, setRdNdOtHours] = useState<number | ''>(0.0);

    const [shRegHours, setShRegHours] = useState<number | ''>(0.0);
    const [shOtHours, setShOtHours] = useState<number | ''>(0.0);
    const [shNdHours, setShNdHours] = useState<number | ''>(0.0);
    const [shNdOtHours, setShNdOtHours] = useState<number | ''>(0.0);

    const [lhRegHours, setLhRegHours] = useState<number | ''>(0.0);
    const [lhOtHours, setLhOtHours] = useState<number | ''>(0.0);
    const [lhNdHours, setLhNdHours] = useState<number | ''>(0.0);
    const [lhNdOtHours, setLhNdOtHours] = useState<number | ''>(0.0);

    const [rdShRegHours, setRdShRegHours] = useState<number | ''>(0.0);
    const [rdShOtHours, setRdShOtHours] = useState<number | ''>(0.0);
    const [rdShNdHours, setRdShNdHours] = useState<number | ''>(0.0);
    const [rdShNdOtHours, setRdShNdOtHours] = useState<number | ''>(0.0);

    const [rdLhRegHours, setRdLhRegHours] = useState<number | ''>(0.0);
    const [rdLhOtHours, setRdLhOtHours] = useState<number | ''>(0.0);
    const [rdLhNdHours, setRdLhNdHours] = useState<number | ''>(0.0);
    const [rdLhNdOtHours, setRdLhNdOtHours] = useState<number | ''>(0.0);

    const [lhShRegHours, setLhShRegHours] = useState<number | ''>(0.0);
    const [lhShOtHours, setLhShOtHours] = useState<number | ''>(0.0);
    const [lhShNdHours, setLhShNdHours] = useState<number | ''>(0.0);
    const [lhShNdOtHours, setLhShNdOtHours] = useState<number | ''>(0.0);

    const [rdLhShRegHours, setRdLhShRegHours] = useState<number | ''>(0.0);
    const [rdLhShOtHours, setRdLhShOtHours] = useState<number | ''>(0.0);
    const [rdLhShNdHours, setRdLhShNdHours] = useState<number | ''>(0.0);
    const [rdLhShNdOtHours, setRdLhShNdOtHours] = useState<number | ''>(0.0);

    const [additionalPayrollType1, setAdditionalPayrollType1] = useState('');
    const additionalPayrollType1HandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setAdditionalPayrollType1(e.target.value) };
    const [additionalPayrollDesc1, setAdditionalPayrollDesc1] = useState('');
    const [additionalPayrollAmount1, setAdditionalPayrollAmount1] = useState<number | ''>(0.0);

    const [additionalPayrollType2, setAdditionalPayrollType2] = useState('');
    const additionalPayrollType2HandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setAdditionalPayrollType2(e.target.value) };
    const [additionalPayrollDesc2, setAdditionalPayrollDesc2] = useState('');
    const [additionalPayrollAmount2, setAdditionalPayrollAmount2] = useState<number | ''>(0.0);

    const [additionalPayrollType3, setAdditionalPayrollType3] = useState('');
    const additionalPayrollType3HandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setAdditionalPayrollType3(e.target.value) };
    const [additionalPayrollDesc3, setAdditionalPayrollDesc3] = useState('');
    const [additionalPayrollAmount3, setAdditionalPayrollAmount3] = useState<number | ''>(0.0);

    const [currentStep, setCurrentStep] = useState(1);

    const [payrollResult, setPayrollResult] = useState<PayrollResponse | null>(null);
    const [isCalculating, setIsCalculating] = useState(false);
    const [calculationError, setCalculationError] = useState('');

    const [isModalOpen, setIsModalOpen] = useState(false);
    const [isError, setIsError] = useState(false);
    
    const [isPayslipOpen, setIsPayslipOpen] = useState(false);
    const [submittedAdditionalItems, setSubmittedAdditionalItems] = useState<SubmittedPayrollItem[]>([]);

    const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;


    function handleNext(){
        if (currentStep < 4) {
            setCurrentStep(currentStep + 1);
        }
    }

    function handleBack(){
        if (currentStep > 1) {
            setCurrentStep(currentStep - 1);
        }
    }

    function handleReset(){
        setCurrentStep(1);
        setPayrollPeriod('Period 1');
        setPeriod1Salary(0.0);
        setPeriod1SssAmount(0.0);

        setPaymentScheme('Daily');
        setMonthlyRate(0.0);
        setWorkHours(0.0);
    
        setRegHours(0.0);
        setDaysAbsent(0.0);
        setMinUndertime(0.0);
        setMinTardy(0.0);

        setOtHours(0.0);
        setNdHours(0.0);
        setNdOtHours(0.0);

        setRdRegHours(0.0);
        setRdOtHours(0.0);
        setRdNdHours(0.0);
        setRdNdOtHours(0.0);

        setShRegHours(0.0);
        setShOtHours(0.0);
        setShNdHours(0.0);
        setShNdOtHours(0.0);

        setLhRegHours(0.0);
        setLhOtHours(0.0);
        setLhNdHours(0.0);
        setLhNdOtHours(0.0);

        setRdShRegHours(0.0);
        setRdShOtHours(0.0);
        setRdShNdHours(0.0);
        setRdShNdOtHours(0.0);

        setRdLhRegHours(0.0);
        setRdLhOtHours(0.0);
        setRdLhNdHours(0.0);
        setRdLhNdOtHours(0.0);

        setLhShRegHours(0.0);
        setLhShOtHours(0.0);
        setLhShNdHours(0.0);
        setLhShNdOtHours(0.0);

        setRdLhShRegHours(0.0);
        setRdLhShOtHours(0.0);
        setRdLhShNdHours(0.0);
        setRdLhShNdOtHours(0.0);

        setAdditionalPayrollType1('');
        setAdditionalPayrollDesc1('');
        setAdditionalPayrollAmount1(0.0);

        setAdditionalPayrollType2('');
        setAdditionalPayrollDesc2('');
        setAdditionalPayrollAmount2(0.0);

        setAdditionalPayrollType3('');
        setAdditionalPayrollDesc3('');
        setAdditionalPayrollAmount3(0.0);

        setPayrollResult(null);
        setSubmittedAdditionalItems([]);
        setIsPayslipOpen(false);
    }

    function toNumber(value: number | ''): number {
        return value === '' ? 0 : value;
    }

    async function handleCalculate(){
        const additionalPayrollItems = [
                {
                    Type: additionalPayrollType1,
                    Description: additionalPayrollDesc1,
                    Amount: toNumber(additionalPayrollAmount1),
                },
                {
                    Type: additionalPayrollType2,
                    Description: additionalPayrollDesc2,
                    Amount: toNumber(additionalPayrollAmount2),
                },
                {
                    Type: additionalPayrollType3,
                    Description: additionalPayrollDesc3,
                    Amount: toNumber(additionalPayrollAmount3),
                }
            ].filter(item => item.Type !== '' || item.Description.trim() !== '' || item.Amount !== 0);

        const payrollInfo = {
            PaymentScheme: paymentScheme,
            MonthlyRate: toNumber(monthlyRate),
            DailyRate: toNumber(dailyRate),
            RegHours: toNumber(regHours),
            Parameter: toNumber(workHours),

            AbsDays: toNumber(daysAbsent),
            UtMin: toNumber(minUndertime),
            TdyMin: toNumber(minTardy),

            OtHours: toNumber(otHours),
            NdHours: toNumber(ndHours),
            NdOtHours: toNumber(ndOtHours),

            RdRegHours: toNumber(rdRegHours),
            RdOtHours: toNumber(rdOtHours),
            RdNdHours: toNumber(rdNdHours),
            RdNdOtHours: toNumber(rdNdOtHours),

            ShRegHours: toNumber(shRegHours),
            ShOtHours: toNumber(shOtHours),
            ShNdHours: toNumber(shNdHours),
            ShNdOtHours: toNumber(shNdOtHours),

            LhRegHours: toNumber(lhRegHours),
            LhOtHours: toNumber(lhOtHours),
            LhNdHours: toNumber(lhNdHours),
            LhNdOtHours: toNumber(lhNdOtHours),

            RdShRegHours: toNumber(rdShRegHours),
            RdShOtHours: toNumber(rdShOtHours),
            RdShNdHours: toNumber(rdShNdHours),
            RdShNdOtHours: toNumber(rdShNdOtHours),

            RdLhRegHours: toNumber(rdLhRegHours),
            RdLhOtHours: toNumber(rdLhOtHours),
            RdLhNdHours: toNumber(rdLhNdHours),
            RdLhNdOtHours: toNumber(rdLhNdOtHours),

            LhShRegHours: toNumber(lhShRegHours),
            LhShOtHours: toNumber(lhShOtHours),
            LhShNdHours: toNumber(lhShNdHours),
            LhShNdOtHours: toNumber(lhShNdOtHours),

            RdLhShRegHours: toNumber(rdLhShRegHours),
            RdLhShOtHours: toNumber(rdLhShOtHours),
            RdLhShNdHours: toNumber(rdLhShNdHours),
            RdLhShNdOtHours: toNumber(rdLhShNdOtHours),

            SSSContributionPeriod: sssSelectedPeriod,
            PHICContributionPeriod: phicSelectedPeriod,
            HDMFContributionPeriod: hdmfSelectedPeriod,

            Period1SSS: payrollPeriod === 'Period 1' ? 0 : toNumber(period1SssAmount),
            Period1Salary: payrollPeriod === 'Period 1' ? 0 : toNumber(period1Salary),
            SelectedPeriod: payrollPeriod,

            AdditionalPayrollItems: additionalPayrollItems
        };
        console.log(payrollInfo);



        try {
            setIsCalculating(true);
            setCalculationError('');

            setIsModalOpen(true);
            setIsError(true);

            const response = await fetch(
                `${API_BASE_URL}/api/payroll/calculate`,
                {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(payrollInfo)
                }
            );

            if (!response.ok) {
                const errorMessage = await response.text();
                throw new Error(errorMessage || 'Payroll calculation failed.');
            }

            const result: PayrollResponse = await response.json();

            setPayrollResult(result);
            setSubmittedAdditionalItems(additionalPayrollItems);
            // setIsModalOpen(true);

            console.log('Payroll Response:', result);
        } catch (error) {
            setCalculationError(
                error instanceof Error ? error.message : 'An unexpected error occured.'
            );
        } finally {
            setIsCalculating(false);
        }

    }

    const earningsRows: PayslipRow[] = payrollResult ? [
        { label: 'Base Pay', amount: payrollResult.results.basePay},

        { label: 'Absences', amount: -payrollResult.results.absences},
        { label: 'Undertime', amount: -payrollResult.results.undertime},
        { label: 'Tardy', amount: -payrollResult.results.tardy},

        { label: 'Overtime', amount: payrollResult.results.overtime},
        { label: 'Night Differential', amount: payrollResult.results.nd},
        { label: 'NDOT', amount: payrollResult.results.ndOt},

        { label: 'Special Holiday', amount: payrollResult.results.shReg},
        { label: 'Special Holiday OT', amount: payrollResult.results.shOt},
        { label: 'Special Holiday ND', amount: payrollResult.results.shNd},
        { label: 'Special Holiday NDOT', amount: payrollResult.results.shNdOt},

        { label: 'Legal Holiday', amount: payrollResult.results.lhReg},
        { label: 'Legal Holiday OT', amount: payrollResult.results.lhOt},
        { label: 'Legal Holiday ND', amount: payrollResult.results.lhNd},
        { label: 'Legal Holiday NDOT', amount: payrollResult.results.lhNdOt},

        { label: 'Rest Day Special Holiday', amount: payrollResult.results.rdshReg},
        { label: 'Rest Day Special Holiday OT', amount: payrollResult.results.rdshOt},
        { label: 'Rest Day Special Holiday ND', amount: payrollResult.results.rdshNd},
        { label: 'Rest Day Special Holiday NDOT', amount: payrollResult.results.rdshNdOt},

        { label: 'Rest Day Legal Holiday', amount: payrollResult.results.rdlhReg},
        { label: 'Rest Day Legal Holiday OT', amount: payrollResult.results.rdlhOt},
        { label: 'Rest Day Legal Holiday ND', amount: payrollResult.results.rdlhNd},
        { label: 'Rest Day Legal Holiday NDOT', amount: payrollResult.results.rdlhndOt},

        { label: 'Legal-Special Holiday', amount: payrollResult.results.lhshReg},
        { label: 'Lega-Special Holiday OT', amount: payrollResult.results.lhshOt},
        { label: 'Legal-Special Holiday ND', amount: payrollResult.results.lhshNd},
        { label: 'Legal-Special Holiday NDOT', amount: payrollResult.results.lhshNdOt},

        { label: 'Rest Day Legal-Special Holiday', amount: payrollResult.results.rdlhshReg},
        { label: 'Rest Day Legal-Special Holiday OT', amount: payrollResult.results.rdlhshOt},
        { label: 'Rest Day Legal-Special Holiday ND', amount: payrollResult.results.rdlhshNd},
        { label: 'Rest Day Legal-Special Holiday NDOT', amount: payrollResult.results.rdlhshNdOt},
    ] : [];

    const deductionsRows: PayslipRow[] = payrollResult ? [
        { label: 'SSS', amount: payrollResult.results.sss},
        { label: 'PHIC', amount: payrollResult.results.phic},
        { label: 'HDMF', amount: payrollResult.results.hdmf},
        { label: 'WHT', amount: payrollResult.results.wht}
    ] : [];
        
    const visibleEarningsRows = earningsRows.filter(row => Math.abs(row.amount) >= 0.01);
    const visibleDeductionsRpw = deductionsRows.filter(row => Math.abs(row.amount) >= 0.1);
    
    return (
        <div className="calculator">

            <div className="calculator-header">
                <div>
                    <h1>Payroll Calculator</h1>
                    <p>Enter the employee's payroll information to calculate their payslip.</p>
                </div>
            </div>

            <div className="calculator-stepper">

                <div className={`stepper-item ${currentStep === 1 ? 'active' : ''} ${currentStep != 1 ? 'completed' : ''}`}>
                    {currentStep === 1 ? (
                        <div className="stepper-number">1</div>
                    ) : (
                        <div className="stepper-number">✓</div>
                    )}
                    {/* <div className="stepper-number">1</div> */}
                    <span>Payroll Period</span>
                </div>
                <div className="stepper-line"></div>
                <div className={`stepper-item ${currentStep === 2 ? 'active' : ''} ${![1,2].includes(currentStep) ? 'completed' : ''}`}>
                    {[1,2].includes(currentStep) ? (
                        <div className="stepper-number">2</div>
                    ) : (
                        <div className="stepper-number">✓</div>
                    )}
                    <span>Basic Information</span>
                </div>
                <div className="stepper-line"></div>
                <div className={`stepper-item ${currentStep === 3 ? 'active' : ''} ${![1,2,3].includes(currentStep) ? 'completed' : ''} `}>
                    {[1,2,3].includes(currentStep) ? (
                        <div className="stepper-number">3</div>
                    ) : (
                        <div className="stepper-number">✓</div>
                    )}
                    <span>Attendance</span>
                </div>
                <div className="stepper-line"></div>
                <div className={`stepper-item ${currentStep === 4 ? 'active' : ''}`}>
                    <div className="stepper-number">4</div>
                    <span>Payroll Items</span>
                </div>

            </div>

            <section className="calculator-step" hidden={currentStep !== 1}>

                <div className="step-heading">
                    <span className="step-label">STEP 1 OF 4</span>
                    <h2>Payment Scheme & Payroll Period</h2>
                    <p>Select the employee's payment scheme and payroll period.</p>
                </div>
                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Payroll Information</h3>
                    </div>
                    <div className="calculator-field-grid two-columns">
                        <div className="calculator-field">
                            <label>Payment Scheme</label>
                            <select value={paymentScheme} onChange={paymentSchemeHandleChange}>
                                <option value="Daily">Daily</option>
                                <option value="Semi-Monthly">Semi-Monthly</option>
                                <option value="Monthly">Monthly</option>
                            </select>
                        </div>
                        <div className="calculator-field">
                            <label>Payroll Period</label>
                            <select value={payrollPeriod} onChange={payrollPeriodHandleChange}>
                                <option value="Period 1">Period 1</option>
                                <option value="Period 2">Period 2</option>
                            </select>
                        </div>
                    </div>
                </div>
                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Previous Payroll Information</h3>
                        <span className="field-description">Required when calculating Period 2 SSS contributions.</span>
                    </div>
                    <div className="calculator-field-grid two-columns">
                        <div className="calculator-field">
                            <label>Period 1 Salary</label>
                            <input type="number" min="0" step="0.01" placeholder="Enter Period 1 salary" value={period1Salary} onChange={(e) => setPeriod1Salary(e.target.value == '' ? '' : Number(e.target.value))} disabled={payrollPeriod === 'Period 1'} />
                        </div>
                        <div className="calculator-field">
                            <label>Period 1 SSS Contribution</label>
                            <input type="number" min="0" step="0.01" placeholder="Enter Period 1 SSS amount" value={period1SssAmount} onChange={(e) => setPeriod1SssAmount(e.target.value == '' ? '' : Number(e.target.value))} disabled={payrollPeriod === 'Period 1'} />
                        </div>
                    </div>
                </div>

            </section>

            <section className="calculator-step" hidden={currentStep !== 2}>

                <div className="step-heading">
                    <span className="step-label">STEP 2 OF 4</span>
                    <h2>Basic Salary Information</h2>
                    <p>Provide the employee's salary rate and working hours.</p>
                </div>
                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Salary Details</h3>
                    </div>
                    <div className="calculator-field-grid three-columns">
                        <div className="calculator-field">
                            <label>Monthly Rate</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={monthlyRate} onChange={(e) => setMonthlyRate(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>Daily Rate</label>
                            <input type="number" value={dailyRate === '' ? '' : dailyRate.toFixed(4)} disabled/>
                        </div>
                        <div className="calculator-field">
                            <label>Hours per Day</label>
                            <input type="number" min="0" step="0.5" placeholder="e.g. 8" value={workHours} onChange={(e) => setWorkHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                    <div className="calculator-info">
                        <span className="info-icon">ⓘ</span>
                        <p>Daily Rate is automatically calculated using (Monthly Rate × 12) ÷ 313.</p>
                    </div>
                </div>

            </section>

            <section className="calculator-step" hidden={currentStep !== 3}>

                <div className="step-heading">
                    <span className="step-label">STEP 3 OF 4</span>
                    <h2>Attendance Information</h2>
                    <p>Enter the employee's attendance totals for this payroll period.</p>
                </div>
                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Regular Attendance</h3>
                        <span className="field-description">Enter the total attendance values for the selected period.</span>
                    </div>
                    <div className="calculator-field-grid two-columns">
                        <div className="calculator-field">
                            <label>Total Regular Hours Worked</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={regHours} onChange={(e) => setRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>Total Absences (Days)</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={daysAbsent} onChange={(e) => setDaysAbsent(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>Total Undertime (Minutes)</label>
                            <input type="number" min="0" step="1" placeholder="0" value={minUndertime} onChange={(e) => setMinUndertime(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>Total Tardiness (Minutes)</label>
                            <input type="number" min="0" step="1" placeholder="0" value={minTardy} onChange={(e) => setMinTardy(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

            </section>

            <section className="calculator-step" hidden={currentStep !== 4}>

                <div className="step-heading">
                    <span className="step-label">STEP 4 OF 4</span>
                    <h2>Overtime & Other Payroll Items</h2>
                    <p>Enter additional working hours based on the applicable day and holiday classifications.</p>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Regular Payroll Items</h3>
                    </div>
                    <div className="calculator-field-grid three-columns">
                        <div className="calculator-field">
                            <label>Overtime Hours (OT)</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={otHours} onChange={(e) => setOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>Night Differential Hours (ND)</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={ndHours} onChange={(e) => setNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>Night Differential OT Hours (NDOT)</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={ndOtHours} onChange={(e) => setNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Rest Day (RD)</h3>
                    </div>
                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdRegHours} onChange={(e) => setRdRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdOtHours} onChange={(e) => setRdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdNdHours} onChange={(e) => setRdNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdNdOtHours} onChange={(e) => setRdNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Special Holiday (SH)</h3>
                    </div>
                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={shRegHours} onChange={(e) => setShRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={shOtHours} onChange={(e) => setShOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={shNdHours} onChange={(e) => setShNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={shNdOtHours} onChange={(e) => setShNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Legal Holiday (LH)</h3>
                    </div>
                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhRegHours} onChange={(e) => setLhRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhOtHours} onChange={(e) => setLhOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhNdHours} onChange={(e) => setLhNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhNdOtHours} onChange={(e) => setLhNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Rest Day + Special Holiday (RD + SH)</h3>
                    </div>
                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdShRegHours} onChange={(e) => setRdShRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                                <input type="number" min="0" step="0.01" placeholder="0.00" value={rdShOtHours} onChange={(e) => setRdShOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdShNdHours} onChange={(e) => setRdShNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdShNdOtHours} onChange={(e) => setRdShNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Rest Day + Legal Holiday (RD + LH)</h3>
                    </div>
                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhRegHours} onChange={(e) => setRdLhRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhOtHours} onChange={(e) => setRdLhOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhNdHours} onChange={(e) => setRdLhNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhNdOtHours} onChange={(e) => setRdLhNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Legal Holiday + Special Holiday (LH + SH)</h3>
                    </div>
                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhShRegHours} onChange={(e) => setLhShRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhShOtHours} onChange={(e) => setLhShOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhShNdHours} onChange={(e) => setLhShNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={lhShNdOtHours} onChange={(e) => setLhShNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Rest Day + Legal Holiday + Special Holiday (RD + LH + SH)</h3>
                    </div>

                    <div className="calculator-field-grid four-columns">
                        <div className="calculator-field">
                            <label>Regular Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhShRegHours} onChange={(e) => setRdLhShRegHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>OT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhShOtHours} onChange={(e) => setRdLhShOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>ND Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhShNdHours} onChange={(e) => setRdLhShNdHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>
                        <div className="calculator-field">
                            <label>NDOT Hours</label>
                            <input type="number" min="0" step="0.01" placeholder="0.00" value={rdLhShNdOtHours} onChange={(e) => setRdLhShNdOtHours(e.target.value == '' ? '' : Number(e.target.value))} />
                        </div>

                    </div>
                </div>

                <div className="calculator-card">
                    <div className="calculator-card-header">
                        <h3>Additional Payroll Items</h3>
                        <span className="field-description">Maximum of 3 additional items</span>
                    </div>

                    <div className="additional-item">
                        <h4>Additional Item 1</h4>

                        <div className="calculator-field-grid three-columns">
                            <div className="calculator-field">
                                <label>Type</label>
                                <select value={additionalPayrollType1} onChange={additionalPayrollType1HandleChange}>
                                    <option value="">Select Type</option>
                                    <option value="Additional Income">Additional Income</option>
                                    <option value="Additional Deductions">Additional Deductions</option>
                                    <option value="Loans">Loans</option>
                                </select>
                            </div>
                            <div className="calculator-field">
                                <label>Description</label>
                                <input type="text" placeholder="Enter description" value={additionalPayrollDesc1} onChange={(e) => setAdditionalPayrollDesc1(e.target.value)}/>
                            </div>
                            <div className="calculator-field">
                                <label>Amount</label>
                                <input type="number" min="0" step="0.01" placeholder="0.00" value={additionalPayrollAmount1} onChange={(e) => setAdditionalPayrollAmount1(e.target.value == '' ? '' : Number(e.target.value))} />
                            </div>
                        </div>
                    </div>

                    <div className="additional-item">
                        <h4>Additional Item 2</h4>

                        <div className="calculator-field-grid three-columns">
                            <div className="calculator-field">
                                <label>Type</label>
                                <select value={additionalPayrollType2} onChange={additionalPayrollType2HandleChange}>
                                    {/* TODO: Bind additionalPayrollType2 */}
                                    <option value="">Select Type</option>
                                    <option value="Additional Income">Additional Income</option>
                                    <option value="Additional Deductions">Additional Deductions</option>
                                    <option value="Loans">Loans</option>
                                </select>
                            </div>
                            <div className="calculator-field">
                                <label>Description</label>
                                <input type="text" placeholder="Enter description" value={additionalPayrollDesc2} onChange={(e) => setAdditionalPayrollDesc2(e.target.value)} />
                            </div>
                            <div className="calculator-field">
                                <label>Amount</label>
                                <input type="number" min="0" step="0.01" placeholder="0.00" value={additionalPayrollAmount2} onChange={(e) => setAdditionalPayrollAmount2(e.target.value == '' ? '' : Number(e.target.value))} />
                            </div>
                        </div>
                    </div>

                    <div className="additional-item">
                        <h4>Additional Item 3</h4>

                        <div className="calculator-field-grid three-columns">
                            <div className="calculator-field">
                                <label>Type</label>
                                <select value={additionalPayrollType3} onChange={additionalPayrollType3HandleChange}>
                                    <option value="">Select Type</option>
                                    <option value="Additional Income">Additional Income</option>
                                    <option value="Additional Deductions">Additional Deductions</option>
                                    <option value="Loans">Loans</option>
                                </select>
                            </div>
                            <div className="calculator-field">
                                <label>Description</label>
                                <input type="text" placeholder="Enter description" value={additionalPayrollDesc3} onChange={(e) => setAdditionalPayrollDesc3(e.target.value)} />
                            </div>
                            <div className="calculator-field">
                                <label>Amount</label>
                                <input type="number" min="0" step="0.01" placeholder="0.00" value={additionalPayrollAmount3} onChange={(e) => setAdditionalPayrollAmount3(e.target.value == '' ? '' : Number(e.target.value))} />
                            </div>
                        </div>
                    </div>

                </div>
            </section>

            <div className="calculator-navigation">

                <div className="navigation-left">
                    <button type="button" className="btn-back" onClick={handleBack} hidden={currentStep === 1}>← Back</button>
                </div>

                <div className="navigation-right">
                    <button type="button" className="btn-reset" onClick={handleReset}>Reset</button>
                    <button type="button" className="btn-next" onClick={handleNext} hidden={currentStep === 4 }>Next →</button>
                    <button type="button" className="btn-calculate" onClick={handleCalculate} hidden={currentStep!=4}>Calculate Payroll</button>
                </div>

            </div>

            {isModalOpen && (
                <div className='modal-overlay'>
                    {isCalculating ? (
                        <div className = 'loading-modal'>
                            <div className="loading-spinner"></div>

                            <div className="loading-content">
                                <h2>Calculating Payroll</h2>
                                <p>Please wait while FrankyPay processes your payroll information.</p>
                                <span>This may take a moment...</span>
                            </div>
                        </div>
                    ) : payrollResult ? (
                        <div className="payslip-overlay">

                            <div className="payslip-modal">

                                <div className="payslip-header">
                                    <div className="payslip-branding">
                                        <img src={FPLogo} alt='FP-Logo' className='payslip-logo' />
                                        <h2>FrankyPay</h2>
                                    </div>

                                    <div className="payslip-details">
                                        <span className="payslip-label">PAYROLL STATEMENT</span>
                                        <h2>Employee Payslip</h2>
                                        <p>Payroll Period: {payrollPeriod}</p>
                                    </div>

                                    <button type="button" className="payslip-close" onClick={() => setIsModalOpen(false)}  aria-label="Close payslip">&times;</button>
                                </div>

                                <div className="payslip-body">

                                    <section className="payslip-section">
                                        <div className="payslip-section-heading">
                                            <h3>Earnings</h3>
                                        </div>

                                        <div className="payslip-table">

                                            <div className="payslip-table-header">
                                                <span>Payroll Item</span>
                                                <span>Amount</span>
                                            </div>

                                            {visibleEarningsRows.map((row, index) => (
                                                <div className="payslip-row" key={index}>
                                                    <span>{row.label}</span>
                                                    <span>₱{row.amount.toLocaleString('en-PH', { minimumFractionDigits: 2, maximumFractionDigits: 2})}</span>
                                                </div>
                                            ))}

                                        </div>
                                    </section>

                                    <section className="payslip-section">
                                        <div className="payslip-section-heading">
                                            <h3>Deductions</h3>
                                        </div>

                                        <div className="payslip-table">

                                            <div className="payslip-table-header">
                                                <span>Payroll Item</span>
                                                <span>Amount</span>
                                            </div>

                                            {visibleDeductionsRpw.map((row, index) => (
                                                <div className="payslip-row" key={index}>
                                                    <span>{row.label}</span>
                                                    <span>₱{row.amount.toLocaleString('en-PH', { minimumFractionDigits: 2, maximumFractionDigits: 2})}</span>
                                                </div>
                                            ))}

                                        </div>
                                    </section>

                                    <section className="payslip-summary">

                                        <div className="payslip-summary-row">
                                            <span>Gross Income</span>
                                            <span>₱{payrollResult.grossIncome.toLocaleString('en-PH',{ minimumFractionDigits: 2, maximumFractionDigits: 2 })}</span>
                                        </div>

                                        <div className="payslip-summary-row">
                                            <span>Total Deductions</span>
                                            <span>₱{payrollResult.totalDeductions.toLocaleString('en-PH',{ minimumFractionDigits: 2, maximumFractionDigits: 2 })}</span>
                                        </div>

                                        <div className="payslip-net-pay">
                                            <span>Net Pay</span>
                                            <strong>₱{payrollResult.netPay.toLocaleString('en-PH',{ minimumFractionDigits: 2, maximumFractionDigits: 2 })}</strong>
                                        </div>

                                    </section>

                                </div>

                                <div className="payslip-footer">
                                    <button type="button" className="payslip-close-button" onClick={() => setIsModalOpen(false)}>Close Payslip</button>
                                </div>

                            </div>
                        </div>
                    ) : isError ? (
                        <div className="error-modal">
                            <div className="error-icon">!</div>

                            <div className="error-content">
                                <h2>Unable to Calculate Payroll</h2>
                                <p>
                                    Something wen wrong while processing your payroll.
                                    Please check youir connection and try again.</p>
                            </div>

                            <div className="error-actions">
                                <button type='button' className="error-close-button" onClick={() => setIsModalOpen(false)}>Close</button>
                                <button type="button" className="error-retry-button" onClick={handleCalculate}>Try Again</button>
                            </div>
                            
                        </div>
                    ): null}
                </div>
            )}

        </div>

    );
}

export default Calculator;