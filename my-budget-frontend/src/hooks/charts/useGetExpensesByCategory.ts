import { useEffect, useState } from "react";
import { getExpensesByCategoryData } from "../../api";
import { DateFilterParams, ExpensesByCategoryResponse } from "../../types";

export function useGetExpensesByCategory({
  startDate,
  endDate,
}: Readonly<DateFilterParams>) {
  const [data, setData] = useState<ExpensesByCategoryResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchData() {
      try {
        setLoading(true);
        const result = await getExpensesByCategoryData(startDate, endDate);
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
  }, [startDate, endDate]);

  return { data, loading, error };
}
