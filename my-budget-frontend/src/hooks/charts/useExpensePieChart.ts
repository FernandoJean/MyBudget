import { useState, useMemo } from "react";
import dayjs from "dayjs";
import { useGetExpensesByCategory } from "./useGetExpensesByCategory";
import { generateColor, getChartColor } from "../../utils";
import { formatPieChartData } from "../../utils/charts";

export function useExpensePieChart() {
  const [startDate, setStartDate] = useState(dayjs().startOf("month").format("YYYY-MM-DD"));
  const [endDate, setEndDate] = useState(dayjs().endOf("month").format("YYYY-MM-DD"));

  const { data, loading, error } = useGetExpensesByCategory({ startDate, endDate });

  function handleFilterChange(start: string, end: string) {
    setStartDate(start);
    setEndDate(end);
  }

  const { totalGeneral, enriched } = useMemo(() => {
    // 1. Padronizamos as chaves da API para as chaves que a nossa função utilitária espera
    const rawData = (data?.categories ?? []).map(c => ({
      name: c.categoryName,
      total: Number(c.total ?? 0)
    }));
    // 2. Chamamos o utilitário
    return formatPieChartData(rawData);
  }, [data?.categories]);

const getColor = (index: number, name: string) => {
    const themeMap: Record<string, string> = {
      Salário: getChartColor("salary"),
      Despesas: getChartColor("cost"),
      Pendentes: getChartColor("unpaid"),
    };

    return themeMap[name] ?? generateColor(index);
  };

  return { loading, error, totalGeneral, enriched, hasData: enriched.length > 0, handleFilterChange, getColor };
}