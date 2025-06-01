import { useEffect, useState } from "react";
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

  const [reloadTrigger, setReloadTrigger] = useState(0);

  const {
    expenses,
    loading: loadingExpenses,
    error: errorExpenses,
  } = useExpenses({ periodType, startDate, endDate, reloadTrigger });

  const [isModalOpen, setIsModalOpen] = useState(false);

  async function handleAddExpense(expense: ExpenseInput) {
    const result = await submitExpense(expense);

    if (result) {
      setSuccess(true);
      setIsModalOpen(false);
      setReloadTrigger(prev => prev + 1);
    }
  }

  // Fechar modal com tecla ESC
  useEffect(() => {
    function handleEsc(e: KeyboardEvent) {
      if (e.key === "Escape") {
        setIsModalOpen(false);
      }
    }
    if (isModalOpen) {
      document.addEventListener("keydown", handleEsc);
    }
    return () => document.removeEventListener("keydown", handleEsc);
  }, [isModalOpen]);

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

        <div className="flex justify-between mb-6 items-center">
          <button
            onClick={() => setIsModalOpen(true)}
            className="ml-4 bg-indigo-600 text-white px-4 py-2 rounded hover:bg-indigo-700 transition"
          >
            Adicionar Despesa
          </button>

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

        {isModalOpen && (
          <div
            className="fixed inset-0 bg-black/40 flex justify-center items-center z-50"
            onClick={() => setIsModalOpen(false)}
          >
            <div
              className="bg-white rounded-lg p-6 max-w-3xl w-full relative"
              onClick={(e) => e.stopPropagation()}
            >
              <button
                onClick={() => setIsModalOpen(false)}
                className="absolute top-3 right-3 text-gray-600 hover:text-gray-900 text-xl font-bold"
                aria-label="Fechar"
              >
                &times;
              </button>

              <h3 className="text-2xl font-semibold mb-4">Adicionar Despesa</h3>

              <ExpenseForm
                subcategories={subCategories}
                onSubmit={handleAddExpense}
              />
            </div>
          </div>
        )}
      </div>
    </div>
  );
}
