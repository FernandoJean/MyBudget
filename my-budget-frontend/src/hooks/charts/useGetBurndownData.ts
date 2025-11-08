import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { getBurndownData } from "../../api";
import { DailyData } from "../../types";

export function useGetBurndownData() {
  const [data, setData] = useState<DailyData[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const startOfMonth = dayjs().startOf("month").format("YYYY-MM-DD");
  const endOfMonth = dayjs().endOf("month").format("YYYY-MM-DD");

  useEffect(() => {
    async function fetchData() {
      try {
        setLoading(true);
        const result = await getBurndownData(startOfMonth, endOfMonth);
        setData(result);
      } catch (err: unknown) {
        setError(
          err instanceof Error ? err.message : "Erro ao carregar burndown."
        );
      } finally {
        setLoading(false);
      }
    }

    fetchData();
  }, [startOfMonth, endOfMonth]);

  return { data, loading, error };
}
