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
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchExpenses = useCallback(async (): Promise<boolean> => {
    setLoading(true);
    setError(null);

    try {
      const data = await getExpenses({ periodType, startDate, endDate });
      setExpenses(data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao buscar despesas."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, [periodType, startDate, endDate]);

  useEffect(() => {
    const controller = new AbortController();

    fetchExpenses();

    return () => controller.abort();
  }, [periodType, startDate, endDate, reloadTrigger]);

  return { expenses, loading, error, fetchExpenses };
}
