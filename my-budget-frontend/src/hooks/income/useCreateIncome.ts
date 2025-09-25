import { useCallback, useState } from "react";
import { createIncome } from "../../api";
import { IncomeInput } from "../../types";

export function useCreateIncome() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleCreateIncome = useCallback(async (income: IncomeInput) => {
    setLoading(true);
    setError(null);

    try {
      const result = await createIncome(income);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar receita."
      );

      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  return { handleCreateIncome, loading, error };
}
