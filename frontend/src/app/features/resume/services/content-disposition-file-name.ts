const FILE_NAME_PATTERN = /filename=(?:"([^"]+)"|([^;]+))/i;

export function extractFileNameFromContentDisposition(
  contentDispositionHeader: string | null,
  fallbackFileName: string,
): string {
  const fileNameMatch = contentDispositionHeader?.match(FILE_NAME_PATTERN);
  const extractedFileName = (fileNameMatch?.[1] ?? fileNameMatch?.[2])?.trim();

  return extractedFileName ? extractedFileName : fallbackFileName;
}
