import { useState } from 'react';
import '../styles/dashboard.css';

function Dashboard() {
    const [selectedRelease, setSelectedRelease] = useState('dec-15-2026-2');

    return (
        <div className="dashboard">

            <header className="dashboard-header">
                <div>
                    <h1>Dashboard</h1>
                    <p>Welcome to your payroll workspace.</p>
                </div>
            </header>

            <section className="dashboard-welcome">
                <div className="welcome-content">
                    <span className="welcome-label">PAYROLL CALCULATOR SYSTEM</span>

                    <h2>Welcome to FrankyPay!</h2>

                    <p>Your payroll calculation, simplified. Manage payroll configurations and calculate your salary with ease.</p>
                </div>
            </section>

            <section className='dashboard-about'>
                <div className='section-heading'>
                    <h2>About FrankyPay</h2>
                    <p>Learn more about the project and what's planned for the future.</p>
                </div>

                <div className="about-intro">
                    <div className="about-intro-content">
                        <h3>A simpler way to calculate payroll.</h3>
                        <p>FrankyPay is a payroll calculation application designed to simplify payroll computations through an organized and easy-to-use interface.</p>
                        <p>The project focuses on providing accurate calculations, detailed payslip breakdowns, and a foundation for additional payroll-related modules.</p>
                    </div>
                </div>

                <div className="about-modules">
                    <h3>Project Modules</h3>

                    <div className="about-module-grid">
                        <div className="about-module-card active">
                            <div className="module-card-header">
                                <span className="module-number">01</span>
                                <span className="module-status">Available</span>
                            </div>
                            <h4>Payroll Calculator</h4>
                            <p>Calculate employee earnings, deductions, and net pay with a detailed payslip breakdown.</p>
                            </div>

                            <div className="about-module-card planned">
                                <div className="module-card-header">
                                    <span className="module-number">02</span>
                                    <span className="module-status">Planned</span>
                                </div>
                                <h4>13th Month Pay</h4>
                                <p>A dedicated module for calculating 13th month pay based on employee earnings and applicable payroll rules.</p>
                            </div>

                            <div className="about-module-card planned">
                                <div className="module-card-header">
                                    <span className="module-number">03</span>
                                    <span className="module-status">Planned</span>
                                </div>
                                <h4>Final Pay</h4>
                                <p>A dedicated module for computing final pay and its corresponding earnings and deductions.</p>
                            </div>
                        </div>
                    </div>
            </section>

            <section className="dashboard-guide">
                <div className="section-heading">
                    <h2>Getting Started</h2>
                    <p>Follow these steps to process payroll.</p>
                </div>

                <div className="guide-grid">

                    <article className="guide-card">
                        <div className="guide-icon">⚙</div>
                        <span className="guide-step">STEP 01</span>
                        <h3>Payroll Configuration</h3>
                        <p>
                            Set your payment scheme and government contribution periods before calculating payroll.
                        </p>
                    </article>

                    <article className="guide-card">
                        <div className="guide-icon">▤</div>
                        <span className="guide-step">STEP 02</span>
                        <h3>Payroll Calculator</h3>
                        <p>
                            Enter your payroll information, attendance, overtime, and other applicable items.
                        </p>
                    </article>

                    <article className="guide-card guide-card-wide">
                        <div className="guide-icon">▧</div>
                        <span className="guide-step">STEP 03</span>
                        <h3>Review Payslip</h3>
                        <p>
                            Review the calculated earnings, deductions, and final net pay.
                        </p>
                    </article>

                </div>
            </section>

            <section className="dashboard-whats-new">

                <div className="section-heading">
                    <h2>What's New!</h2>
                    <p>Explore the latest features, improvements, and fixes in FrankyPay.</p>
                </div>

                <div className="changelog-container">

                    <div className="changelog-sidebar">

                        <span className="changelog-sidebar-label">RELEASE HISTORY</span>

                        <div className="release-date-list">
                            
                            <button type='button' className={`release-date ${selectedRelease === 'dec-15-2026-2' ? 'active' : ''}`} onClick={() => {setSelectedRelease('dec-15-2026-2')}}>
                                <span>Dec 15, 2026 - 2</span>
                                <span className='release-latest'>LATEST</span>
                            </button>
                            <button type="button" className={`release-date ${selectedRelease === 'dec-15-2026' ? 'active' : ''}`} onClick={() => {setSelectedRelease('dec-15-2026')}}>
                                <span>Dec 15, 2026</span>
                            </button>
                            <button type="button" className={`release-date ${selectedRelease === 'dec-12-2026' ? 'active' : ''}`}  onClick={() => {setSelectedRelease('dec-12-2026')}}>
                                <span>Dec 12, 2026</span>
                            </button>
                        </div>
                    </div>

                    <div className="changelog-content">

                        {selectedRelease === 'dec-15-2026-2' && (
                            <div className='release-details'>
                                
                                <div className='release-heading'>
                                    <div>
                                        <span className='release-type'>FRANKYPAY HOTFIX</span>
                                        <h3>December 15, 2026</h3>
                                    </div>
                                    <span className='release-version'>v1.0.2</span>
                                </div>
                                <div className='release-category'>
                                    <h4>Description</h4>
                                    <p>Fixes a boundary issue in PHIC. Additionally, added a saving modal on Configuration. Lastly, fixed a minor typographical issue.</p>
                                </div>
                                <div className='release-category'>
                                    <h4>New Features</h4>
                                    <ul>
                                        <li>Added a saving modal on Configuration.</li>
                                    </ul>

                                    <h4>Issues Fix</h4>
                                    <ul>
                                        <li>Fixed a boundary issue in PHIC, causing an error in Payroll Calculation.</li>
                                        <li>Fixed a typographical error</li>
                                    </ul>
                                </div>
                            </div>
                        )}

                        {selectedRelease === 'dec-15-2026' && (
                            <div className='release-details'>

                                <div className='release-heading'>
                                    <div>
                                        <span className='release-type'>FRANKYPAY HOTFIX</span>
                                        <h3>December 15, 2026</h3>
                                    </div>
                                    <span className='release-version'>v1.0.1</span>
                                </div>
                                <div className='release-category'>
                                    <h4>Description</h4>
                                    <p>Added a new section in Dashboard and added loading and error modal on Payroll Calculator.</p>
                                </div>
                                <div className="release-category">
                                    <h4>New Features</h4>
                                    <ul>
                                        <li>Added a brief explanation about FrankyPay in Dashboard.</li>
                                        <li>Added a loading and error modal for better user feedback during processing.</li>
                                    </ul>
                                </div>
                            </div>
                        )}

                        {selectedRelease === 'dec-12-2026' && (
                            <div className="release-details">

                                <div className="release-heading">
                                    <div>
                                        <span className="release-type">FRANKYPAY INITIAL RELEASE</span>
                                        <h3>December 12, 2026</h3>
                                    </div>
                                    <span className="release-version">v1.0.0</span>
                                </div>
                                <div className="release-category">
                                    <h4>Description</h4>
                                    <p>The initial payroll calculator is now available, featuring payroll configuration, salary calculations, and payslip generation.</p>
                                </div>
                                <div className='release-category'>
                                    <h4>Features</h4>
                                    <ul>
                                        <li>Payroll Configuration</li>
                                        <li>Payroll Calculator</li>
                                        <li>Payslip generation.</li>
                                    </ul>
                                </div>
                            </div>
                        )}
                    </div>
                </div>

            </section>

            <section className="dashboard-reminder">
                <div>
                    <h3>Ready to get started?</h3>
                    <p>
                        Begin by completing your Payroll Configuration.
                    </p>
                </div>
            </section>

        </div>
    );
}

export default Dashboard;