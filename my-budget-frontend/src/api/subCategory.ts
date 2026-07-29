import { Subcategory, SubcategoryInput } from "../types";
import {
  handleApiNoContentResponse,
  handleApiResponse,
  authenticatedFetch,
  API_BASE_URL,
} from "../utils";

export async function createSubcategory(
  subcategory: SubcategoryInput,
): Promise<string> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories`,
    {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(subcategory),
    },
  );

  return handleApiResponse<string>(response);
}

export async function getAllSubcategories(): Promise<Subcategory[]> {
  const response = await authenticatedFetch(`${API_BASE_URL}/v1/subcategories`);

  return handleApiResponse<Subcategory[]>(response);
}

export async function deleteSubcategory(id: string): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories/${id}`,
    {
      method: "DELETE",
    },
  );

  return handleApiNoContentResponse(response);
}

export async function updateSubcategory(
  id: string,
  data: SubcategoryInput,
): Promise<void> {
  const response = await authenticatedFetch(
    `${API_BASE_URL}/v1/subcategories/${id}`,
    {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    },
  );

  return handleApiNoContentResponse(response);
}
