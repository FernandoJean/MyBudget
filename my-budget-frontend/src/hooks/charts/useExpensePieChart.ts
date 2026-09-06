import { useState, useMemo, useCallback } from "react";
import dayjs from "dayjs";
import { useGetExpensesByCategory } from "./useGetExpensesByCategory";
import { generateColor, getChartColor } from "../../utils";
import { formatPieChartData } from "../../utils/charts";

export function useExpensePieChart() {
  const [startDate, setStartDate] = useState(() =>
    dayjs().startOf("month").format("YYYY-MM-DD"),
  );
  const [endDate, setEndDate] = useState(() =>
    dayjs().endOf("month").format("YYYY-MM-DD"),
  );

  const { data, isLoading, error, refetch } = useGetExpensesByCategory({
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

  const { totalGeneral, enriched } = useMemo(() => {
    const rawData = (data?.categories ?? []).map((c) => ({
      name: c.categoryName,
      total: Number(c.total ?? 0),
    }));

    return formatPieChartData(rawData);
  }, [data?.categories]);

  const getColor = useCallback((index: number, name: string) => {
    const themeMap: Record<string, string> = {
      Salário: getChartColor("salary"),
      Despesas: getChartColor("cost"),
      Pendentes: getChartColor("unpaid"),
    };

    return themeMap[name] ?? generateColor(index);
  }, []);

  return {
    startDate,
    endDate,
    isLoading,
    error,
    totalGeneral,
    enriched,
    hasData: enriched.length > 0,
    handleFilterChange,
    resetFilter,
    getColor,
    refetch,
  };
}
