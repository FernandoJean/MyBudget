// src/contexts/AuthProvider.tsx

import { useState, useMemo, useCallback, useEffect, ReactNode } from "react";
import { loginRequest } from "../api/auth";
import { getUserProfile } from "../api/users";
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

  const logout = useCallback(() => {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    setToken(null);
    setUser(null);
    setError(null);
  }, []);

  // 1. Atualiza/hidrata os dados do perfil atualizados do banco ao carregar a aplicação com um token válido
  useEffect(() => {
    if (!token) return;

    getUserProfile(token)
      .then((freshUser) => {
        setUser(freshUser);
        localStorage.setItem(USER_KEY, JSON.stringify(freshUser));
      })
      .catch(() => {
        // Se o token estiver expirado ou inválido, realiza o logout
        logout();
      });
  }, [token, logout]);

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

      // 2. Busca o perfil completo e atualizado no backend imediatamente após fazer o login
      try {
        const freshProfile = await getUserProfile(authToken);
        localStorage.setItem(USER_KEY, JSON.stringify(freshProfile));
        setUser(freshProfile);
      } catch {
        // Fallback simples caso ocorra algum problema pontual na busca do perfil pós-login
        const userEmail = credentials.email ?? "";
        const fallbackUserData: UserResponse = response.user || {
          id: "user-session",
          name: userEmail ? userEmail.split("@")[0] : "Usuário",
          email: userEmail,
          createdAt: new Date().toISOString(),
        };
        localStorage.setItem(USER_KEY, JSON.stringify(fallbackUserData));
        setUser(fallbackUserData);
      }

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

  const updateUser = useCallback((updatedData: Partial<UserResponse>) => {
    setUser((prevUser) => {
      if (!prevUser) return null;
      const newUser = { ...prevUser, ...updatedData };
      localStorage.setItem(USER_KEY, JSON.stringify(newUser));
      return newUser;
    });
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
      updateUser,
    }),
    [user, isAuthenticated, isLoading, error, login, logout, token, updateUser],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}