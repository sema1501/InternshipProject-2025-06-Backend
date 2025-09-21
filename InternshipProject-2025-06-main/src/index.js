import React from 'react';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import CoinContextProvider from './context/CoinContext';
import { ThemeProvider } from './context/ThemeContext';
import App from './App';
import './index.css';

const root = createRoot(document.getElementById('root'));

root.render(
  <StrictMode>
    <BrowserRouter>
      <ThemeProvider>
        <CoinContextProvider>
          <App />
        </CoinContextProvider>
      </ThemeProvider>
    </BrowserRouter>
  </StrictMode>
);
