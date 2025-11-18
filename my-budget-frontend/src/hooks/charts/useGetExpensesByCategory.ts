import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { getExpensesByCategoryData } from "../../api";
import { ExpensesByCategoryResponse } from "../../types";

export function useGetExpensesByCategory() {
  const [data, setData] = useState<ExpensesByCategoryResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const startOfMonth = dayjs().startOf("month").format("YYYY-MM-DD");
  const endOfMonth = dayjs().endOf("month").format("YYYY-MM-DD");

  useEffect(() => {
    async function fetchData() {
      try {
        setLoading(true);
        const result = await getExpensesByCategoryData(
          startOfMonth,
          endOfMonth
        );
        setData(result);
      } catch (err: unknown) {
        setError(
          err instanceof Error
            ? err.message
            : "Erro ao carregar gráfico de despesas por categoria."
        );
      } finally {
        setLoading(false);
      }
    }
    fetchData();
  }, [startOfMonth, endOfMonth]);

  return { data, loading, error };
}
