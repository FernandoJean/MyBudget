import {
  PieChart,
  Pie,
  Cell,
  ResponsiveContainer,
  Tooltip,
  Legend,
  LabelList,
} from "recharts";
import { generateColor } from "../../utils";
import { useGetExpensesByCategory } from "../../hooks";

export function ExpensePieChart() {
  const { data, loading, error } = useGetExpensesByCategory();

  if (loading) {
    return (
      <div className="bg-white rounded-2xl shadow-md p-6 text-center">
        <p className="text-gray-500 italic">Carregando gráfico...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-white rounded-2xl shadow-md p-6 text-center">
        <p className="text-red-600 font-semibold">{error}</p>
      </div>
    );
  }

  const categories = data?.categories ?? [];

  if (!categories.length) {
    return (
      <div className="bg-white rounded-2xl shadow-md p-6 text-center">
        <p className="text-gray-500 italic">
          Nenhuma despesa encontrada para o período.
        </p>
      </div>
    );
  }

  const total = categories.reduce((s, c) => s + Number(c.total ?? 0), 0);
  const enriched = categories.map((c) => ({
    ...c,
    total: Number(c.total ?? 0),
    percent: total > 0 ? Number(c.total ?? 0) / total : 0,
  }));

  return (
    <div className="bg-white rounded-2xl shadow-md p-6">
      <h3 className="text-xl font-semibold mb-4 text-center">
        Gastos por categoria
      </h3>

      <div style={{ width: "100%", height: 300 }}>
        <ResponsiveContainer>
          <PieChart>
            <Pie
              data={enriched}
              dataKey="total"
              nameKey="categoryName"
              cx="50%"
              cy="50%"
              outerRadius={100}
              label={(entry: any) =>
                entry.categoryName +
                " - " +
                ((entry.percent ?? 0) * 100).toFixed(0) +
                "%"
              }
              labelLine={true}
              isAnimationActive={true}
              animationBegin={200}
              animationDuration={900}
            >
              <LabelList
                dataKey="percent"
                position="inside"
                formatter={(val: any) => `${(Number(val) * 100).toFixed(0)}%`}
              />

              {enriched.map((_, index) => (
                <Cell key={index} fill={generateColor(index)} />
              ))}
            </Pie>

            <Tooltip
              formatter={(value: any, _name: any, props: any) => {
                const formattedValue = new Intl.NumberFormat("pt-BR", {
                  style: "currency",
                  currency: "BRL",
                }).format(Number(value));

                const categoryName = props?.payload?.categoryName ?? _name;

                return [`${formattedValue}`, categoryName];
              }}
            />
            <Legend
              layout="horizontal"
              verticalAlign="bottom"
              align="center"
              formatter={(value) => String(value)}
              wrapperStyle={{ fontSize: 13 }}
            />
          </PieChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
