import { useState, useCallback } from "react";
import { updateCategory as updateCategoryApi } from "../../api";
import { CategoryInput } from "../../types";

export function useUpdateCategory() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updateCategory = useCallback(
    async (id: string, data: CategoryInput): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await updateCategoryApi(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar categoria.",
        );

        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  const clearError = useCallback(() => setError(null), []);

  return {
    updateCategory,
    isLoading,
    error,
    clearError,
  };
}
