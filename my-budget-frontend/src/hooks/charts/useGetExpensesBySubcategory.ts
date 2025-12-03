import { useEffect, useState } from "react";
import { getExpensesBySubcategoryData } from "../../api";
import { DateFilterParams, ExpensesBySubcategoryResponse } from "../../types";

export function useGetExpensesBySubcategory({
  startDate,
  endDate,
}: Readonly<DateFilterParams>) {
  const [data, setData] = useState<ExpensesBySubcategoryResponse | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchData() {
      try {
        setLoading(true);
        const result = await getExpensesBySubcategoryData(startDate, endDate);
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
