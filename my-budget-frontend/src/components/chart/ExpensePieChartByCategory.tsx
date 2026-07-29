import { BaseExpensePieChart } from "..";
import { useExpensePieChart } from "../../hooks";

export function ExpensePieChartByCategory() {
  const hookData = useExpensePieChart();

  return (
    <BaseExpensePieChart
      title="Gastos por categoria"
      subtitle="Distribuição percentual e maiores custos do período"
      {...hookData}
    />
  );
}
