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
import { useState } from "react";
import dayjs from "dayjs";
import { useGetExpensesBySubcategory } from "../../hooks";
import { DateFilter } from "..";

export function ExpensePieChartBySubcategory() {
  const [startDate, setStartDate] = useState(
    dayjs().startOf("month").format("YYYY-MM-DD")
  );

  const [endDate, setEndDate] = useState(
    dayjs().endOf("month").format("YYYY-MM-DD")
  );

  const { data, loading, error } = useGetExpensesBySubcategory({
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

  const subcategories = data?.subcategories ?? [];

  if (!subcategories.length) {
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
          <h3 className="text-xl font-semibold">Gastos por subcategoria</h3>
          <DateFilter onChange={handleFilterChange} />
        </div>

        <div className="text-center flex flex-col items-center gap-4">
          <p className="text-gray-500 italic">
            Nenhuma despesa encontrada para o período.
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

  const total = subcategories.reduce((s, c) => s + Number(c.total ?? 0), 0);

  const enriched = subcategories.map((c) => ({
    ...c,
    total: Number(c.total ?? 0),
    percent: total > 0 ? Number(c.total ?? 0) / total : 0,
  }));

  return (
    <div className="bg-white rounded-2xl shadow-md p-6">
      <div className="flex justify-between items-center mb-4">
        <h3 className="text-xl font-semibold">Gastos por subcategoria</h3>
        <DateFilter onChange={handleFilterChange} />
      </div>
      <div style={{ width: "100%", height: 300 }}>
        <ResponsiveContainer>
          <PieChart>
            <Pie
              data={enriched}
              dataKey="total"
              nameKey="subcategoryName"
              cx="50%"
              cy="50%"
              outerRadius={100}
              label={(entry: any) =>
                entry.subcategoryName +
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

                const subcategoryName = props?.payload?.subcategoryName ?? _name;

                return [`${formattedValue}`, subcategoryName];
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
