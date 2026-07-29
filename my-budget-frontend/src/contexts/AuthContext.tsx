import { createContext, useContext, useState, ReactNode } from "react";
import { loginRequest } from "../api/auth";
import { LoginInput } from "../types";

// Interface representando o usuário
export interface User {
  id?: string;
  name: string;
  email: string;
  avatarUrl?: string;
}

interface AuthContextType {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  error: string | null;
  login: (credentials: LoginInput) => Promise<boolean>;
  logout: () => void;
  token: string | null;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(
    localStorage.getItem("@MyBudget:token")
  );

  // Inicializa o estado do usuário lendo do localStorage se existir
  const [user, setUser] = useState<User | null>(() => {
    const savedUser = localStorage.getItem("@MyBudget:user");
    return savedUser ? JSON.parse(savedUser) : null;
  });

  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const isAuthenticated = !!token;

  async function login(credentials: LoginInput) {
    setIsLoading(true);
    setError(null);
    try {
      const response = await loginRequest(credentials);

      // Salva token e usuário no localStorage
      localStorage.setItem("@MyBudget:token", response.accessToken);
      setToken(response.accessToken);

      // Caso a resposta da API traga os dados do usuário
      if (response.user) {
        localStorage.setItem("@MyBudget:user", JSON.stringify(response.user));
        setUser(response.user);
      }

      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error ? err.message : "E-mail ou senha inválidos."
      );
      return false;
    } finally {
      setIsLoading(false);
    }
  }

  function logout() {
    localStorage.removeItem("@MyBudget:token");
    localStorage.removeItem("@MyBudget:user");
    setToken(null);
    setUser(null);
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated,
        isLoading,
        error,
        login,
        logout,
        token,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth deve ser usado dentro de um AuthProvider");
  }
  return context;
}