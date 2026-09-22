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
    <div className="bg-slate-900/95 text-white p-3 rounded-xl shadow-xl border border-slate-800 text-xs backdrop-blur-sm select-none pointer-events-none min-w-[160px]">
      <p className="font-semibold mb-1.5 text-slate-400 border-b border-slate-700/50 pb-1">
        {name}
      </p>

      <div className="flex items-center justify-between gap-3 py-0.5">
        <span className="flex items-center gap-1.5 text-slate-300">
          {color && (
            <span
              className="w-2 h-2 rounded-full shrink-0"
              style={{ backgroundColor: color }}
            />
          )}
          Valor:
        </span>
        <span className="font-mono font-semibold text-emerald-400">
          {formatCurrency(total)}
        </span>
      </div>

      <div className="flex items-center justify-between gap-3 py-0.5 text-[11px] text-slate-400">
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
  function renderContent() {
    if (isLoading) {
      return (
        <div className="flex flex-col justify-center items-center h-[160px]">
          <div className="animate-spin rounded-full h-7 w-7 border-b-2 border-blue-600 mb-2" />
          <p className="text-gray-400 text-xs font-medium">
            Carregando gráfico...
          </p>
        </div>
      );
    }

    if (error) {
      return (
        <div className="flex justify-center items-center h-[160px]">
          <p className="text-red-500 bg-red-50 px-3 py-1.5 rounded-lg text-xs font-medium">
            {error}
          </p>
        </div>
      );
    }

    if (!hasData) {
      return (
        <div className="text-center flex flex-col items-center justify-center py-6 h-[160px]">
          <p className="text-gray-400 text-xs font-medium">
            Nenhuma despesa encontrada para o período.
          </p>
        </div>
      );
    }

    return (
      <div className="grid grid-cols-1 sm:grid-cols-12 gap-4 items-center pt-1">
        <div className="sm:col-span-5 relative flex items-center justify-center h-[170px] w-full">
          <div className="absolute top-1/2 left-1/2 -translate-x-1/2 -translate-y-1/2 text-center pointer-events-none z-10">
            <span className="text-[9px] font-bold tracking-wider text-gray-400 uppercase block">
              TOTAL
            </span>
            <p className="text-sm font-extrabold text-gray-900 font-mono tracking-tight mt-0.5">
              {formatCurrency(totalGeneral)}
            </p>
          </div>

          <ResponsiveContainer width="100%" height="100%">
            <PieChart>
              <Pie
                data={enriched}
                dataKey="total"
                nameKey="name"
                cx="50%"
                cy="50%"
                innerRadius={42}
                outerRadius={64}
                paddingAngle={2}
                isAnimationActive={true}
                animationDuration={500}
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
                offset={10}
              />
            </PieChart>
          </ResponsiveContainer>
        </div>

        <div className="sm:col-span-7 flex flex-col gap-1.5 w-full max-h-[170px] overflow-y-auto pr-1 justify-center">
          {enriched.map((item, index) => (
            <div
              key={`legend-${item.name}`}
              className="flex items-center justify-between w-full py-1.5 px-2 hover:bg-slate-50 rounded-lg transition-colors gap-2"
            >
              <div className="flex items-center gap-2 min-w-0 flex-1">
                <span
                  className="w-2.5 h-2.5 rounded-full shrink-0"
                  style={{ backgroundColor: getColor(index, item.name) }}
                />
                <span
                  className="text-gray-700 font-medium text-xs truncate"
                  title={item.name}
                >
                  {item.name}
                </span>
              </div>

              <div className="flex items-center gap-2 font-mono text-xs shrink-0">
                <span className="text-gray-600 font-semibold">
                  {formatCurrency(item.total)}
                </span>

                <Badge
                  variant="default"
                  className="text-[10px] px-1.5 py-0.5 min-w-[32px] justify-center"
                >
                  {(item.percent * 100).toFixed(0)}%
                </Badge>
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-5 transition-all duration-300 hover:shadow-md">
      <div className="border-b border-gray-100 pb-2.5 mb-2.5">
        <h3 className="text-base font-bold text-gray-800">{title}</h3>
        {subtitle && <p className="text-xs text-gray-400 mt-0.5">{subtitle}</p>}
      </div>

      <div className="w-full flex justify-end mb-1">
        <DateFilter onChange={handleFilterChange} />
      </div>

      {renderContent()}
    </div>
  );
}
