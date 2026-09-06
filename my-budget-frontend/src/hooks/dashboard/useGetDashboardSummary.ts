import { useEffect, useState, useCallback } from "react";
import { DashboardSummary } from "../../types";
import { getDashboardSummary } from "../../api";

export function useGetDashboardSummary() {
  const [data, setData] = useState<DashboardSummary | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const fetchSummary = useCallback(async (signal?: AbortSignal) => {
    setIsLoading(true);
    setError(null);

    try {
      const result = await getDashboardSummary(signal);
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
          : "Erro ao carregar dados do dashboard.",
      );
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();

    fetchSummary(controller.signal);

    return () => controller.abort();
  }, [fetchSummary]);

  return {
    data,
    isLoading,
    error,
    refetch: fetchSummary,
  };
}
