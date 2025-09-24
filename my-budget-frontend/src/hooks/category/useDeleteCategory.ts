import { useState, useCallback } from "react";
import { deleteCategory } from "../../api";

export function useDeleteCategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleDeleteCategory = useCallback(
    async (id: string): Promise<boolean> => {
      setLoading(true);
      setError(null);

      try {
        await deleteCategory(id);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao excluir categoria."
        );

        return false;
      } finally {
        setLoading(false);
      }
    },
    []
  );

  return { handleDeleteCategory, loading, error };
}
