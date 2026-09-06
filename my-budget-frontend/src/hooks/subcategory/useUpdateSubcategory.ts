import { useState, useCallback } from "react";
import { SubcategoryInput } from "../../types";
import { updateSubcategory as updateSubcategoryApi } from "../../api";

export function useUpdateSubcategory() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const updateSubcategory = useCallback(
    async (id: string, data: SubcategoryInput): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await updateSubcategoryApi(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar subcategoria.",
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
    updateSubcategory,
    isLoading,
    error,
    clearError,
  };
}
