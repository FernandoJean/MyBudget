import { useCallback, useEffect, useState } from "react";
import { RecurringExpense, UseRecurringExpensesParams } from "../../types";
import { getAllRecurringExpenses } from "../../api";

export function useGetRecurringExpenses({
  reloadTrigger,
}: UseRecurringExpensesParams = {}) {
  const [recurringExpenses, setRecurringExpenses] = useState<
    RecurringExpense[]
  >([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchRecurringExpenses = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getAllRecurringExpenses(signal);
        setRecurringExpenses(data);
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
            : "Erro desconhecido ao buscar contas fixas.",
        );

        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchRecurringExpenses(controller.signal);

    return () => controller.abort();
  }, [fetchRecurringExpenses, reloadTrigger]);

  return {
    recurringExpenses,
    isLoading,
    error,
    fetchRecurringExpenses,
    refetch: fetchRecurringExpenses,
  };
}
