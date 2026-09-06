import { useState, useCallback } from "react";
import { deleteCategory as deleteCategoryApi } from "../../api";

export function useDeleteCategory() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deleteCategory = useCallback(async (id: string): Promise<boolean> => {
    setIsLoading(true);
    setError(null);

    try {
      await deleteCategoryApi(id);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir categoria.",
      );
      return false;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    deleteCategory,
    isLoading,
    error,
    clearError,
  };
}
