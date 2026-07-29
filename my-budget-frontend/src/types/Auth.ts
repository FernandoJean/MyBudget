import { User } from "../contexts/AuthContext";
export interface LoginInput {
  email?: string;
  password?: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user?: User;
}
