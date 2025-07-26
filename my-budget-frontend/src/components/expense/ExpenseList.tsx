import { useState } from "react";
import { useExpenses } from "../../hooks";
import { FilterPeriodType } from "../../enums";
import { PeriodFilter } from "../ui/PeriodFilter";

export function ExpenseList() {
  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();

  const { expenses, loading, error } = useExpenses({
    periodType,
    startDate,
    endDate,
  });

  return (
    <div className="max-w-3xl mx-auto p-6 bg-white rounded shadow">
      <h2 className="text-2xl font-bold mb-6 text-gray-800">Despesas</h2>

      <PeriodFilter
        periodType={periodType}
        onPeriodTypeChange={setPeriodType}
        startDate={startDate}
        endDate={endDate}
        onStartDateChange={setStartDate}
        onEndDateChange={setEndDate}
      />

      {loading && (
        <p className="mt-4 text-gray-600 italic">Carregando despesas...</p>
      )}

      {error && <p className="mt-4 text-red-600 font-semibold">{error}</p>}

      <ul className="mt-6 space-y-3">
        {expenses.length === 0 && !loading && !error && (
          <li className="text-gray-500 italic">Nenhuma despesa encontrada.</li>
        )}
        {expenses.map((expense) => (
          <li
            key={expense.id}
            className="border border-gray-300 rounded p-3 flex justify-between items-center hover:shadow-md transition"
          >
            <div>
              <p className="font-medium text-gray-900">{expense.description}</p>
              <p className="text-sm text-gray-500">{expense.date}</p>
            </div>
            <span className="font-semibold text-indigo-600">
              R$ {expense.amount.toFixed(2)}
            </span>
          </li>
        ))}
      </ul>
    </div>
  );
}
