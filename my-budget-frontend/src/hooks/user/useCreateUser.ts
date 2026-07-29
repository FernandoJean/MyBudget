import { useState, useCallback } from "react";
import { createUser } from "../../api/users";
import { CreateUserInput } from "../../types";

export function useCreateUser() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleCreateUser = useCallback(async (data: CreateUserInput) => {
    setLoading(true);
    setError(null);

    try {
      const result = await createUser(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar usuário."
      );
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  return { handleCreateUser, loading, error };
}