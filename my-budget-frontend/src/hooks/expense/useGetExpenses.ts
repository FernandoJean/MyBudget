import { useEffect, useState } from "react";
import { FilterPeriodType } from "../../enums";
import { Expense } from "../../types";
import { getExpenses } from "../../api";

interface UseExpensesParams {
  periodType: FilterPeriodType;
  startDate?: string;
  endDate?: string;
  reloadTrigger?: number;
}

export function useExpenses({
  periodType,
  startDate,
  endDate,
  reloadTrigger,
}: UseExpensesParams) {
  const [expenses, setExpenses] = useState<Expense[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchExpenses() {
      setLoading(true);
      setError(null);

      try {
        const data = await getExpenses({ periodType, startDate, endDate });
        setExpenses(data);
      } catch (err: unknown) {
        if (err instanceof Error) {
          setError(err.message);
        } else {
          setError("Erro desconhecido ao buscar despesas.");
        }
      } finally {
        setLoading(false);
      }
    }

    fetchExpenses();
  }, [periodType, startDate, endDate, reloadTrigger]);

  return { expenses, loading, error };
}
