// src/contexts/AuthProvider.tsx

import { useState, useMemo, useCallback, ReactNode } from "react";
import { loginRequest } from "../api/auth";
import { LoginInput, UserResponse } from "../types";
import { AuthContext } from "./AuthContext";

const TOKEN_KEY = "@MyBudget:token";
const USER_KEY = "@MyBudget:user";

export function AuthProvider({ children }: Readonly<{ children: ReactNode }>) {
  const [token, setToken] = useState<string | null>(() => {
    return localStorage.getItem(TOKEN_KEY);
  });

  const [user, setUser] = useState<UserResponse | null>(() => {
    try {
      const savedUser = localStorage.getItem(USER_KEY);
      return savedUser ? (JSON.parse(savedUser) as UserResponse) : null;
    } catch {
      localStorage.removeItem(USER_KEY);
      return null;
    }
  });

  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const isAuthenticated = Boolean(token);

  const login = useCallback(async (credentials: LoginInput) => {
    setIsLoading(true);
    setError(null);
    try {
      const response = await loginRequest(credentials);

      const authToken = response.accessToken;

      if (!authToken) {
        throw new Error("Token não recebido da API.");
      }

      localStorage.setItem(TOKEN_KEY, authToken);
      setToken(authToken);

      const userEmail = credentials.email ?? "";
      const userData: UserResponse = response.user || {
        id: "user-session",
        name: userEmail ? userEmail.split("@")[0] : "Usuário",
        email: userEmail,
        createdAt: new Date().toISOString(),
      };

      localStorage.setItem(USER_KEY, JSON.stringify(userData));
      setUser(userData);

      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error ? err.message : "E-mail ou senha inválidos.",
      );
      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    setToken(null);
    setUser(null);
    setError(null);
  }, []);

  const value = useMemo(
    () => ({
      user,
      isAuthenticated,
      isLoading,
      error,
      login,
      logout,
      token,
    }),
    [user, isAuthenticated, isLoading, error, login, logout, token],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
