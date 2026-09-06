import { useState, useMemo, useCallback } from "react";
import dayjs from "dayjs";
import { useGetBurndownData } from "./useGetBurndownData";
import { DailyData } from "../../types";

export function useBurndownChart() {
  const [startDate, setStartDate] = useState(() =>
    dayjs().startOf("month").format("YYYY-MM-DD"),
  );
  const [endDate, setEndDate] = useState(() =>
    dayjs().endOf("month").format("YYYY-MM-DD"),
  );

  const { data, isLoading, error, refetch } = useGetBurndownData({
    startDate,
    endDate,
  });

  const handleFilterChange = useCallback((start: string, end: string) => {
    setStartDate(start);
    setEndDate(end);
  }, []);

  const resetFilter = useCallback(() => {
    const defaultStart = dayjs().startOf("month").format("YYYY-MM-DD");
    const defaultEnd = dayjs().endOf("month").format("YYYY-MM-DD");
    handleFilterChange(defaultStart, defaultEnd);
  }, [handleFilterChange]);

  const burndownData = useMemo(() => data ?? [], [data]);

  const hasData = useMemo(() => {
    if (!burndownData.length) return false;

    return burndownData.some(
      (d) =>
        Number(d.salary) !== 0 ||
        Number(d.cost) !== 0 ||
        Number(d.unpaidCost) !== 0,
    );
  }, [burndownData]);

  const todayX = useMemo(() => {
    const todayDatum = burndownData.find((d: DailyData) => d.isToday);
    return todayDatum?.transactionDate;
  }, [burndownData]);

  return {
    startDate,
    endDate,
    isLoading,
    error,
    burndownData,
    todayX,
    hasData,
    handleFilterChange,
    resetFilter,
    refetch,
  };
}
