import { useState } from "react";
import dayjs from "dayjs";
import { useGetBurndownData } from "./useGetBurndownData";
import { DailyData } from "../../types";

export function useBurndownChart() {
  const [startDate, setStartDate] = useState(
    dayjs().startOf("month").format("YYYY-MM-DD"),
  );
  const [endDate, setEndDate] = useState(
    dayjs().endOf("month").format("YYYY-MM-DD"),
  );

  const { data, loading, error } = useGetBurndownData({ startDate, endDate });

  function handleFilterChange(start: string, end: string) {
    setStartDate(start);
    setEndDate(end);
  }

  const burndownData = data ?? [];

  const hasNonZeroValue = burndownData.some(
    (d) =>
      Number(d.salary) !== 0 ||
      Number(d.cost) !== 0 ||
      Number(d.unpaidCost) !== 0,
  );

  const todayDatum = burndownData.find((d: DailyData) => d.isToday);
  const todayX = todayDatum?.transactionDate;

  function resetFilter() {
    const defaultStart = dayjs().startOf("month").format("YYYY-MM-DD");
    const defaultEnd = dayjs().endOf("month").format("YYYY-MM-DD");
    setStartDate(defaultStart);
    setEndDate(defaultEnd);
    handleFilterChange(defaultStart, defaultEnd);
  }

  return {
    loading,
    error,
    burndownData,
    todayX,
    hasData: burndownData.length > 0 && hasNonZeroValue,
    handleFilterChange,
    resetFilter,
  };
}
