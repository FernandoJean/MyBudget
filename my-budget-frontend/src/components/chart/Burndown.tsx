import {
  CartesianGrid,
  Legend,
  Line,
  LineChart,
  ReferenceLine,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from "recharts";
import { useGetBurndownData } from "../../hooks";

export function BurndownChart() {
  const { data, loading, error } = useGetBurndownData();

  if (loading) {
    return (
      <div className="bg-white rounded-2xl shadow-md p-6 text-center">
        <p className="text-gray-500 italic">Carregando burndown...</p>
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

  return (
    <div className="bg-white rounded-2xl shadow-md p-6">
      <h3 className="text-xl font-semibold mb-4 text-center">
        Burndown do mês
      </h3>

      <div style={{ width: "100%", height: 300 }}>
        <ResponsiveContainer>
          <LineChart margin={{ left: 10, top: 30 }} data={data}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="date" scale="band" />
            <YAxis
              tickFormatter={(value) =>
                new Intl.NumberFormat("pt-BR", {
                  style: "currency",
                  currency: "BRL",
                  minimumFractionDigits: 0,
                }).format(value)
              }
            />
            <Tooltip />
            <Legend />

            <Line
              type="monotone"
              dataKey="salary"
              stroke="#16a34a"
              name="Saldo Salário"
            />
            <Line
              type="monotone"
              dataKey="cost"
              stroke="#dc2626"
              name="Despesas Pagas"
            />
            <Line
              type="monotone"
              dataKey="unpaidCost"
              stroke="#fbbf24"
              name="Despesas Não Pagas"
            />

            {data.find((d) => d.isToday) && (
              <ReferenceLine
                x={data.find((d) => d.isToday)?.date}
                stroke="#60a5fa"
                strokeDasharray="3 3"
                label={{
                  value: "Hoje",
                  position: "top",
                  fill: "#60a5fa",
                  offset: 10,
                }}
              />
            )}
          </LineChart>
        </ResponsiveContainer>
      </div>
    </div>
  );
}
