export async function handleApiResponse<T = any>(
  response: Response
): Promise<T> {
  if (!response.ok) {
    const contentType = response.headers.get("Content-Type");
    if (contentType?.includes("application/json")) {
      const errorData = await response.json();
      const errorMessage =
        errorData?.message ?? JSON.stringify(errorData) ?? "Erro desconhecido.";
      throw new Error(errorMessage);
    } else {
      const text = await response.text();
      throw new Error(text || "Erro desconhecido.");
    }
  }

  return response.json();
}
