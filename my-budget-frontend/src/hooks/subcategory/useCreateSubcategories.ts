import { useCallback, useState } from "react";
import { SubcategoryInput } from "../../types";
import { createSubcategory as createSubcategoryApi } from "../../api";

export function useCreateSubcategory() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createSubcategory = useCallback(async (data: SubcategoryInput) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await createSubcategoryApi(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar subcategoria.",
      );

      return null;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    createSubcategory,
    isLoading,
    error,
    clearError,
  };
}
