import { useState, useCallback } from "react";
import { changePassword as changePasswordApi } from "../../api/users";
import { useAuth } from "../../contexts/AuthContext";
import { ChangePasswordInput } from "../../types";

export function useChangePassword() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const { token } = useAuth();

  const changePassword = useCallback(
    async (data: ChangePasswordInput): Promise<boolean> => {
      if (!token) {
        setError("Sessão expirada. Faça login novamente.");
        return false;
      }

      setIsLoading(true);
      setError(null);

      try {
        await changePasswordApi(data, token);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao alterar a senha."
        );
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [token]
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    changePassword,
    isLoading,
    error,
    clearError,
  };
}