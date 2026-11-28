import { extractFileNameFromContentDisposition } from './content-disposition-file-name';

describe('extractFileNameFromContentDisposition', () => {
  const fallbackFileName = 'fallback.pdf';

  it.each([
    ['attachment; filename=Gabriel-Lima-Resume.pdf', 'Gabriel-Lima-Resume.pdf'],
    ['attachment; filename="Gabriel Lima Resume.pdf"', 'Gabriel Lima Resume.pdf'],
    [
      "attachment; filename=Gabriel-Lima-Resume.pdf; filename*=UTF-8''Gabriel-Lima-Resume.pdf",
      'Gabriel-Lima-Resume.pdf',
    ],
  ])('extracts the file name from "%s"', (header, expectedFileName) => {
    expect(extractFileNameFromContentDisposition(header, fallbackFileName)).toBe(expectedFileName);
  });

  it.each([[null], [''], ['attachment']])('falls back for header %j', (header) => {
    expect(extractFileNameFromContentDisposition(header, fallbackFileName)).toBe(fallbackFileName);
  });
});
