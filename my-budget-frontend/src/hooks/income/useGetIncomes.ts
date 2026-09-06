import { useCallback, useEffect, useState } from "react";
import { Income, UseIncomesParams } from "../../types";
import { getIncomes } from "../../api";

export function useIncomes({
  periodType,
  startDate,
  endDate,
  reloadTrigger,
}: UseIncomesParams) {
  const [incomes, setIncomes] = useState<Income[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchIncomes = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getIncomes(
          { periodType, startDate, endDate },
          signal,
        );
        setIncomes(data);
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
            : "Erro desconhecido ao buscar receita.",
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

    fetchIncomes(controller.signal);

    return () => controller.abort();
  }, [fetchIncomes, reloadTrigger]);

  return {
    incomes,
    isLoading,
    error,
    fetchIncomes,
    refetch: fetchIncomes,
  };
}
