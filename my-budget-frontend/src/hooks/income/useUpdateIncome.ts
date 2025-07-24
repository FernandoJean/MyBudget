import { useState } from "react";
import { updateIncome } from "../../api";
import { IncomeInput } from "../../types";

export function useUpdateIncome() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleUpdateIncome(id: string, data: IncomeInput) {
    setLoading(true);
    setError(null);

    try {
      await updateIncome(id, data);
    } catch (err: unknown) {
      if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Erro desconhecido ao atualizar receita.");
      }
    } finally {
      setLoading(false);
    }
  }

  return {
    handleUpdateIncome,
    loading,
    error,
  };
}
