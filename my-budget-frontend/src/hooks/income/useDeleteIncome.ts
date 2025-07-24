import { useState } from "react";
import { deleteIncome } from "../../api";

export function useDeleteIncome() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleDeleteIncome(id: string) {
    setLoading(true);
    setError(null);

    try {
      await deleteIncome(id);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao excluir receita.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleDeleteIncome,
    loading,
    error,
  };
}
