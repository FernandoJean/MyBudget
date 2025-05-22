import { SubCategory } from "../types/SubCategory";
import { API_BASE_URL } from "../utils/constants";

export async function getAllSubCategories(): Promise<SubCategory[]> {
  const response = await fetch(`${API_BASE_URL}/v1/sub-category`, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });

  if (!response.ok) {
    const contentType = response.headers.get("Content-Type");

    if (contentType?.includes("application/json")) {
      const errorData = await response.json();
      const errorMessage =
        errorData?.message ??
        JSON.stringify(errorData) ??
        "Erro desconhecido ao buscar subcategorias.";
      throw new Error(errorMessage);
    } else {
      const text = await response.text();
      throw new Error(text || "Erro desconhecido ao buscar subcategorias.");
    }
  }

  return response.json();
}
