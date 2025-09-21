import React from 'react';
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';

jest.mock('axios');

jest.mock('sweetalert2', () => ({
  fire: jest.fn(),
  mixin: jest.fn(() => ({ fire: jest.fn() })),
  default: { fire: jest.fn(), mixin: jest.fn(() => ({ fire: jest.fn() })) },
}));

// Theme context mock
jest.mock('./context/ThemeContext.jsx', () => ({
  ThemeProvider: ({ children }) => <>{children}</>,
  useTheme: () => ({ theme: 'light', toggleTheme: jest.fn() }),
}));

// Coin context mock
jest.mock('./context/CoinContext.jsx', () => {
  const React = require('react');
  const value = {
    allCoin: [],
    currency: 'usd',
    coinSymbol: '$',
    marketCap: [],
    watchList: [],
    setCurrency: jest.fn(),
  };
  return {
    CoinContext: React.createContext(value),
    CoinProvider: ({ children }) => <>{children}</>,
  };
});

// Ağır bileşenleri yalınlaştır
jest.mock('./components/Navbar/Navbar.jsx', () => () => <div data-testid='navbar' />);
jest.mock('./components/NotificationButton', () => () => <div data-testid='notif' />);
jest.mock('./Pages/Home/Home.jsx', () => () => <div data-testid='home' />);

import App from './App';

test('App renders without crashing', () => {
  render(
    <MemoryRouter>
      <App />
    </MemoryRouter>
  );
  // Basit bir doğrulama: mocklanan elemanlar görünüyor mu?
  expect(screen.getByTestId('home')).toBeInTheDocument();
  expect(screen.getByTestId('navbar')).toBeInTheDocument();
});

