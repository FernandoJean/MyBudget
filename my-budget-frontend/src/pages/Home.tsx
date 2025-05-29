import { useState } from "react";
import { ExpenseFilter, ExpenseForm, ExpensesTable } from "../components";
import { useCreateExpense, useExpenses, useSubCategories } from "../hooks";
import { ExpenseInput } from "../types";
import { FilterPeriodType } from "../enums";

export function Home() {
  const {
    submitExpense,
    loading: loadingSubmit,
    error: errorSubmit,
  } = useCreateExpense();

  const {
    subCategories,
    loading: loadingSubs,
    error: errorSubs,
  } = useSubCategories();

  const [success, setSuccess] = useState(false);

  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();

  const {
    expenses,
    loading: loadingExpenses,
    error: errorExpenses,
  } = useExpenses({ periodType, startDate, endDate });

  async function handleAddExpense(expense: ExpenseInput) {
    const result = await submitExpense(expense);
    if (result) {
      setSuccess(true);
    }
  }

  if (loadingSubs) return <p>Carregando subcategorias...</p>;

  if (errorSubs)
    return (
      <p className="text-red-600">
        Erro ao carregar subcategorias: {errorSubs}
      </p>
    );

  return (
    <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
      <h1 className="text-4xl font-bold mb-8 text-center text-indigo-600">
        Home - Minhas Despesas
      </h1>

      {loadingSubmit && (
        <p className="mb-4 text-gray-500">Salvando despesa...</p>
      )}

      {errorSubmit && <p className="mb-4 text-red-600">Erro: {errorSubmit}</p>}

      <ExpenseForm subcategories={subCategories} onSubmit={handleAddExpense} />

      {success && (
        <p className="mt-4 mb-8 text-green-600 font-semibold">
          ✅ Despesa salva com sucesso!
        </p>
      )}

      <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
        <div className="flex items-center justify-center gap-3 bg-gray-200 rounded-xl shadow-sm p-4 mb-6">
          <span className="text-gray-700 text-3xl select-none">💼</span>
          <h2 className="text-gray-900 text-3xl font-semibold select-none">
            Minhas Despesas
          </h2>
        </div>

        <div className="flex justify-end mb-6">
          <ExpenseFilter
            periodType={periodType}
            onPeriodTypeChange={setPeriodType}
            startDate={startDate}
            endDate={endDate}
            onStartDateChange={setStartDate}
            onEndDateChange={setEndDate}
          />
        </div>

        <div className="mt-6 overflow-x-auto">
          {loadingExpenses && (
            <p className="text-gray-600 italic">Carregando despesas...</p>
          )}
          {errorExpenses && (
            <p className="text-red-600 font-semibold">{errorExpenses}</p>
          )}
          {!loadingExpenses && !errorExpenses && expenses.length === 0 && (
            <p className="text-gray-500 italic">Nenhuma despesa encontrada.</p>
          )}
          {!loadingExpenses && !errorExpenses && (
            <ExpensesTable expenses={expenses} />
          )}
        </div>
      </div>
    </div>
  );
}
