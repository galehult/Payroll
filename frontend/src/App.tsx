import { useState } from 'react';
import Sidebar, { type PageKey } from './components/Sidebar';
import Dashboard from './pages/Dashboard';
import Configuration from './pages/Configuration';
import Calculator from './pages/Calculator';

function App() {
  const [isOpen, setIsOpen] = useState(false);
  const [currentPage, setCurrentPage] = useState<PageKey>('dashboard');
  const [sssSelectedPeriod, setSssSelectedPeriod] = useState('Period 1 and 2');
  const [phicSelectedPeriod, setPhicSelectedPeriod] = useState('Period 1 and 2');
  const [hdmfSelectedPeriod, setHdmfSelectedPeriod] = useState('Period 1 and 2');

  function handleNavigation(page: PageKey) {
    setCurrentPage(page);
    setIsOpen(false);
  }

  return (
    <div className="app-container">

      <header className="mobile-header">
        <button type="button" className="mobile-menu-button" onClick={() => setIsOpen(!isOpen)} aria-label="Open navigation menu">
          ☰
        </button>
        <span className="mobile-header-brand">FrankyPay</span>
      </header>

      <Sidebar isMobileOpen={isOpen} currentActive={currentPage} onNavigate={handleNavigation} />

      {isOpen && (
        <div className="mobile-sidebar-backdrop" onClick={() => setIsOpen(false)}/>
      )}

      <main className="app-main">
        {currentPage === 'dashboard' && <Dashboard />}
        {currentPage === 'configuration' &&
          (<Configuration 
            sssSelectedPeriod={sssSelectedPeriod} 
            setSssSelectedPeriod={setSssSelectedPeriod}
            phicSelectedPeriod={phicSelectedPeriod}
            setPhicSelectedPeriod={setPhicSelectedPeriod}
            hdmfSelectedPeriod={hdmfSelectedPeriod}
            setHdmfSelectedPeriod={setHdmfSelectedPeriod}
          />
        )}
        {currentPage === 'calculator' && 
        (<Calculator 
            sssSelectedPeriod={sssSelectedPeriod}
            phicSelectedPeriod={phicSelectedPeriod}
            hdmfSelectedPeriod={hdmfSelectedPeriod}
          />
        )}
      </main>

    </div>
  );
}

export default App;