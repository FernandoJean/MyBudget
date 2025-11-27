import { Category, CategoryInput, Subcategory } from "../types";
import {
  API_BASE_URL,
  handleApiNoContentResponse,
  handleApiResponse,
} from "../utils";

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

export async function deleteCategory(id: string) {
  const response = await fetch(`${API_BASE_URL}/v1/categories/${id}`, {
    method: "DELETE",
  });

  return handleApiNoContentResponse(response);
}

export async function updateCategory(id: string, data: CategoryInput) {
  const response = await fetch(`${API_BASE_URL}/v1/categories/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(data),
  });

  return handleApiNoContentResponse(response);
}

export async function getSubcategoriesByCategoryId(
  categoryId: string
): Promise<Subcategory[]> {
  const response = await fetch(
    `${API_BASE_URL}/v1/categories/${categoryId}/subcategories`
  );
  return handleApiResponse<Subcategory[]>(response);
}
