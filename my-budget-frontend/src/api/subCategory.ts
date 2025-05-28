import { SubCategory } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function getAllSubCategories(): Promise<SubCategory[]> {
  const response = await fetch(`${API_BASE_URL}/v1/sub-category`, {
    method: "GET",
    headers: {
      "Content-Type": "application/json",
    },
  });

  return handleApiResponse(response);
}
