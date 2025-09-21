import React from 'react';
import { render, screen, fireEvent } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';

// sweetalert2 güvenli mock
jest.mock('sweetalert2', () => ({
  fire: jest.fn(),
  mixin: jest.fn(() => ({ fire: jest.fn() })),
  default: { fire: jest.fn(), mixin: jest.fn(() => ({ fire: jest.fn() })) },
}));
import Swal from 'sweetalert2';

// useNavigate'i yakalayalım
const mockNavigate = jest.fn();
jest.mock('react-router-dom', () => {
  const actual = jest.requireActual('react-router-dom');
  return { ...actual, useNavigate: () => mockNavigate };
});

// apiService.login mock
const loginMock = jest.fn().mockResolvedValue({ token: 'fake-jwt' });
jest.mock('../../services/apiService', () => ({
  __esModule: true,
  default: { login: (...args) => loginMock(...args) },
}));

import SignIn from './SignIn.jsx';

describe('SignIn form', () => {
  beforeEach(() => {
    jest.clearAllMocks();
  });

  test('başarılı girişte apiService.login, Swal.fire ve navigate çağrılır', async () => {
    const { container, findByRole } = render(
      <MemoryRouter>
        <SignIn />
      </MemoryRouter>
    );

    // Form ve inputları olabildiğince esnek seç (ilk iki input: email & password varsayımı)
    const form = container.querySelector('form');
    const inputs = form ? form.querySelectorAll('input') : [];

    // Emniyet: en az iki input bekliyoruz
    expect(inputs.length).toBeGreaterThanOrEqual(2);

    // Değerleri yaz
    fireEvent.input(inputs[0], { target: { value: 'a@a.com' } });
    fireEvent.input(inputs[1], { target: { value: '123456' } });

    // Gönder
    if (form) {
      fireEvent.submit(form);
    } else {
      // Eğer form yoksa bir "Giriş"/"Sign In"/"Login" butonu arayıp tıkla
      const submitBtn =
        (await findByRole('button', { name: /giriş|sign in|login/i })) || null;
      submitBtn && fireEvent.click(submitBtn);
    }

    // login çağrılandı mı?
    expect(loginMock).toHaveBeenCalled();

    // başarı bildirimi geldi mi?
    expect(Swal.fire).toHaveBeenCalled();

    // yönlendirme denendi mi?
    expect(mockNavigate).toHaveBeenCalled();
  });

  test('hatalı girişte hata bildirimi gösterilir', async () => {
    loginMock.mockRejectedValueOnce(new Error('Invalid credentials'));

    const { container, findByRole } = render(
      <MemoryRouter>
        <SignIn />
      </MemoryRouter>
    );

    const form = container.querySelector('form');
    const inputs = form ? form.querySelectorAll('input') : [];
    expect(inputs.length).toBeGreaterThanOrEqual(2);

    fireEvent.input(inputs[0], { target: { value: 'bad@user.com' } });
    fireEvent.input(inputs[1], { target: { value: 'wrong' } });

    if (form) {
      fireEvent.submit(form);
    } else {
      const submitBtn =
        (await findByRole('button', { name: /giriş|sign in|login/i })) || null;
      submitBtn && fireEvent.click(submitBtn);
    }

    // Hata için Swal.fire beklenir (başarıdan farklı bir config olabilir ama çağrı olması yeterli)
    expect(Swal.fire).toHaveBeenCalled();
    // Başarısızlıkta navigate olmaması muhtemel
  });
});

