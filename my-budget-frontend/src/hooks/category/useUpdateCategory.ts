import { useState } from "react";
import { updateCategory } from "../../api";
import { CategoryInput } from "../../types";

export function useUpdateCategory() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleUpdateCategory(
    id: string,
    data: CategoryInput
  ): Promise<boolean> {
    setLoading(true);
    setError(null);

    try {
      await updateCategory(id, data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao atualizar categoria."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }

  return { handleUpdateCategory, loading, error };
}
