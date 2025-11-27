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

  const hasNonZeroValue = burndownData.some((d) => {
    return (
      parseFloat(String(d.salary).replace(",", ".")) !== 0 ||
      parseFloat(String(d.cost).replace(",", ".")) !== 0 ||
      parseFloat(String(d.unpaidCost).replace(",", ".")) !== 0
    );
  });

  if (!burndownData.length || !hasNonZeroValue) {
    const defaultStart = dayjs().startOf("month").format("YYYY-MM-DD");
    const defaultEnd = dayjs().endOf("month").format("YYYY-MM-DD");

    function resetFilter() {
      setStartDate(defaultStart);
      setEndDate(defaultEnd);
      handleFilterChange(defaultStart, defaultEnd);
    }

    return (
      <div className="bg-white rounded-2xl shadow-md p-6">
        <div className="flex justify-between items-center mb-4">
          <h3 className="text-xl font-semibold">Burndown do mês</h3>
          <DateFilter onChange={handleFilterChange} />
        </div>

        <div className="text-center flex flex-col items-center gap-4">
          <p className="text-gray-500 italic">
            Nenhum dado encontrado para o período.
          </p>

          <button
            onClick={resetFilter}
            className="bg-blue-600 text-white px-4 py-2 rounded-lg text-sm hover:bg-blue-700"
          >
            Limpar filtro
          </button>
        </div>
      </div>
    );
  }

  const todayDatum = burndownData.find((d: any) => d.isToday);
  const todayX = todayDatum?.date;

  return (
    <div className="bg-white rounded-2xl shadow-md p-6">
      <div className="flex justify-between items-center mb-4">
        <h3 className="text-xl font-semibold">Burndown do mês</h3>
        <DateFilter onChange={handleFilterChange} />
      </div>

      <div style={{ width: "100%", height: 300 }}>
        <ResponsiveContainer>
          <LineChart margin={{ left: 10, top: 30 }} data={burndownData}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="date" scale="band" />
            <YAxis
              domain={[0, "auto"]}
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

            {todayX && (
              <ReferenceLine
                x={todayX}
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
