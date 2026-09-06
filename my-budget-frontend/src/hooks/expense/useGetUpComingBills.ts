import { useCallback, useEffect, useState } from "react";
import { getUpComingBills } from "../../api";
import { UpComingBills } from "../../types";

export function useGetUpComingBills() {
  const [upComingBills, setUpComingBills] = useState<UpComingBills[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchUpComingBills = useCallback(
    async (signal?: AbortSignal): Promise<boolean> => {
      setIsLoading(true);
      setError(null);

      try {
        const data = await getUpComingBills(signal);
        setUpComingBills(data);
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
            : "Erro desconhecido ao buscar próximas contas.",
        );

        return false;
      } finally {
        setIsLoading(false);
      }
    },
    [],
  );

  useEffect(() => {
    const controller = new AbortController();

    fetchUpComingBills(controller.signal);

    return () => controller.abort();
  }, [fetchUpComingBills]);

  return {
    upComingBills,
    isLoading,
    error,
    fetchUpComingBills,
    refetch: fetchUpComingBills,
  };
}
