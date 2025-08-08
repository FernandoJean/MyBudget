import { Category, CategoryInput } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function createCategory(category: CategoryInput) {
  const response = await fetch(`${API_BASE_URL}/v1/categories`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(category),
  });

  return handleApiResponse<string>(response);
}

export async function getCategories(): Promise<Category[]> {
  const response = await fetch(`${API_BASE_URL}/v1/categories`);

  return handleApiResponse<Category[]>(response);
}
