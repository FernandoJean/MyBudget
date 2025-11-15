import { History, CalendarDays } from "lucide-react";
import { MonthlyBalanceCardProps } from "../../types";

export function MonthlyBalanceCard({
  currentBalance,
  previousBalance,
}: MonthlyBalanceCardProps) {
  return (
    <div className="bg-white rounded-xl shadow p-5 flex flex-col gap-5">
      <h3 className="text-lg font-semibold text-gray-800 text-center">
        Saldo Mensal
      </h3>

      <div className="flex justify-between px-4">
        <div className="flex items-center gap-3">
          <History className="text-gray-500" size={24} />
          <div>
            <p className="text-sm text-gray-500">Anterior</p>
            <p
              className={`text-xl font-bold ${
                previousBalance >= 0 ? "text-green-600" : "text-red-600"
              }`}
            >
              R$ {previousBalance.toFixed(2)}
            </p>
          </div>
        </div>

        <div className="flex items-center gap-3">
          <CalendarDays className="text-gray-500" size={24} />
          <div>
            <p className="text-sm text-gray-500">Atual</p>
            <p
              className={`text-xl font-bold ${
                currentBalance >= 0 ? "text-green-600" : "text-red-600"
              }`}
            >
              R$ {currentBalance.toFixed(2)}
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}
