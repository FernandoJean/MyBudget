import { useState, useMemo, useCallback } from "react";
import dayjs from "dayjs";
import { useGetExpensesBySubcategory } from "./useGetExpensesBySubcategory";
import { generateColor, getChartColor } from "../../utils";
import { formatPieChartData } from "../../utils/charts";

export function useExpensePieChartBySubcategory() {
  const [startDate, setStartDate] = useState(() =>
    dayjs().startOf("month").format("YYYY-MM-DD"),
  );
  const [endDate, setEndDate] = useState(() =>
    dayjs().endOf("month").format("YYYY-MM-DD"),
  );

  const { data, isLoading, error, refetch } = useGetExpensesBySubcategory({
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
    const rawData = (data?.subcategories ?? []).map((c) => ({
      name: c.subcategoryName,
      total: Number(c.total ?? 0),
    }));

    return formatPieChartData(rawData);
  }, [data?.subcategories]);

  const getColor = useCallback((index: number) => {
    const themeColors = [
      getChartColor("today"),
      getChartColor("salary"),
      getChartColor("cost"),
      getChartColor("unpaid"),
    ];

    return themeColors[index] ?? generateColor(index);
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
