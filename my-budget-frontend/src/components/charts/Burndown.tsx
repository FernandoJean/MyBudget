import dayjs from "dayjs";
import { useEffect, useMemo, useState } from "react";
import { useExpenses, useIncomes } from "../../hooks";
import { FilterPeriodType } from "../../enums";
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
import { DailyData } from "../../types";

export function BurndownChart() {
  const startOfMonth = useMemo(() => dayjs().startOf("month"), []);
  const endOfMonth = useMemo(() => dayjs().endOf("month"), []);
  const days = endOfMonth.diff(startOfMonth, "day") + 1;

  const { expenses = [] } = useExpenses({
    periodType: FilterPeriodType.Interval,
    startDate: startOfMonth.format("YYYY-MM-DD"),
    endDate: endOfMonth.format("YYYY-MM-DD"),
    reloadTrigger: 0,
  });

  const { incomes = [] } = useIncomes({
    periodType: FilterPeriodType.Interval,
    startDate: startOfMonth.format("YYYY-MM-DD"),
    endDate: endOfMonth.format("YYYY-MM-DD"),
    reloadTrigger: 0,
  });

  const [data, setData] = useState<DailyData[]>([]);

  useEffect(() => {
    const dailyData: DailyData[] & { isToday?: boolean }[] = [];
    let salaryRemaining = 0;
    let accumulatedPaid = 0;
    let accumulatedUnpaid = 0;

    const today = dayjs().startOf("day");

    for (let i = 0; i < days; i++) {
      const date = startOfMonth.add(i, "day");

      const dailyIncome = incomes
        .filter((inc) => dayjs(inc.date).isSame(date, "day"))
        .reduce((sum, inc) => sum + inc.amount, 0);

      salaryRemaining += dailyIncome;

      const dailyPaidExpenses = expenses
        .filter(
          (exp) =>
            dayjs(exp.date).isSame(date, "day") && exp.paymentStatus === "Paid"
        )
        .reduce((sum, exp) => sum + exp.amount, 0);

      accumulatedPaid += dailyPaidExpenses;
      salaryRemaining -= dailyPaidExpenses;

      const dailyUnpaidExpenses = expenses
        .filter(
          (exp) =>
            dayjs(exp.date).isSame(date, "day") && exp.paymentStatus !== "Paid"
        )
        .reduce((sum, exp) => sum + exp.amount, 0);

      accumulatedUnpaid += dailyUnpaidExpenses;

      dailyData.push({
        date: date.format("DD/MM"),
        salary: salaryRemaining,
        cost: accumulatedPaid,
        unpaidCost: accumulatedUnpaid,
        isToday: date.isSame(today, "day"),
      });
    }

    setData(dailyData);
  }, [expenses, incomes, startOfMonth, days]);

  return (
    <div style={{ width: "auto", height: 300 }}>
      <ResponsiveContainer>
        <LineChart margin={{ left: 10, top: 10 }} data={data}>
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
                position: "insideTop",
                fill: "#60a5fa",
                offset: 10,
              }}
            />
          )}
        </LineChart>
      </ResponsiveContainer>
    </div>
  );
}
