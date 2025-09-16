import '@testing-library/jest-dom';
jest.mock('axios'); // tüm testler başlamadan axios'u mockla
const origWarn = global.console.warn;
global.console.warn = (...args) => {
  const msg = String(args[0] || '');
  if (msg.includes('React Router Future Flag Warning')) return;
  if (msg.includes('v7_relativeSplatPath')) return;
  if (msg.includes('v7_startTransition')) return;
  origWarn(...args);
};
