import { CreateUserInput, UserResponse } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function createUser(user: CreateUserInput): Promise<UserResponse> {
  const response = await fetch(`${API_BASE_URL}/v1/users`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(user),
  });

  return handleApiResponse<UserResponse>(response);
}
