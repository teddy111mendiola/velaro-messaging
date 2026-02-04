export async function downloadBlobFromResponse(response: Response) {
  const fileName = getFileNameFromHeaders(response);
  const blob = await response.blob();
  const url = window.URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = fileName;
  a.click();
  window.URL.revokeObjectURL(url);
}

function getFileNameFromHeaders(response: Response): string {
  const disposition = response.headers.get("Content-Disposition");
  if (!disposition) return "download"; // fallback

  const filenameMatch = disposition.match(
    /filename\*?=(?:UTF-8'')?["']?([^"';\n]+)["']?/i
  );
  return filenameMatch?.[1] ?? "download";
}
