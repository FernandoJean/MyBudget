import { useCallback, useState } from "react";
import { deleteIncome } from "../../api";

export function useDeleteIncome() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleDeleteIncome = useCallback(async (id: string) => {
    setLoading(true);
    setError(null);

    try {
      await deleteIncome(id);
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao excluir receita."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, []);

  return {
    handleDeleteIncome,
    loading,
    error,
  };
}
