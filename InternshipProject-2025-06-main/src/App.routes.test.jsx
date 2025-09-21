import React from 'react';
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';

jest.mock('axios');

// sweetalert2 güvenli mock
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

// Ağır bileşenleri yalın placeholder'larla değiştir
jest.mock('./components/Navbar/Navbar.jsx', () => () => <div data-testid='navbar' />);
jest.mock('./components/NotificationButton', () => () => <div data-testid='notif' />);

// Sayfaları tek tek mock’la (App.jsx’te hangi rotaya bağlılarsa orada bu placeholder görünecek)
jest.mock('./Pages/Home/Home.jsx', () => () => <div data-testid='home' />);
jest.mock('./Pages/SignIn/SignIn.jsx', () => () => <div data-testid='signin-page' />);
jest.mock('./Pages/SignUp/SignUp.jsx', () => () => <div data-testid='signup-page' />);
jest.mock('./Pages/Profile/Profile.jsx', () => () => <div data-testid='profile-page' />);
jest.mock('./Pages/Admin/Admin.jsx', () => () => <div data-testid='admin-page' />);
jest.mock('./Pages/Coin/Coin.jsx', () => () => <div data-testid='coin-page' />);

import App from './App';

const renderAt = (path) =>
  render(
    <MemoryRouter initialEntries={[path]}>
      <App />
    </MemoryRouter>
  );

describe('App routing smoke tests', () => {
  test.each([
    ['/', 'home'],
    ['/signin', 'signin-page'],
    ['/signup', 'signup-page'],
    ['/profile', 'profile-page'],
    ['/admin', 'admin-page'],
    ['/coin/bitcoin', 'coin-page'],
  ])('navigates to %s', (path, testId) => {
    renderAt(path);
    expect(screen.getByTestId(testId)).toBeInTheDocument();
  });
});

