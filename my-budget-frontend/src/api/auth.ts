import { LoginInput, AuthResponse } from "../types";
import { API_BASE_URL, handleApiResponse } from "../utils";

export async function loginRequest(
  credentials: LoginInput,
): Promise<AuthResponse> {
  const response = await fetch(`${API_BASE_URL}/v1/auth/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(credentials),
  });

  return handleApiResponse<AuthResponse>(response);
}
