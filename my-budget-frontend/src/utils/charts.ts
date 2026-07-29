// utils/chartUtils.ts

export const formatCurrency = (value: number) =>
  new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL",
    minimumFractionDigits: 0,
    maximumFractionDigits: 0,
  }).format(value);

// Lógica atualizada: exibe absolutamente tudo o que é passado, sem limite de itens
export function formatPieChartData(items: { name: string; total: number }[]) {
  if (!items || !items.length) {
    return { totalGeneral: 0, enriched: [] };
  }

  const generalSum = items.reduce((acc, c) => acc + Number(c.total ?? 0), 0);
  
  // Apenas ordena os itens do maior para o menor (mantendo a lista completa)
  const sorted = [...items].sort((a, b) => Number(b.total ?? 0) - Number(a.total ?? 0));

  const enriched = sorted.map((c) => ({
    name: c.name,
    total: Number(c.total ?? 0),
    percent: generalSum > 0 ? Number(c.total ?? 0) / generalSum : 0,
  }));

  return { totalGeneral: generalSum, enriched };
}