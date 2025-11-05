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
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchIncomes = useCallback(async (): Promise<boolean> => {
    setLoading(true);
    setError(null);

    try {
      const data = await getIncomes({ periodType, startDate, endDate });
      setIncomes(data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao buscar receita."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, [periodType, startDate, endDate]);

  useEffect(() => {
    const controller = new AbortController();

    fetchIncomes();

    return () => controller.abort();
  }, [periodType, startDate, endDate, reloadTrigger]);

  return { incomes, loading, error, fetchIncomes };
}
