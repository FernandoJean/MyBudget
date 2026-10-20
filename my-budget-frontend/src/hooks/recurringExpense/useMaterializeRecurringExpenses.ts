import { useCallback, useState } from "react";
import { materializeRecurringExpensesApi } from "../../api";

export function useMaterializeRecurringExpenses() {
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const materializeForMonth = useCallback(
    async (year: number, month: number): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        await materializeRecurringExpensesApi(year, month);
        return true;
      } catch (err: unknown) {
        const message =
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao gerenciar despesas recorrentes do mês.";

        setError(message);
        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  return {
    materializeForMonth,
    isLoading,
    error,
  };
}
