import { useState, useCallback } from "react";
import { ExpenseForm, ExpensesTable, Modal, PeriodFilter } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import {
  useCreateExpense,
  useEscKey,
  useExpenses,
  useSubcategories,
  useUpdateExpense,
} from "../hooks";
import toast from "react-hot-toast";
import { Expense, ExpenseInput } from "../types";
import { FilterPeriodType } from "../enums";

export function ExpensesPage() {
  const {
    handleCreateExpense,
    loading: createLoading,
    error: createError,
  } = useCreateExpense();

  const { handleUpdateExpense } = useUpdateExpense();

  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();
  const [reloadTrigger, setReloadTrigger] = useState(0);

  const { subcategories, error: errorSubcategories } = useSubcategories({
    reloadTrigger,
  });

  const {
    expenses,
    loading: loadingExpenses,
    error: errorExpenses,
  } = useExpenses({ periodType, startDate, endDate, reloadTrigger });

  const [modal, setModal] = useState<{
    open: boolean;
    expense: Expense | null;
  }>({
    open: false,
    expense: null,
  });

  const openNewExpenseModal = useCallback(
    () => setModal({ open: true, expense: null }),
    []
  );

  const openEditModal = useCallback(
    (expense: Expense) => setModal({ open: true, expense }),
    []
  );

  const closeModal = useCallback(
    () => setModal({ open: false, expense: null }),
    []
  );

  async function handleCreate(expense: ExpenseInput) {
    const result = await handleCreateExpense(expense);

    if (!result) {
      toast.error("Erro ao salvar despesa!");
      return;
    }

    toast.success("Despesa salva com sucesso!");
  }

  async function handleUpdate(expense: ExpenseInput) {
    if (!modal.expense) return;

    await handleUpdateExpense(modal.expense.id, expense);
    toast.success("Despesa atualizada com sucesso!");
  }

  async function handleSaveExpense(expense: ExpenseInput) {
    if (modal.expense) {
      await handleUpdate(expense);
    } else {
      await handleCreate(expense);
    }

    closeModal();
    reloadExpenses();
  }

  const reloadExpenses = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  useEscKey(closeModal, modal.open);

  if (errorSubcategories) {
    return (
      <p className="text-red-600">
        Erro ao carregar subcategorias: {errorSubcategories}
      </p>
    );
  }
  return (
    <AppLayout>
      <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
        {createLoading && (
          <p className="mb-4 text-gray-500">Salvando despesa...</p>
        )}

        {createError && (
          <p className="mb-4 text-red-600">Erro: {createError}</p>
        )}

        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <div className="flex items-center justify-center gap-3 bg-gray-200 rounded-xl shadow-sm p-4 mb-6">
            <h2 className="text-gray-900 text-3xl font-semibold select-none">
              Minhas Despesas
            </h2>
          </div>

          <div className="flex justify-between mb-6 items-center">
            <button
              onClick={openNewExpenseModal}
              className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
            >
              Adicionar Despesa
            </button>

            <div className="flex justify-end mb-6">
              <PeriodFilter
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
            {(!loadingExpenses && !errorExpenses) && (
              <ExpensesTable
                expenses={expenses}
                onReload={reloadExpenses}
                onEdit={openEditModal}
              />
            )}
          </div>

          <Modal
            isOpen={modal.open}
            onClose={closeModal}
            title={modal.expense ? "Editar Despesa" : "Adicionar Despesa"}
          >
            <ExpenseForm
              subcategories={subcategories}
              initialData={modal.expense ?? undefined}
              onSubmit={handleSaveExpense}
            />
          </Modal>
        </div>
      </div>
    </AppLayout>
  );
}
