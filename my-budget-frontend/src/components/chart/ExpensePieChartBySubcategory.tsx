import { BaseExpensePieChart } from "..";
import { useExpensePieChartBySubcategory } from "../../hooks";

export function ExpensePieChartBySubcategory() {
  const hookData = useExpensePieChartBySubcategory();

  return (
    <BaseExpensePieChart
      title="Gastos por subcategoria"
      subtitle="Distribuição percentual e maiores custos detalhados do período"
      {...hookData}
    />
  );
}
