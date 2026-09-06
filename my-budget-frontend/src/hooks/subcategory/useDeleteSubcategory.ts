import { useCallback, useState } from "react";
import { deleteSubcategory as deleteSubcategoryApi } from "../../api";

export function useDeleteSubcategory() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const deleteSubcategory = useCallback(
    async (id: string): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await deleteSubcategoryApi(id);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao excluir subcategoria.",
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
    deleteSubcategory,
    isLoading,
    error,
    clearError,
  };
}
