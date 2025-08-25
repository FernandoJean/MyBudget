import { useState } from "react";
import { SubcategoryInput } from "../../types";
import { updateSubcategory } from "../../api";

export function useUpdateSubcategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleUpdateSubcategory(id: string, data: SubcategoryInput) {
    setLoading(true);
    setError(null);

    try {
      await updateSubcategory(id, data);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao atualizar subcategoria.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleUpdateSubcategory,
    loading,
    error,
  };
}
