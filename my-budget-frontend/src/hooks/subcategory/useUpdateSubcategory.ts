import { useState, useCallback } from "react";
import { SubcategoryInput } from "../../types";
import { updateSubcategory } from "../../api";

export function useUpdateSubcategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleUpdateSubcategory = useCallback(
    async (id: string, data: SubcategoryInput): Promise<boolean> => {
      setLoading(true);
      setError(null);

      try {
        await updateSubcategory(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar subcategoria."
        );
        return false;
      } finally {
        setLoading(false);
      }
    },
    []
  );

  return {
    handleUpdateSubcategory,
    loading,
    error,
  };
}
