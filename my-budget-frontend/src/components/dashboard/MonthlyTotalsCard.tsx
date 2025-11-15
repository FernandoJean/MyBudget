import { ArrowDownCircle, ArrowUpCircle } from "lucide-react";
import { MonthlyTotalsCardProps } from "../../types";

export function MonthlyTotalsCard({
  totalExpenses,
  totalIncomes,
}: MonthlyTotalsCardProps) {
  return (
    <div className="bg-white rounded-xl shadow p-5 flex flex-col gap-5">
      <h3 className="text-lg font-semibold text-gray-800 text-center">
        Fluxo do mês
      </h3>

      <div className="flex justify-between px-4">
        <div className="flex items-center gap-3">
          <ArrowDownCircle className="text-red-500" size={24} />
          <div>
            <p className="text-sm text-gray-500">Gastos</p>
            <p className="text-xl font-bold text-red-600">
              R$ {totalExpenses.toFixed(2)}
            </p>
          </div>
        </div>

        <div className="flex items-center gap-3">
          <ArrowUpCircle className="text-green-500" size={24} />
          <div>
            <p className="text-sm text-gray-500">Receitas</p>
            <p className="text-xl font-bold text-green-600">
              R$ {totalIncomes.toFixed(2)}
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}
