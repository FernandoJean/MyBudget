import { useState } from "react";
import { deleteSubcategory } from "../../api";

export function useDeleteSubcategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleDeleteSubcategory(id: string) {
    setLoading(true);
    setError(null);

    try {
      await deleteSubcategory(id);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao excluir subcategoria.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleDeleteSubcategory,
    loading,
    error,
  };
}
