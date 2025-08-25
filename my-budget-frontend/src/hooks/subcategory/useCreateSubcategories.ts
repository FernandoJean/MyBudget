import { useState } from "react";
import { SubcategoryInput } from "../../types";
import { createSubcategory } from "../../api";

export function useCreateSubcategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleCreateSubcategory(data: SubcategoryInput) {
    setLoading(true);
    setError(null);

    try {
      const result = await createSubcategory(data);
      return result;
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao criar subcategoria.");
      }
    } finally {
      setLoading(false);
    }
  }

  return { handleCreateSubcategory, loading, error };
}
