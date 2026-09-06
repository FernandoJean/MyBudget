import { useCallback, useState } from "react";
import { createIncome as createIncomeApi } from "../../api";
import { IncomeInput } from "../../types";

export function useCreateIncome() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const createIncome = useCallback(async (income: IncomeInput) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await createIncomeApi(income);
      return result;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao criar receita.",
      );

      return null;
    } finally {
      setIsLoading(false);
    }
  }, []);

  const clearError = useCallback(() => setError(null), []);

  return {
    createIncome,
    isLoading,
    error,
    clearError,
  };
}
