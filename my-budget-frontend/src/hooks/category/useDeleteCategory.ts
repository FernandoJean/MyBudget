import { useState } from "react";
import { deleteCategory } from "../../api";

export function useDeleteCategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleDeleteCategory(id: string) {
    setLoading(true);
    setError(null);

    try {
      await deleteCategory(id);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao excluir categoria.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleDeleteCategory,
    loading,
    error,
  };
}
