import { useState, useCallback } from "react";
import { createCategory as createCategoryApi } from "../../api";
import { CategoryInput } from "../../types";

export function useCreateCategory() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createCategory = useCallback(async (data: CategoryInput) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await createCategoryApi(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar categoria.",
      );
      return null;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    createCategory,
    isLoading,
    error,
    clearError,
  };
}
