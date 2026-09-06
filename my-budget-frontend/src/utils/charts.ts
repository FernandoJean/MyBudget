import { PieChartItem } from "../types";

export type ChartInputItem = {
  name: string;
  total: number;
};

export type FormattedPieChartData = {
  totalGeneral: number;
  enriched: PieChartItem[];
};


const currencyFormatter = new Intl.NumberFormat("pt-BR", {
  style: "currency",
  currency: "BRL",
  minimumFractionDigits: 0,
  maximumFractionDigits: 0,
});

export const formatCurrency = (value: number): string => {
  if (typeof value !== "number" || Number.isNaN(value)) {
    return "R$ 0";
  }
  return currencyFormatter.format(value);
};

export function formatPieChartData(
  items?: ChartInputItem[],
): FormattedPieChartData {
  if (!items || items.length === 0) {
    return { totalGeneral: 0, enriched: [] };
  }

  const totalGeneral = items.reduce(
    (acc, item) => acc + (Number(item.total) || 0),
    0,
  );

  const enriched: PieChartItem[] = [...items]
    .sort((a, b) => (Number(b.total) || 0) - (Number(a.total) || 0))
    .map((item) => {
      const total = Number(item.total) || 0;
      return {
        name: item.name,
        total,
        percent: totalGeneral > 0 ? total / totalGeneral : 0,
      };
    });

  return { totalGeneral, enriched };
}
