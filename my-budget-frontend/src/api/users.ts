import {
  ChangePasswordInput,
  CreateUserInput,
  UpdateUserProfileInput,
  UserProfileResponse,
  UserResponse,
} from "../types";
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

export async function getUserProfile(
  token: string,
): Promise<UserProfileResponse> {
  const response = await fetch(`${API_BASE_URL}/v1/users/me`, {
    method: "GET",
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  return handleApiResponse<UserProfileResponse>(response);
}

export async function updateUserProfile(
  data: UpdateUserProfileInput,
  token: string,
): Promise<UserProfileResponse> {
  const response = await fetch(`${API_BASE_URL}/v1/users/me`, {
    method: "PATCH",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify(data),
  });

  return handleApiResponse<UserProfileResponse>(response);
}

export async function changePassword(
  data: ChangePasswordInput,
  token: string,
): Promise<void> {
  const response = await fetch(`${API_BASE_URL}/v1/users/me/password`, {
    method: "PATCH",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify(data),
  });

  return handleApiResponse<void>(response);
}

export async function uploadAvatar(
  file: File,
  token: string,
): Promise<{ avatarUrl: string }> {
  const formData = new FormData();
  formData.append("file", file);

  const response = await fetch(`${API_BASE_URL}/v1/users/me/avatar`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${token}`,
    },
    body: formData,
  });

  return handleApiResponse<{ avatarUrl: string }>(response);
}
