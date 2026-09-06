import { memo } from "react";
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
import { DateFilter } from "..";
import { BurndownCustomTooltipProps } from "../../types";
import { useBurndownChart } from "../../hooks";
import { getChartColor, formatCurrency } from "../../utils";

const CustomTooltip = memo(
  ({ active, payload, label }: Readonly<BurndownCustomTooltipProps>) => {
    if (active && payload?.length) {
      return (
        <div className="bg-slate-900/95 text-white p-4 rounded-xl shadow-xl border border-slate-800 text-sm backdrop-blur-sm select-none pointer-events-none">
          <p className="font-semibold mb-2 text-slate-400 border-b border-slate-700/50 pb-1">
            Dia {label}
          </p>
          {payload.map((item) => (
            <div
              key={item.dataKey}
              className="flex justify-between gap-6 py-0.5"
            >
              <span className="flex items-center gap-2">
                <span
                  className="w-2 h-2 rounded-full"
                  style={{ backgroundColor: item.stroke }}
                />
                {item.name}:
              </span>
              <span className="font-mono font-semibold text-slate-200">
                {formatCurrency(item.value as number)}
              </span>
            </div>
          ))}
        </div>
      );
    }
    return null;
  },
);

CustomTooltip.displayName = "CustomTooltip";

export function BurndownChart() {
  const {
    isLoading,
    error,
    burndownData,
    todayX,
    hasData,
    handleFilterChange,
    resetFilter,
  } = useBurndownChart();

  if (isLoading) {
    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 flex flex-col justify-center items-center h-[396px]">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mb-2" />
        <p className="text-gray-400 text-sm font-medium">
          Carregando dados do gráfico...
        </p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 flex justify-center items-center h-[396px]">
        <p className="text-red-500 bg-red-50 px-4 py-2 rounded-lg text-sm font-medium">
          {error}
        </p>
      </div>
    );
  }

  if (!hasData) {
    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6">
        <div className="flex justify-between items-center mb-6">
          <h3 className="text-lg font-bold text-gray-800">Burndown do mês</h3>
          <DateFilter onChange={handleFilterChange} />
        </div>
        <div className="text-center flex flex-col items-center justify-center py-12 gap-4">
          <p className="text-gray-400 text-sm font-medium">
            Nenhum registro de entrada ou saída encontrado para o período.
          </p>
          <button
            type="button"
            onClick={resetFilter}
            className="bg-blue-600 hover:bg-blue-700 text-white font-medium px-4 py-2 rounded-xl text-sm transition-colors duration-200 shadow-sm shadow-blue-100"
          >
            Limpar filtro
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 transition-all duration-300 hover:shadow-md">
      <div className="flex flex-col sm:flex-row justify-between sm:items-center gap-4 mb-6">
        <div>
          <h3 className="text-lg font-bold text-gray-800">Burndown do mês</h3>
          <p className="text-xs text-gray-400 mt-0.5">
            Evolução diária de receitas e despesas acumuladas
          </p>
        </div>
        <DateFilter onChange={handleFilterChange} />
      </div>

      <div style={{ width: "100%", height: 320 }}>
        <ResponsiveContainer>
          <LineChart
            margin={{ left: -10, right: 10, top: 30, bottom: 0 }}
            data={burndownData}
          >
            <CartesianGrid
              strokeDasharray="4 4"
              stroke="#e2e8f0"
              vertical={false}
            />

            <XAxis
              dataKey="transactionDate"
              tickLine={false}
              axisLine={false}
              stroke="#94a3b8"
              style={{ fontSize: "12px", fontWeight: 500 }}
              dy={10}
              interval="preserveStartEnd"
            />

            <YAxis
              domain={[0, "auto"]}
              tickLine={false}
              axisLine={false}
              stroke="#94a3b8"
              style={{ fontSize: "12px", fontFamily: "monospace" }}
              dx={-5}
              tickFormatter={(value) => formatCurrency(value)}
            />

            <Tooltip
              content={<CustomTooltip />}
              cursor={{ stroke: "#e2e8f0", strokeWidth: 1 }}
            />

            <Legend
              verticalAlign="top"
              height={48}
              iconType="circle"
              iconSize={8}
              wrapperStyle={{
                fontSize: "13px",
                fontWeight: 500,
                color: "#475569",
              }}
            />

            <Line
              type="monotone"
              dataKey="salary"
              stroke={getChartColor("salary")}
              strokeWidth={2.5}
              dot={false}
              activeDot={{ r: 6, strokeWidth: 0 }}
              name="Saldo Salário"
            />
            <Line
              type="monotone"
              dataKey="cost"
              stroke={getChartColor("cost")}
              strokeWidth={2.5}
              dot={false}
              activeDot={{ r: 6, strokeWidth: 0 }}
              name="Despesas Pagas"
            />
            <Line
              type="monotone"
              dataKey="unpaidCost"
              stroke={getChartColor("unpaid")}
              strokeWidth={2.5}
              dot={false}
              activeDot={{ r: 6, strokeWidth: 0 }}
              name="Despesas Não Pagas"
            />

            {todayX && (
              <ReferenceLine
                x={todayX}
                stroke="#3b82f6"
                strokeDasharray="4 4"
                strokeWidth={1.5}
                label={{
                  value: "Hoje",
                  position: "top",
                  fill: "#3b82f6",
                  fontSize: 11,
                  fontWeight: 600,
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
