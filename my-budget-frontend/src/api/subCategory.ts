import { Subcategory, SubcategoryInput } from "../types";
import {
  API_BASE_URL,
  handleApiNoContentResponse,
  handleApiResponse,
} from "../utils";

export async function createSubcategory(category: SubcategoryInput) {
  const response = await fetch(`${API_BASE_URL}/v1/subcategories`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(category),
  });

  return handleApiResponse<string>(response);
}

export async function getAllSubcategories(): Promise<Subcategory[]> {
  const response = await fetch(`${API_BASE_URL}/v1/subcategories`, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });

  return handleApiResponse(response);
}

export async function deleteSubcategory(id: string) {
  const response = await fetch(`${API_BASE_URL}/v1/subcategories/${id}`, {
    method: "DELETE",
  });

  return handleApiNoContentResponse(response);
}

export async function updateSubcategory(id: string, data: SubcategoryInput) {
  const response = await fetch(`${API_BASE_URL}/v1/subcategories/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(data),
  });

  return handleApiNoContentResponse(response);
}
