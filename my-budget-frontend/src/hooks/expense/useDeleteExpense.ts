import { useState } from "react";
import { deleteExpense } from "../../api";

export function useDeleteExpense() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleDeleteExpense(id: string) {
    setLoading(true);
    setError(null);

    try {
      await deleteExpense(id);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao excluir despesa.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleDeleteExpense,
    loading,
    error,
  };
}
