import "@testing-library/jest-dom";
jest.mock("sweetalert2");

// Orijinalleri sakla
const realWarn = console.warn;
const realError = console.error;

let warnSpy;
let errorSpy;

beforeAll(() => {
  // React Router future flag uyarılarını sustur
  warnSpy = jest.spyOn(console, "warn").mockImplementation((...args) => {
    const first = args[0];
    if (typeof first === "string" && first.includes("React Router Future Flag Warning")) {
      return;
    }
    realWarn(...args);
  });

  // jsdom CSS parse hatasını (ve Swal ilgili stylesheet gürültüsünü) sustur
  errorSpy = jest.spyOn(console, "error").mockImplementation((...args) => {
    const first = args[0];

    const isCssParseError =
      (first instanceof Error && /Could not parse CSS stylesheet/i.test(first.message)) ||
      (typeof first === "string" && /Could not parse CSS stylesheet/i.test(first));

    const isSwalStylesheetNoise =
      (typeof first === "string" && /sweetalert2/i.test(first) && /stylesheet/i.test(first)) ||
      (first instanceof Error && /sweetalert2/i.test(first.stack || ""));

    if (isCssParseError || isSwalStylesheetNoise) {
      return;
    }
    realError(...args);
  });
});

afterAll(() => {
  if (warnSpy?.mockRestore) warnSpy.mockRestore();
  if (errorSpy?.mockRestore) errorSpy.mockRestore();
});

