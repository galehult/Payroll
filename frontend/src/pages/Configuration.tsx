import { useState, type ChangeEvent } from 'react';
import '../styles/configuration.css';

interface ConfigurationProps {
    sssSelectedPeriod: string;
    setSssSelectedPeriod: (value: string) => void;

    phicSelectedPeriod: string;
    setPhicSelectedPeriod: (value: string) => void;

    hdmfSelectedPeriod: string;
    setHdmfSelectedPeriod: (value: string) => void;
}

function Configuration({ sssSelectedPeriod, setSssSelectedPeriod, phicSelectedPeriod, setPhicSelectedPeriod, hdmfSelectedPeriod, setHdmfSelectedPeriod }: ConfigurationProps) {
    const sssHandleChange = (e: ChangeEvent<HTMLSelectElement>) => {  setSssSelectedPeriod(e.target.value) };
    const phicHandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setPhicSelectedPeriod(e.target.value) };
    const hdmfHandleChange = (e: ChangeEvent<HTMLSelectElement>) => { setHdmfSelectedPeriod(e.target.value) };
    const [otRate, setOtRate] = useState<number | "">(1.3000);
    const [ndRate, setNdRate] = useState<number | "">(0.1000);
    const [ndOtRate, setNdOtRate] = useState<number | "">(1.3700);
    const [rdRegRate, setRdRegRate] = useState<number | "">(1.3000);
    const [rdOtRate, setRdOtRate] = useState<number | "">(1.6900);
    const [rdNdRate, setRdNdRate] = useState<number | "">(1.4300);
    const [rdNdOtRate, setRdNdOtRate] = useState<number | "">(1.8590);
    const [shRegRate, setShRegRate] = useState<number | "">(0.3000);
    const [shOtRate, setShOtRate] = useState<number | "">(1.6900);
    const [shNdRate, setShNdRate] = useState<number | "">(0.4300);
    const [shNdOtRate, setShNdOtRate] = useState<number | "">(1.8590);
    const [lhRegRate, setLhRegRate] = useState<number | "">(1.0000);
    const [lhOtRate, setLhOtRate] = useState<number | "">(2.6000);
    const [lhNdRate, setLhNdRate] = useState<number | "">(1.2000);
    const [lhNdOtRate, setLhNdOtRate] = useState<number | "">(2.8600);
    const [rdShRegRate, setRdShRegRate] = useState<number | "">(1.5000);
    const [rdShOtRate, setRdShOtRate] = useState<number | "">(1.9500);
    const [rdShNdRate, setRdShNdRate] = useState<number | "">(1.6500);
    const [rdShNdOtRate, setRdShNdOtRate] = useState<number | "">(2.1450);
    const [rdLhRegRate, setRdLhRegRate] = useState<number | "">(2.6000);
    const [rdLhOtRate, setRdLhOtRate] = useState<number | "">(3.3800);
    const [rdLhNdRate, setRdLhNdRate] = useState<number | "">(2.8600);
    const [rdLhNdOtRate, setRdLhNdOtRate] = useState<number | "">(3.7190);
    const [lhShRegRate, setLhShRegRate] = useState<number | "">(1.6000);
    const [lhShOtRate, setLhShOtRate] = useState<number | "">(3.3800);
    const [lhShNdRate, setLhShNdRate] = useState<number | "">(1.8600);
    const [lhShNdOtRate, setLhShNdOtRate] = useState<number | "">(3.7180);
    const [rdLhShRegRate, setRdLhShRegRate] = useState<number | "">(3.0000);
    const [rdLhShOtRate, setRdLhShOtRate] = useState<number | "">(3.3800);
    const [rdLhShNdRate, setRdLhShNdRate] = useState<number | "">(3.3000);
    const [rdLhShNdOtRate, setRdLhShNdOtRate] = useState<number | "">(4.290);

    const [isModalOpen, setIsModalOpen] = useState(false);

    function handleReset() {
        setSssSelectedPeriod("Period 1 and 2");
        setPhicSelectedPeriod("Period 1 and 2");
        setHdmfSelectedPeriod("Period 1 and 2");
        setOtRate(1.3000);
        setNdRate(0.1000);
        setNdOtRate(1.3700);
        setRdRegRate(1.3000);
        setRdOtRate(1.6900);
        setRdNdRate(1.4300);
        setRdNdOtRate(1.8590);
        setShRegRate(0.3000);
        setShOtRate(1.6900);
        setShNdRate(0.4300);
        setShNdOtRate(1.8590);
        setLhRegRate(1.0000);
        setLhOtRate(2.6000);
        setLhNdRate(1.2000);
        setLhNdOtRate(2.8600);
        setRdShRegRate(1.5000);
        setRdShOtRate(1.9500);
        setRdShNdRate(1.6500);
        setRdShNdOtRate(2.1450);
        setRdLhRegRate(2.6000);
        setRdLhOtRate(3.3800);
        setRdLhNdRate(2.8600);
        setRdLhNdOtRate(3.7190);
        setLhShRegRate(1.6000);
        setLhShOtRate(3.3800);
        setLhShNdRate(1.8600);
        setLhShNdOtRate(3.7180);
        setRdLhShRegRate(3.0000);
        setRdLhShOtRate(3.3800);
        setRdLhShNdRate(3.3000);
        setRdLhShNdOtRate(4.290);
    }

    function handleSave() {
        const configuration = {
            payrollRatesConfig: {
                Ot: otRate,
                ND: ndRate,
                NDOt: ndOtRate,
                RDReg: rdRegRate,
                RDOt: rdOtRate,
                RDND: rdNdRate,
                RDNDOt: rdNdOtRate,
                SHReg: shRegRate,
                SHOt: shOtRate,
                SHND: shNdRate,
                SHNDOt: shNdOtRate,
                LhRegRate: lhRegRate,
                LHOt: lhOtRate,
                LHND: lhNdRate,
                LHNDOt: lhNdOtRate,
                RDSHReg: rdShRegRate,
                RDSHOt: rdShOtRate,
                RDSHND: rdShNdRate,
                RDSHNDOt: rdShNdOtRate,
                RDLHReg: rdLhRegRate,
                RDLHOt: rdLhOtRate,
                RDLHND: rdLhNdRate,
                RDLHNDOt: rdLhNdOtRate,
                LHSHReg: lhShRegRate,
                LHSHOt: lhShOtRate,
                LHSHND: lhShNdRate,
                LHSHNDOt: lhShNdOtRate,
                RDLHSHReg: rdLhShRegRate,
                RDLHSHOt: rdLhShOtRate,
                RDLHSHND: rdLhShNdRate,
                RDLHSHNDOt: rdLhShNdOtRate
            },
            contributionConfig: {
                SSSContributionPeriod: sssSelectedPeriod,
                PHICContributionPeriod: phicSelectedPeriod,
                HDMFContributionPeriod: hdmfSelectedPeriod
            }
            
        };
        console.log(configuration);

        setIsModalOpen(true);
    }

    return (
        <div className="configuration">

            <div className="configuration-header">
                <h1>Payroll Configuration</h1>
                <p>Manage government contribution periods and payroll computation rates.</p>
            </div>

            <section className="configuration-section">

                <div className="section-heading">
                    <h2>Government Contribution Periods</h2>
                    <p>Configure the applicable contribution periods for each government agency.</p>
                </div>

                <div className="contribution-grid">
                    <article className="configuration-card">
                        <div className="configuration-card-header">
                            <h3>SSS</h3>
                            <span>Social Security System</span>
                        </div>

                        <div className="configuration-field">
                            <label htmlFor="sss-period">Contribution Period</label>

                            <select id="sss-period" name="sssSelectedPeriod" value={sssSelectedPeriod} onChange={sssHandleChange}>
                                <option value="Period 1 and 2">Period 1 and 2</option>
                                <option value="Period 2">Period 2</option>
                            </select>
                        </div>
                    </article>

                    <article className="configuration-card">
                        <div className="configuration-card-header">
                            <h3>PHIC</h3>
                            <span>PhilHealth</span>
                        </div>

                        <div className="configuration-field">
                            <label htmlFor="phic-period">Contribution Period</label>

                            <select id="phic-period" name="phicSelectedPeriod" value={phicSelectedPeriod} onChange={phicHandleChange}>
                                <option value="Period 1 and 2">Period 1 and 2</option>
                                <option value="Period 1">Period 1</option>
                                <option value="Period 2">Period 2</option>
                            </select>
                        </div>
                    </article>

                    <article className="configuration-card">
                        <div className="configuration-card-header">
                            <h3>HDMF</h3>
                            <span>Pag-IBIG Fund</span>
                        </div>

                        <div className="configuration-field">
                            <label htmlFor="hdmf-period">Contribution Period</label>

                            <select id="hdmf-period" name="hdmfSelectedPeriod" value={hdmfSelectedPeriod} onChange={hdmfHandleChange}>
                                <option value="Period 1 and 2">Period 1 and 2</option>
                                <option value="Period 1">Period 1</option>
                                <option value="Period 2">Period 2</option>
                            </select>
                        </div>
                    </article>

                </div>
            </section>

            <section className="configuration-section">

                <div className="section-heading">
                    <h2>Payroll Rates</h2>
                    <p>Manage the rates used in payroll calculations.</p>
                </div>

                <article className="configuration-card rate-card">
                    
                    <div className="configuration-card-header">
                        <h3>Regular Day</h3>
                        <span>Regular working day rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={1} disabled />
                        </div>

                        <div className='configuration-field'>
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={otRate} onChange={(e) => setOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className='configuration-field'>
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={ndRate} onChange={(e) => setNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className='configuration-field'>
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={ndOtRate} onChange={(e) => setNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>
                    </div>
                </article>

                <article className="configuration-card rate-card">

                    <div className="configuration-card-header">
                        <h3>Rest Day</h3>
                        <span>Rest Day working rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={rdRegRate} onChange={(e) => setRdRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={rdOtRate} onChange={(e) => setRdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={rdNdRate} onChange={(e) => setRdNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={rdNdOtRate} onChange={(e) => setRdNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

                <article className="configuration-card rate-card">

                    <div className="configuration-card-header">
                        <h3>Special Holiday</h3>
                        <span>Special non-working holiday rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={shRegRate} onChange={(e) => setShRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={shOtRate} onChange={(e) => setShOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={shNdRate} onChange={(e) => setShNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={shNdOtRate} onChange={(e) => setShNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

                <article className="configuration-card rate-card">

                    <div className="configuration-card-header">
                        <h3>Legal Holiday</h3>
                        <span>Regular holiday rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={lhRegRate} onChange={(e) => setLhRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={lhOtRate} onChange={(e) => setLhOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={lhNdRate} onChange={(e) => setLhNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={lhNdOtRate} onChange={(e) => setLhNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

                <article className="configuration-card rate-card">
                    <div className="configuration-card-header">
                        <h3>Rest Day + Special Holiday</h3>
                        <span>Combined holiday rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={rdShRegRate} onChange={(e) => setRdShRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={rdShOtRate} onChange={(e) => setRdShOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={rdShNdRate} onChange={(e) => setRdShNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={rdShNdOtRate} onChange={(e) => setRdShNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

                <article className="configuration-card rate-card">
                    <div className="configuration-card-header">
                        <h3>Rest Day + Legal Holiday</h3>
                        <span>Combined holiday rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={rdLhRegRate} onChange={(e) => setRdLhRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                            {/* Bind rdLhRegRate / setRdLhRegRate */}
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={rdLhOtRate} onChange={(e) => setRdLhOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={rdLhNdRate} onChange={(e) => setRdLhNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={rdLhNdOtRate} onChange={(e) => setRdLhNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

                <article className="configuration-card rate-card">
                    <div className="configuration-card-header">
                        <h3>Legal Holiday + Special Holiday</h3>
                        <span>Combined holiday rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={lhShRegRate} onChange={(e) => setLhShRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={lhShOtRate} onChange={(e) => setLhShOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={lhShNdRate} onChange={(e) => setLhShNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={lhShNdOtRate} onChange={(e) => setLhShNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

                <article className="configuration-card rate-card">
                    <div className="configuration-card-header">
                        <h3>Rest Day + Legal + Special Holiday</h3>
                        <span>Combined holiday rates</span>
                    </div>

                    <div className="rate-grid">

                        <div className="configuration-field">
                            <label>Regular Rate</label>
                            <input type="number" min="0" step="any" value={rdLhShRegRate} onChange={(e) => setRdLhShRegRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Overtime Rate</label>
                            <input type="number" min="0" step="any" value={rdLhShOtRate} onChange={(e) => setRdLhShOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential Rate</label>
                            <input type="number" min="0" step="any" value={rdLhShNdRate} onChange={(e) => setRdLhShNdRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                        <div className="configuration-field">
                            <label>Night Differential OT Rate</label>
                            <input type="number" min="0" step="any" value={rdLhShNdOtRate} onChange={(e) => setRdLhShNdOtRate(e.target.value == "" ? "" : Number(e.target.value))} />
                        </div>

                    </div>
                </article>

            </section>

            <div className="configuration-actions">

                <button type="button" className="configuration-reset" onClick={handleReset}>
                    Reset to Defaults
                </button>

                <button type="button" className="configuration-save" onClick={handleSave}>
                    Save Configuration

                </button>

            </div>

            {isModalOpen && (
                <div className='modal-overlay'>
                    <div className='saving-modal'>
                        <div className='saving-content'>
                            <h2>Saving Successful</h2>
                            <p>Sucessfully saved configurations.</p>
                        </div>

                        <div className='saving-footer'>
                            <button type='button' className='btn-close' onClick={() => setIsModalOpen(false)} aria-label='Close'>Close</button>
                        </div>
                    </div>
                </div>
            )}

        </div>
    );
}

export default Configuration;