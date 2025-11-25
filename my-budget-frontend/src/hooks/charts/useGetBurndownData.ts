import dayjs from "dayjs";
import { useEffect, useState } from "react";
import { getBurndownData } from "../../api";
import { DailyData, DateFilterParams } from "../../types";

export function useGetBurndownData({
  startDate,
  endDate,
}: Readonly<DateFilterParams>) {
  const [data, setData] = useState<DailyData[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function fetchData() {
      try {
        setLoading(true);
        const result = await getBurndownData(startDate, endDate);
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
  }, [startDate, endDate]);

  return { data, loading, error };
}
