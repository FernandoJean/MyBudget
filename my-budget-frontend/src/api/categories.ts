import { Category, CategoryInput, Subcategory } from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  API_BASE_URL,
  authenticatedFetch,
} from "../utils";

export async function createCategory(category: CategoryInput): Promise<string> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/categories`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(category),
  });
  return handleApiResponse<string>(response);
}

export async function getCategories(signal?: AbortSignal): Promise<Category[]> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/categories`, {
    signal,
  });
  return handleApiResponse<Category[]>(response);
}

export async function deleteCategory(id: string): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/categories/${id}`,
    {
      method: "DELETE",
    },
  );
  return handleApiNoContentResponse(response);
}

export async function updateCategory(
  id: string,
  data: CategoryInput,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/categories/${id}`,
    {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(data),
    },
  );
  return handleApiNoContentResponse(response);
}

export async function getSubcategoriesByCategoryId(
  categoryId: string,
  signal?: AbortSignal,
): Promise<Subcategory[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/categories/${categoryId}/subcategories`,
    { signal },
  );
  return handleApiResponse<Subcategory[]>(response);
}
