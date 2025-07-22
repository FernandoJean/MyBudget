import { useEffect, useState } from "react";
import { ExpenseFilter, ExpenseForm, ExpensesTable } from "../components";
import { useCreateExpense, useExpenses, useSubCategories } from "../hooks";
import { Expense, ExpenseInput } from "../types";
import { FilterPeriodType } from "../enums";
import toast from "react-hot-toast";
import { useUpdateExpense } from "../hooks/expense/useUpdateExpense";
import { AppLayout } from "../components/layout/AppLayout";

export function Home() {
  const {
    handleCreateExpense,
    loading: loadingSubmit,
    error: errorSubmit,
  } = useCreateExpense();

  const {
    subCategories,
    loading: loadingSubs,
    error: errorSubs,
  } = useSubCategories();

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
  const [editingExpense, setEditingExpense] = useState<Expense | null>(null);
  const { handleUpdateExpense } = useUpdateExpense();

  function openEditModal(expense: Expense) {
    setEditingExpense(expense);
    setIsModalOpen(true);
  }

  async function handleSaveExpense(expense: ExpenseInput) {
    if (editingExpense) {
      // Modo edição
      await handleUpdateExpense(editingExpense.id, expense);
      toast.success("Despesa atualizada com sucesso!");
    } else {
      // Modo criação
      const result = await handleCreateExpense(expense);
      if (!result) {
        toast.error("Erro ao salvar despesa!");
        return;
      }
      toast.success("Despesa salva com sucesso!");
    }

    setIsModalOpen(false);
    setEditingExpense(null);
    reloadExpenses();
  }

  function reloadExpenses() {
    setReloadTrigger((prev) => prev + 1);
  }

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
    <AppLayout>
      <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
        {loadingSubmit && (
          <p className="mb-4 text-gray-500">Salvando despesa...</p>
        )}

        {errorSubmit && (
          <p className="mb-4 text-red-600">Erro: {errorSubmit}</p>
        )}

        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <div className="flex items-center justify-center gap-3 bg-gray-200 rounded-xl shadow-sm p-4 mb-6">
            <h2 className="text-gray-900 text-3xl font-semibold select-none">
              Minhas Despesas
            </h2>
          </div>

          <div className="flex justify-between mb-6 items-center">
            <button
              onClick={() => setIsModalOpen(true)}
              className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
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

          <div className="mt-6 overflow-visible">
            {loadingExpenses && (
              <p className="text-gray-600 italic">Carregando despesas...</p>
            )}
            {errorExpenses && (
              <p className="text-red-600 font-semibold">{errorExpenses}</p>
            )}
            {!loadingExpenses && !errorExpenses && (
              <ExpensesTable
                expenses={expenses}
                onReload={reloadExpenses}
                onEdit={openEditModal}
              />
            )}
          </div>

          {isModalOpen && (
            <div
              aria-hidden="true"
              className="fixed inset-0 bg-black/40 flex justify-center items-center z-50"
              onClick={() => setIsModalOpen(false)}
            >
              <div
                aria-hidden="true"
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

                <h3 className="text-2xl font-semibold mb-4 text-center">
                  Adicionar Despesa
                </h3>

                <ExpenseForm
                  subcategories={subCategories}
                  initialData={editingExpense ?? undefined}
                  onSubmit={handleSaveExpense}
                />
              </div>
            </div>
          )}
        </div>
      </div>
    </AppLayout>
  );
}
