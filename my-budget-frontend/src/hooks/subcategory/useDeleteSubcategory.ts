import { useCallback, useState } from "react";
import { deleteSubcategory } from "../../api";

export function useDeleteSubcategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleDeleteSubcategory = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);

    try {
      await deleteSubcategory(id);
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir subcategoria."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, []);

  return {
    handleDeleteSubcategory,
    loading,
    error,
  };
}
