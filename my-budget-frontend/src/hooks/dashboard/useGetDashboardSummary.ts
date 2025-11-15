import { useEffect, useState } from "react";
import { DashboardSummary } from "../../types";
import { getDashboardSummary } from "../../api";

export function useGetDashboardSummary() {
  const [data, setData] = useState<DashboardSummary | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchSummary() {
      try {
        setLoading(true);
        const result = await getDashboardSummary();
        setData(result);
      } catch (err) {
        setError(
          err instanceof Error ? err.message : "Erro ao carregar dados."
        );
      } finally {
        setLoading(false);
      }
    }

    fetchSummary();
  }, []);

  return { data, loading, error };
}
