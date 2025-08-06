import { useState } from "react";
import { createCategory } from "../../api";
import { CategoryInput } from "../../types";

export function useCreateCategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleCreateCategory(data: CategoryInput) {
    setLoading(true);
    setError(null);

    try {
      const result = await createCategory(data);
      return result;
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao criar categoria.");
      }
    } finally {
      setLoading(false);
    }
  }

  return { handleCreateCategory, loading, error };
}
