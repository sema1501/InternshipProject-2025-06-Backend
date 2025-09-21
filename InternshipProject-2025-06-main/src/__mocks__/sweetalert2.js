module.exports = {
  __esModule: true,
  default: {
    fire: jest.fn(),
    mixin: jest.fn(() => ({
      fire: jest.fn(),
      showLoading: jest.fn(),
      close: jest.fn(),
      stopTimer: jest.fn(),
      resumeTimer: jest.fn(),
    })),
  },
};

