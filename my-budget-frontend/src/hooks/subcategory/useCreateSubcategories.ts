import { useCallback, useState } from "react";
import { SubcategoryInput } from "../../types";
import { createSubcategory } from "../../api";

export function useCreateSubcategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleCreateSubcategory = useCallback(
    async (data: SubcategoryInput) => {
      setLoading(true);
      setError(null);

      try {
        const result = await createSubcategory(data);
        return result;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao criar subcategoria."
        );

        return null;
      } finally {
        setLoading(false);
      }
    },
    []
  );

  return { handleCreateSubcategory, loading, error };
}
