async function extractErrorMessage(response: Response): Promise<string> {
  const contentType = response.headers.get("Content-Type");

  if (contentType?.includes("application/json")) {
    try {
      const errorData = await response.json();

      if (typeof errorData === "string") return errorData;
      if (errorData?.message) return errorData.message;
      if (errorData?.title) return errorData.title;

      return JSON.stringify(errorData);
    } catch {
      // Fallback caso falhe o parse do JSON
    }
  }

  const text = await response.text();
  if (text.trim()) return text;

  return `Erro ${response.status}: ${response.statusText || "Erro desconhecido."}`;
}

export async function handleApiResponse<T = unknown>(
  response: Response,
): Promise<T> {
  if (!response.ok) {
    throw new Error(await extractErrorMessage(response));
  }

  if (
    response.status === 204 ||
    response.headers.get("Content-Length") === "0"
  ) {
    return {} as T;
  }

  return response.json();
}

export async function handleApiNoContentResponse(
  response: Response,
): Promise<void> {
  if (!response.ok) {
    throw new Error(await extractErrorMessage(response));
  }
}
