import { useState, useCallback } from "react";
import { createCategory } from "../../api";
import { CategoryInput } from "../../types";

export function useCreateCategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleCreateCategory = useCallback(async (data: CategoryInput) => {
    setLoading(true);
    setError(null);

    try {
      const result = await createCategory(data);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar categoria."
      );

      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  return { handleCreateCategory, loading, error };
}
