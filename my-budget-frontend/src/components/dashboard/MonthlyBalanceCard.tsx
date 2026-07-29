import { memo } from "react";
import { History, CalendarDays, TrendingUp } from "lucide-react";
import { MonthlyBalanceCardProps } from "../../types";
import { formatCurrency } from "../../utils";

export const MonthlyBalanceCard = memo(
  ({ currentBalance, previousBalance }: Readonly<MonthlyBalanceCardProps>) => {
    const isPositive = currentBalance >= 0;

    return (
      <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 hover:shadow-md transition-shadow duration-300">
        <div className="flex items-center gap-2 mb-6">
          <div className="p-2 bg-blue-50 rounded-lg">
            <TrendingUp className="text-blue-600" size={20} />
          </div>
          <div>
            <h3 className="text-sm font-bold text-gray-800">Saldo Mensal</h3>
            <p className="text-[10px] text-gray-400 uppercase tracking-wider">
              Comparativo de períodos
            </p>
          </div>
        </div>

        <div className="flex justify-between items-center gap-4">
          <div className="flex items-center gap-3">
            <div className="p-2 bg-gray-50 rounded-xl">
              <History className="text-gray-400" size={20} />
            </div>
            <div>
              <p className="text-[10px] uppercase font-bold text-gray-400">
                Anterior
              </p>
              <p className="text-sm font-mono font-semibold text-gray-700">
                {formatCurrency(previousBalance)}
              </p>
            </div>
          </div>

          <div className="h-8 w-px bg-gray-100" />

          <div className="flex items-center gap-3">
            <div>
              <p className="text-[10px] uppercase font-bold text-gray-400 text-right">
                Atual
              </p>
              <p
                className={`text-sm font-mono font-black ${
                  isPositive ? "text-success" : "text-danger"
                }`}
              >
                {formatCurrency(currentBalance)}
              </p>
            </div>
            <div
              className={`p-2 rounded-xl ${
                isPositive ? "bg-success/10" : "bg-danger/10"
              }`}
            >
              <CalendarDays
                className={isPositive ? "text-success" : "text-danger"}
                size={20}
              />
            </div>
          </div>
        </div>
      </div>
    );
  },
);

MonthlyBalanceCard.displayName = "MonthlyBalanceCard";
