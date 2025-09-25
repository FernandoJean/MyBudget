import { useCallback, useState } from "react";
import { deleteExpense } from "../../api";

export function useDeleteExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleDeleteExpense = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);

    try {
      await deleteExpense(id);
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir despesa."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, []);

  return {
    handleDeleteExpense,
    loading,
    error,
  };
}
