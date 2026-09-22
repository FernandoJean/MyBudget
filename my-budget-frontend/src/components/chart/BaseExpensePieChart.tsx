import { memo } from "react";
import {
  PieChart,
  Pie,
  Cell,
  ResponsiveContainer,
  Tooltip,
  TooltipContentProps,
} from "recharts";
import {
  NameType,
  ValueType,
} from "recharts/types/component/DefaultTooltipContent";
import { DateFilter, Badge } from "..";
import { formatCurrency } from "../../utils";
import { BaseExpensePieChartProps, PieChartItem } from "../../types";

type CustomTooltipProps = Partial<TooltipContentProps<ValueType, NameType>>;

const CustomTooltip = memo(({ active, payload }: CustomTooltipProps) => {
  if (!active || !payload?.length) {
    return null;
  }

  const dataItem = payload[0].payload as PieChartItem;
  if (!dataItem) return null;

  const name = dataItem.name ?? payload[0].name;
  const total = dataItem.total ?? (payload[0].value as number) ?? 0;
  const percent = dataItem.percent ?? 0;
  const color = payload[0].color ?? payload[0].fill;

  return (
    <div className="bg-slate-900/95 text-white p-4 rounded-xl shadow-xl border border-slate-800 text-sm backdrop-blur-sm select-none pointer-events-none min-w-[180px]">
      <p className="font-semibold mb-2 text-slate-400 border-b border-slate-700/50 pb-1">
        {name}
      </p>

      <div className="flex items-center justify-between gap-4 py-0.5">
        <span className="flex items-center gap-2 text-slate-300">
          {color && (
            <span
              className="w-2.5 h-2.5 rounded-full shrink-0"
              style={{ backgroundColor: color }}
            />
          )}
          Valor:
        </span>
        <span className="font-mono font-semibold text-emerald-400">
          {formatCurrency(total)}
        </span>
      </div>

      <div className="flex items-center justify-between gap-4 py-0.5 text-xs text-slate-400">
        <span>Proporção:</span>
        <span className="font-mono font-medium text-slate-200">
          {(percent * 100).toFixed(1)}%
        </span>
      </div>
    </div>
  );
});

CustomTooltip.displayName = "CustomTooltip";

export function BaseExpensePieChart({
  title,
  subtitle,
  isLoading,
  error,
  hasData,
  totalGeneral,
  enriched,
  handleFilterChange,
  getColor,
}: Readonly<BaseExpensePieChartProps>) {
  if (isLoading) {
    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 flex flex-col justify-center items-center h-[420px]">
        <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mb-2" />
        <p className="text-gray-400 text-sm font-medium">
          Carregando gráfico...
        </p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 flex justify-center items-center h-[420px]">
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
          <h3 className="text-lg font-bold text-gray-800">{title}</h3>
          <DateFilter onChange={handleFilterChange} />
        </div>
        <div className="text-center flex flex-col items-center justify-center py-12 gap-4">
          <p className="text-gray-400 text-sm font-medium">
            Nenhuma despesa encontrada para o período.
          </p>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 transition-all duration-300 hover:shadow-md">
      <div className="flex flex-col sm:flex-row justify-between sm:items-center gap-4 mb-4">
        <div>
          <h3 className="text-lg font-bold text-gray-800">{title}</h3>
          <p className="text-xs text-gray-400 mt-0.5">{subtitle}</p>
        </div>
        <DateFilter onChange={handleFilterChange} />
      </div>

      <div className="grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
        <div
          className="relative md:col-span-6"
          style={{ width: "100%", height: 280 }}
        >
          <div className="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 text-center pointer-events-none z-10">
            <span className="text-[10px] font-bold tracking-wider text-gray-400 uppercase">
              Total do Mês
            </span>
            <p className="text-lg font-black text-gray-900 font-mono tracking-tight mt-0.5">
              {formatCurrency(totalGeneral)}
            </p>
          </div>

          <ResponsiveContainer>
            <PieChart>
              <Pie
                data={enriched}
                dataKey="total"
                nameKey="name"
                cx="50%"
                cy="50%"
                innerRadius={68}
                outerRadius={90}
                paddingAngle={2.5}
                isAnimationActive={true}
                animationDuration={600}
              >
                {enriched.map((item, index) => (
                  <Cell
                    key={`cell-${item.name}`}
                    fill={getColor(index, item.name)}
                  />
                ))}
              </Pie>
              <Tooltip
                content={<CustomTooltip />}
                wrapperStyle={{ zIndex: 50 }}
                offset={15}
              />
            </PieChart>
          </ResponsiveContainer>
        </div>

        <div className="md:col-span-6 flex justify-start border-t md:border-t-0 md:border-l border-gray-100 pt-4 md:pt-0 md:pl-12">
          <div className="flex flex-col gap-1 w-full max-w-[260px]">
            {enriched.map((item, index) => (
              <div
                key={`legend-${item.name}`}
                className="flex items-center justify-between w-full py-1.5 px-2 hover:bg-slate-50 rounded-xl transition-colors duration-150"
              >
                <div className="flex items-center gap-2 min-w-0 pr-4">
                  <span
                    className="w-2.5 h-2.5 rounded-full shrink-0"
                    style={{ backgroundColor: getColor(index, item.name) }}
                  />
                  <span className="text-gray-700 font-semibold text-xs truncate">
                    {item.name}
                  </span>
                </div>
                <div className="flex items-center gap-2 font-mono text-xs shrink-0">
                  <span className="text-gray-500 font-medium">
                    {formatCurrency(item.total)}
                  </span>

                  <Badge
                    variant="default"
                    className="text-[10px] min-w-[34px] justify-center"
                  >
                    {(item.percent * 100).toFixed(0)}%
                  </Badge>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
