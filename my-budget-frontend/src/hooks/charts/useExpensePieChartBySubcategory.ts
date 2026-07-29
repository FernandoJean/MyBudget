import { useState, useMemo } from "react";
import dayjs from "dayjs";
import { useGetExpensesBySubcategory } from "./useGetExpensesBySubcategory";
import { generateColor, getChartColor } from "../../utils";
import { formatPieChartData } from "../../utils/charts";

export function useExpensePieChartBySubcategory() {
  const [startDate, setStartDate] = useState(dayjs().startOf("month").format("YYYY-MM-DD"));
  const [endDate, setEndDate] = useState(dayjs().endOf("month").format("YYYY-MM-DD"));

  const { data, loading, error } = useGetExpensesBySubcategory({ startDate, endDate });

  function handleFilterChange(start: string, end: string) {
    setStartDate(start);
    setEndDate(end);
  }

  const { totalGeneral, enriched } = useMemo(() => {
    // 1. Padronizamos as chaves da API para as chaves que a nossa função utilitária espera
    const rawData = (data?.subcategories ?? []).map(c => ({
      name: c.subcategoryName,
      total: Number(c.total ?? 0)
    }));
    // 2. Chamamos o utilitário
    return formatPieChartData(rawData);
  }, [data?.subcategories]);

const getColor = (index: number) => {
    const themeColors = [
      getChartColor("today"),   // Azul
      getChartColor("salary"),  // Esmeralda
      getChartColor("cost"),    // Vermelho
      getChartColor("unpaid"),  // Laranja
    ];

    return themeColors[index] ?? generateColor(index);
  };

  return { loading, error, totalGeneral, enriched, hasData: enriched.length > 0, handleFilterChange, getColor };
}