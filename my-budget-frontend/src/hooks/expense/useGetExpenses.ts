import { useCallback, useEffect, useState } from "react";
import { Expense, UseExpensesParams } from "../../types";
import { getExpenses } from "../../api";

export function useExpenses({
  periodType,
  startDate,
  endDate,
  reloadTrigger,
}: UseExpensesParams) {
  const [expenses, setExpenses] = useState<Expense[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchExpenses = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getExpenses(
          { periodType, startDate, endDate },
          signal,
        );
        setExpenses(data);
        return true;
      } catch (err: unknown) {
        if (
          err instanceof Error &&
          (err.name === "AbortError" || err.name === "CanceledError")
        ) {
          return false;
        }

        setError(
          err instanceof Error
            ? err.message
            : "Erro desconhecido ao buscar despesas.",
        );

        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [periodType, startDate, endDate],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchExpenses(controller.signal);

    return () => controller.abort();
  }, [fetchExpenses, reloadTrigger]);

  return {
    expenses,
    isLoading,
    error,
    fetchExpenses,
    refetch: fetchExpenses,
  };
}
