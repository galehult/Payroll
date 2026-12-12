import { useState } from 'react';
import '../styles/sidebar.css';
import FPLogo from '/src/assets/FP-Logo.png';

export type PageKey = 'dashboard' | 'configuration' | 'calculator'

interface SidebarProps {
  isMobileOpen: boolean;
  currentActive: PageKey;
  onNavigate: (page: PageKey) => void;
}

function Sidebar({ isMobileOpen, currentActive, onNavigate }: SidebarProps) {

    const [isCollapsed, setIsCollapsed] = useState(false);

    return (
        <aside className={`sidebar ${isCollapsed ? 'collapsed' : ''} ${isMobileOpen ? 'mobile-open' : ''}`}>
            <div className="sidebar-brand">
                <div className="sidebar-logo">
                    <img src={FPLogo} alt="FP Logo"></img>
                </div>
                <div className="sidebar-brand-text">
                    <h2>FrankyPay</h2>
                    <span>Payroll Management</span>
                </div>
            </div>

            <a
                href="https://jolo-portfolio-one.vercel.app/"
                className="portfolio-link"
                rel="noopener noreferrer"
            >
                <span className="portfolio-link-icon">←</span>
                <span className="portfolio-link-label">Return to Portfolio</span>
            </a>

            <nav className="sidebar-navigation">
                <span className="sidebar-section-label">
                    MENU
                </span>
                <div className="sidebar-nav-items">
                    <button className={`sidebar-nav-item ${currentActive === 'dashboard' ? 'active' : ''}`} onClick={() => onNavigate('dashboard')}>
                        <span className="sidebar-nav-icon">⌂</span>
                        <span className="sidebar-nav-label">Dashboard</span>
                    </button>
                    <button className={`sidebar-nav-item ${currentActive === 'configuration' ? 'active' : ''}`} onClick={() => onNavigate('configuration')}>
                        <span className="sidebar-nav-icon">⚙</span>
                        <span className="sidebar-nav-label">
                            Payroll Configuration
                        </span>
                    </button>
                    <button className={`sidebar-nav-item ${currentActive === 'calculator' ? 'active' : ''}`} onClick={() => onNavigate('calculator')}>
                        <span className="sidebar-nav-icon">▤</span>
                        <span className="sidebar-nav-label">
                            Payroll Calculator
                        </span>
                    </button>
                </div>
            </nav>

            <div className="sidebar-footer">
                <span>FrankyPay</span>
                <small>Payroll Calculator</small>
            </div>

            <button
                type="button"
                className="sidebar-toggle"
                onClick={() => setIsCollapsed(!isCollapsed)}
                aria-label="Toggle sidebar"
            >
                {isCollapsed ? '›' : '‹'}
            </button>
        </aside>
    );
}

export default Sidebar;