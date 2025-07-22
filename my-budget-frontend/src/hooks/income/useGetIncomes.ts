import { useEffect, useState } from "react";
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

  useEffect(() => {
    async function fetchIncomes() {
      setLoading(true);
      setError(null);

      try {
        const data = await getIncomes({ periodType, startDate, endDate });
        setIncomes(data);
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

    fetchIncomes();
  }, [periodType, startDate, endDate, reloadTrigger]);

  return { incomes, loading, error };
}
