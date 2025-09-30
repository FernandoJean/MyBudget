import { AppLayout } from "../components/layout/AppLayout";
import { Link } from "react-router-dom";
import { DollarSign, BarChart2, Folder, Layers } from "lucide-react";
import { BurndownChart } from "../components";

export function Home() {
  const cards = [
    {
      label: "Despesas",
      icon: <DollarSign size={32} />,
      to: "/expenses",
      color: "bg-red-100 text-red-700 hover:bg-red-200",
    },
    {
      label: "Receitas",
      icon: <BarChart2 size={32} />,
      to: "/incomes",
      color: "bg-green-100 text-green-700 hover:bg-green-200",
    },
    {
      label: "Categorias",
      icon: <Folder size={32} />,
      to: "/categories",
      color: "bg-blue-100 text-blue-700 hover:bg-blue-200",
    },
    {
      label: "Subcategorias",
      icon: <Layers size={32} />,
      to: "/subcategories",
      color: "bg-purple-100 text-purple-700 hover:bg-purple-200",
    },
  ];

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
        </div>
      </div>

      <div className="flex flex-col items-center p-8 max-w-5xl mx-auto">
        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <h3 className="text-xl font-semibold mb-4 text-center">
            Burndown do mês
          </h3>
          <BurndownChart />
        </div>
      </div>
    </AppLayout>
  );
}
