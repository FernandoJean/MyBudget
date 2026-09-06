import { useState, useCallback } from "react";
import toast from "react-hot-toast";
import { ExpenseForm, ExpensesTable, Modal, PeriodFilter } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { Expense, ExpenseInput } from "../types";
import { FilterPeriodType } from "../enums";
import {
  useCreateExpense,
  useErrorToast,
  useEscKey,
  useExpenses,
  useSubcategories,
  useUpdateExpense,
} from "../hooks";

type ModalType = "create" | "edit" | null;

interface ModalState {
  type: ModalType;
  expense: Expense | null;
}

export function ExpensesPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [modalState, setModalState] = useState<ModalState>({
    type: null,
    expense: null,
  });

  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days,
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();

  const {
    createExpense,
    isLoading: isCreating,
    error: createError,
  } = useCreateExpense();

  const { updateExpense, isLoading: isUpdating } = useUpdateExpense();

  const { subcategories, error: errorSubcategories } = useSubcategories({
    reloadTrigger,
  });

  const {
    expenses,
    isLoading: loadingExpenses,
    error: errorExpenses,
  } = useExpenses({ periodType, startDate, endDate, reloadTrigger });

  const reloadExpenses = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  const closeModal = useCallback(() => {
    setModalState({ type: null, expense: null });
  }, []);

  const openCreateModal = useCallback(() => {
    setModalState({ type: "create", expense: null });
  }, []);

  const openEditModal = useCallback((expense: Expense) => {
    setModalState({ type: "edit", expense });
  }, []);

  async function handleSaveExpense(expenseData: ExpenseInput) {
    if (modalState.type === "edit" && modalState.expense) {
      const success = await updateExpense(modalState.expense.id, expenseData);
      if (success !== false) {
        toast.success("Despesa atualizada com sucesso!");
        closeModal();
        reloadExpenses();
      }
    } else if (modalState.type === "create") {
      const result = await createExpense(expenseData);
      if (result) {
        toast.success("Despesa salva com sucesso!");
        closeModal();
        reloadExpenses();
      } else {
        toast.error("Erro ao salvar despesa!");
      }
    }
  }

  useEscKey(closeModal, modalState.type !== null);
  useErrorToast(createError);
  useErrorToast(errorSubcategories);

  const isFormLoading = isCreating || isUpdating;

  const renderMainContent = () => {
    if (loadingExpenses) {
      return (
        <div className="flex flex-col items-center justify-center py-16 bg-white rounded-xl border border-gray-200/80 shadow-sm">
          <div className="w-8 h-8 border-3 border-indigo-600 border-t-transparent rounded-full animate-spin" />
          <p className="text-sm font-medium text-gray-500 mt-3">
            Carregando despesas...
          </p>
        </div>
      );
    }

    if (errorExpenses) {
      return (
        <div className="p-4 rounded-xl bg-red-50 border border-red-200 text-red-700 text-sm font-medium">
          {errorExpenses}
        </div>
      );
    }

    return (
      <ExpensesTable
        expenses={expenses}
        onReload={reloadExpenses}
        onEdit={openEditModal}
      />
    );
  };

  return (
    <AppLayout>
      <div className="max-w-6xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-2xl font-bold text-gray-900 tracking-tight sm:text-3xl">
              Despesas
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Gerencie suas despesas e acompanhe seus gastos em tempo real.
            </p>
          </div>

          <button
            type="button"
            onClick={openCreateModal}
            className="inline-flex items-center justify-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium px-4 py-2.5 rounded-xl shadow-sm hover:shadow transition-all duration-200 active:scale-[0.98]"
          >
            <svg
              className="w-5 h-5"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                strokeWidth={2}
                d="M12 4v16m8-8H4"
              />
            </svg>
            Nova Despesa
          </button>
        </div>

        <div className="mb-6 flex justify-end">
          <PeriodFilter
            periodType={periodType}
            onPeriodTypeChange={setPeriodType}
            startDate={startDate}
            endDate={endDate}
            onStartDateChange={setStartDate}
            onEndDateChange={setEndDate}
          />
        </div>

        {renderMainContent()}

        <Modal
          isOpen={modalState.type === "create" || modalState.type === "edit"}
          onClose={closeModal}
          title={
            modalState.type === "edit" ? "Editar Despesa" : "Adicionar Despesa"
          }
        >
          <ExpenseForm
            subcategories={subcategories}
            initialData={modalState.expense ?? undefined}
            onSubmit={handleSaveExpense}
            isLoading={isFormLoading}
          />
        </Modal>
      </div>
    </AppLayout>
  );
}
