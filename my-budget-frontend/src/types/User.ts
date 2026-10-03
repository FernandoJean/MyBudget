export interface CreateUserInput {
  name?: string;
  email?: string;
  password?: string;
  confirmPassword?: string;
}

export interface UpdateUserProfileInput {
  name: string;
  phone?: string | null;
  birthDate?: string | null;
  gender?: string | null;
}

export interface UserResponse {
  id: string;
  name: string;
  email: string;
  phone?: string | null;
  birthDate?: string | null;
  gender?: string | null;
  avatarUrl?: string | null;
  createdAt: string;
}

export interface ChangePasswordInput {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}

export type UserProfileResponse = UserResponse;