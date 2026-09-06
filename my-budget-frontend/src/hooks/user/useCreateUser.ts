import { useState, useCallback } from "react";
import { createUser as createUserApi } from "../../api/users";
import { CreateUserInput } from "../../types";

export function useCreateUser() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createUser = useCallback(async (data: CreateUserInput) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await createUserApi(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar usuário.",
      );
      return null;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    createUser,
    isLoading,
    error,
    clearError,
  };
}
