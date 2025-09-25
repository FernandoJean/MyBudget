import { useState, useCallback } from "react";
import { updateIncome } from "../../api";
import { IncomeInput } from "../../types";

export function useUpdateIncome() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleUpdateIncome = useCallback(
    async (id: string, data: IncomeInput): Promise<boolean> => {
      setLoading(true);
      setError(null);

      try {
        await updateIncome(id, data);
        return true;
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao atualizar receita."
        );
        return false;
      } finally {
        setLoading(false);
      }
    },
    []
  );

  return {
    handleUpdateIncome,
    loading,
    error,
  };
}
