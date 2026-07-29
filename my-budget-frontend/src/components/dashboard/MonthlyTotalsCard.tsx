import { memo } from "react";
import { ArrowDownCircle, ArrowUpCircle, PieChart } from "lucide-react";
import { MonthlyTotalsCardProps } from "../../types";
import { formatCurrency } from "../../utils";

export const MonthlyTotalsCard = memo(
  ({ totalExpenses, totalIncomes }: Readonly<MonthlyTotalsCardProps>) => {
    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 hover:shadow-md transition-shadow duration-300">
        <div className="flex items-center gap-2 mb-6">
          <div className="p-2 bg-purple-50 rounded-lg">
            <PieChart className="text-purple-600" size={20} />
          </div>
          <div>
            <h3 className="text-sm font-bold text-gray-800">
              Fluxo Financeiro
            </h3>
            <p className="text-[10px] text-gray-400 uppercase tracking-wider">
              Entradas vs. Saídas
            </p>
          </div>
        </div>

        <div className="flex justify-between items-center gap-4">
          <div className="flex items-center gap-3">
            <div className="p-2 bg-danger/10 rounded-xl">
              <ArrowDownCircle className="text-danger" size={20} />
            </div>
            <div>
              <p className="text-[10px] uppercase font-bold text-gray-400">
                Gastos
              </p>
              <p className="text-sm font-mono font-black text-danger">
                {formatCurrency(totalExpenses)}
              </p>
            </div>
          </div>

          <div className="h-8 w-px bg-gray-100" />

          <div className="flex items-center gap-3">
            <div>
              <p className="text-[10px] uppercase font-bold text-gray-400 text-right">
                Receitas
              </p>
              <p className="text-sm font-mono font-black text-success">
                {formatCurrency(totalIncomes)}
              </p>
            </div>
            <div className="p-2 bg-success/10 rounded-xl">
              <ArrowUpCircle className="text-success" size={20} />
            </div>
          </div>
        </div>
      </div>
    );
  },
);

MonthlyTotalsCard.displayName = "MonthlyTotalsCard";
