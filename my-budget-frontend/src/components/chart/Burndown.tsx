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
import { useState } from "react";
import dayjs from "dayjs";
import { DateFilter } from "..";

export function BurndownChart() {
  const [startDate, setStartDate] = useState(
    dayjs().startOf("month").format("YYYY-MM-DD")
  );

  const [endDate, setEndDate] = useState(
    dayjs().endOf("month").format("YYYY-MM-DD")
  );

  const { data, loading, error } = useGetBurndownData({
    startDate,
    endDate,
  });

  function handleFilterChange(start: string, end: string) {
    setStartDate(start);
    setEndDate(end);
  }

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

  const burndownData = data ?? [];

  if (!burndownData.length) {
    const defaultStart = dayjs().startOf("month").format("YYYY-MM-DD");
    const defaultEnd = dayjs().endOf("month").format("YYYY-MM-DD");

    function resetFilter() {
      setStartDate(defaultStart);
      setEndDate(defaultEnd);
      handleFilterChange(defaultStart, defaultEnd);
    }

    return (
      <div className="bg-white rounded-2xl shadow-md p-6 text-center flex flex-col items-center gap-4">
        <p className="text-gray-500 italic">
          Nenhuma dado encontrado para o período.
        </p>

        <button
          onClick={resetFilter}
          className="bg-blue-600 text-white px-4 py-2 rounded-lg text-sm hover:bg-blue-700"
        >
          Limpar filtro
        </button>
      </div>
    );
  }

  return (
    <div className="bg-white rounded-2xl shadow-md p-6">
      <div className="flex justify-between items-center mb-4">
        <h3 className="text-xl font-semibold">Burndown do mês</h3>
        <DateFilter onChange={handleFilterChange} />
      </div>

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
