import { AppLayout } from "../components/layout/AppLayout";
import { Link } from "react-router-dom";
import { DollarSign, BarChart2, Folder, Layers } from "lucide-react";
import {
  LineChart,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from "recharts";
import { useEffect, useState, useMemo } from "react";
import dayjs from "dayjs";
import { useExpenses, useIncomes } from "../hooks";
import { FilterPeriodType } from "../enums";

interface DailyData {
  date: string;
  salary: number;      // saldo do salário após receitas e despesas
  cost: number;        // despesas pagas acumuladas
  unpaidCost: number;  // despesas não pagas acumuladas
}

export function Home() {
  const cards = [
    { label: "Despesas", icon: <DollarSign size={32} />, to: "/expenses", color: "bg-red-100 text-red-700 hover:bg-red-200" },
    { label: "Receitas", icon: <BarChart2 size={32} />, to: "/incomes", color: "bg-green-100 text-green-700 hover:bg-green-200" },
    { label: "Categorias", icon: <Folder size={32} />, to: "/categories", color: "bg-blue-100 text-blue-700 hover:bg-blue-200" },
    { label: "Subcategorias", icon: <Layers size={32} />, to: "/subcategories", color: "bg-purple-100 text-purple-700 hover:bg-purple-200" },
  ];

  const startOfMonth = useMemo(() => dayjs().startOf("month"), []);
  const endOfMonth = useMemo(() => dayjs().endOf("month"), []);
  const days = endOfMonth.diff(startOfMonth, "day") + 1;

  // Hooks de despesas e receitas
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
  const dailyData: DailyData[] = [];
  let salaryRemaining = 0; // começa em 0
  let accumulatedPaid = 0;
  let accumulatedUnpaid = 0;

  for (let i = 0; i < days; i++) {
    const date = startOfMonth.add(i, "day");

    // Receitas do dia
    const dailyIncome = incomes
      .filter(inc => dayjs(inc.date).isSame(date, "day"))
      .reduce((sum, inc) => sum + inc.amount, 0);

    salaryRemaining += dailyIncome;

    // Despesas pagas do dia
    const dailyPaidExpenses = expenses
      .filter(exp => dayjs(exp.date).isSame(date, "day") && exp.paymentStatus === "Paid")
      .reduce((sum, exp) => sum + exp.amount, 0);

    accumulatedPaid += dailyPaidExpenses;
    salaryRemaining -= dailyPaidExpenses; // decrementa salário

    // Despesas não pagas do dia
    const dailyUnpaidExpenses = expenses
      .filter(exp => dayjs(exp.date).isSame(date, "day") && exp.paymentStatus !== "Paid")
      .reduce((sum, exp) => sum + exp.amount, 0);

    accumulatedUnpaid += dailyUnpaidExpenses;

    dailyData.push({
      date: date.format("DD/MM"),
      salary: salaryRemaining,
      cost: accumulatedPaid,
      unpaidCost: accumulatedUnpaid,
    });
  }

  setData(dailyData);
}, [expenses, incomes, startOfMonth, days]);


  return (
    <AppLayout showSidebar={false} showHeader={false}>
      <div className="flex flex-col items-center p-8 max-w-5xl mx-auto">
        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <h2 className="text-gray-900 text-3xl font-semibold mb-6 text-center">
            Bem-vindo ao Financeiro 💰
          </h2>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-6 mb-8">
            {cards.map(({ label, icon, to, color }) => (
              <Link
                key={label}
                to={to}
                className={`flex items-center justify-between p-6 rounded-xl shadow transition ${color} focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-gray-500`}
              >
                <div className="flex items-center gap-4">
                  {icon}
                  <span className="text-lg font-semibold">{label}</span>
                </div>
                <span className="text-sm font-medium">→</span>
              </Link>
            ))}
          </div>

          <h3 className="text-xl font-semibold mb-4 text-center">
            Burndown do mês
          </h3>
          <div style={{ width: "100%", height: 300 }}>
            <ResponsiveContainer>
              <LineChart data={data}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="date" />
                <YAxis />
                <Tooltip />
                <Legend />
                <Line type="monotone" dataKey="salary" stroke="#4ade80" name="Saldo Salário" />
                <Line type="monotone" dataKey="cost" stroke="#f87171" name="Despesas Pagas" />
                <Line type="monotone" dataKey="unpaidCost" stroke="#fbbf24" name="Despesas Não Pagas" />
              </LineChart>
            </ResponsiveContainer>
          </div>
        </div>
      </div>
    </AppLayout>
  );
}
