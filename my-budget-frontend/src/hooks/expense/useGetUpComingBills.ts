import { useCallback, useEffect, useState } from "react";
import { getUpComingBills } from "../../api";
import { UpComingBills } from "../../types";

export function useGetUpComingBills() {
  const [upComingBills, setUpComingBills] = useState<UpComingBills[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchUpComingBills = useCallback(async (): Promise<boolean> => {
    setLoading(true);
    setError(null);

    try {
      const data = await getUpComingBills();
      setUpComingBills(data);
      return true;
    } catch (err: unknown) {
      setError(
        err instanceof Error
          ? err.message
          : "Erro desconhecido ao buscar próximas contas."
      );

      return false;
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchUpComingBills();
  }, [fetchUpComingBills]);

  return { upComingBills, loading, error, fetchUpComingBills };
}
