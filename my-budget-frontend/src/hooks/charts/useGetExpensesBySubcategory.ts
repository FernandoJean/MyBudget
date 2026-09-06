import { useEffect, useState, useCallback } from "react";
import { getExpensesBySubcategoryData } from "../../api";
import { DateFilterParams, ExpensesBySubcategoryResponse } from "../../types";

export function useGetExpensesBySubcategory({
  startDate,
  endDate,
}: Readonly<DateFilterParams>) {
  const [data, setData] = useState<ExpensesBySubcategoryResponse | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchData = useCallback(
    async (signal?: AbortSignal) => {
      setIsLoading(true);
      setError(null);

      try {
        const result = await getExpensesBySubcategoryData(
          startDate,
          endDate,
          signal,
        );
        setData(result);
      } catch (err: unknown) {
        if (
          err instanceof Error &&
          (err.name === "AbortError" || err.name === "CanceledError")
        ) {
          return;
        }

        setError(
          err instanceof Error
            ? err.message
            : "Erro ao carregar gráfico de despesas por subcategoria.",
        );
      } finally {
        setIsLoading(false);
      }
    },
    [startDate, endDate],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchData(controller.signal);

    return () => controller.abort();
  }, [fetchData]);

  return {
    data,
    isLoading,
    error,
    refetch: fetchData,
  };
}
