import { Subcategory, SubcategoryInput } from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
} from "../utils";

export async function createSubcategory(
  subcategory: SubcategoryInput,
  signal?: AbortSignal,
): Promise<string> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(subcategory),
      signal,
    },
  );

  return handleApiResponse<string>(response);
}

export async function getAllSubcategories(
  signal?: AbortSignal,
): Promise<Subcategory[]> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories`,
    { signal },
  );

  return handleApiResponse<Subcategory[]>(response);
}

export async function deleteSubcategory(
  id: string,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories/${id}`,
    {
      method: "DELETE",
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}

export async function updateSubcategory(
  id: string,
  data: SubcategoryInput,
  signal?: AbortSignal,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories/${id}`,
    {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
      signal,
    },
  );

  return handleApiNoContentResponse(response);
}
