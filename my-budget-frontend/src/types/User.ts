export interface CreateUserInput {
  name?: string;
  email?: string;
  password?: string;
  confirmPassword?: string;
}

export interface UserResponse {
  id: string;
  name: string;
  email: string;
  createdAt: string;
}