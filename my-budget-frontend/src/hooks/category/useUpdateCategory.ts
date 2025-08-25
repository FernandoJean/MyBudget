import { useState } from "react";
import { updateCategory } from "../../api";
import { CategoryInput } from "../../types";

export function useUpdateCategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleUpdateCategory(id: string, data: CategoryInput) {
    setLoading(true);
    setError(null);

    try {
      await updateCategory(id, data);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao atualizar categoria.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleUpdateCategory,
    loading,
    error,
  };
}
