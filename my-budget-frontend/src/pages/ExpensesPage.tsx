import { useState, useCallback, useEffect, useMemo } from "react";
import { Plus, TrendingDown } from "lucide-react";
import toast from "react-hot-toast";
import {
  Button,
  ExpenseForm,
  ExpensesTable,
  Modal,
  PaymentCardFilter,
  PeriodFilter,
} from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { Expense, ExpenseInput } from "../types";
import { FilterPeriodType } from "../enums";
import { formatCurrency } from "../utils";
import {
  useCreateExpense,
  useErrorToast,
  useEscKey,
  useExpenses,
  useSubcategories,
  useUpdateExpense,
  useMaterializeRecurringExpenses,
  usePaymentCards,
} from "../hooks";

export function ExpensesPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days,
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();
  const [selectedCardId, setSelectedCardId] = useState<string>("");

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<Expense | null>(null);

  const {
    createExpense,
    isLoading: isCreating,
    error: createError,
  } = useCreateExpense();

  const {
    updateExpense,
    isLoading: isUpdating,
    error: updateError,
  } = useUpdateExpense();

  const { materializeForMonth } = useMaterializeRecurringExpenses();
  const { paymentCards } = usePaymentCards();

  const { subcategories, error: errorSubcategories } = useSubcategories({
    reloadTrigger,
  });

  const {
    expenses,
    isLoading: loadingExpenses,
    error: errorExpenses,
  } = useExpenses({ periodType, startDate, endDate, reloadTrigger });

  const filteredExpenses = useMemo(() => {
    if (!selectedCardId) return expenses;
    if (selectedCardId === "ALL_CARDS") {
      return expenses.filter((e) => Boolean(e.paymentCardId));
    }
    return expenses.filter((e) => e.paymentCardId === selectedCardId);
  }, [expenses, selectedCardId]);

  const filteredTotal = useMemo(() => {
    return filteredExpenses.reduce((acc, item) => acc + item.amount, 0);
  }, [filteredExpenses]);

  const reloadExpenses = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  const closeModal = useCallback(() => {
    setIsModalOpen(false);
    setEditingItem(null);
  }, []);

  const openCreateModal = useCallback(() => {
    setEditingItem(null);
    setIsModalOpen(true);
  }, []);

  const openEditModal = useCallback((expense: Expense) => {
    setEditingItem(expense);
    setIsModalOpen(true);
  }, []);

  useEffect(() => {
    const today = new Date();
    const currentYear = today.getFullYear();
    const currentMonth = today.getMonth() + 1;

    void materializeForMonth(currentYear, currentMonth).then((success) => {
      if (success) {
        reloadExpenses();
      }
    });
  }, [materializeForMonth, reloadExpenses]);

  async function handleSaveExpense(expenseData: ExpenseInput) {
    if (editingItem) {
      const success = await updateExpense(editingItem.id, expenseData);
      if (success) {
        toast.success("Despesa atualizada com sucesso!");
        closeModal();
        reloadExpenses();
      }
    } else {
      const result = await createExpense(expenseData);
      if (result) {
        toast.success("Despesa cadastrada com sucesso!");
        closeModal();
        reloadExpenses();
      }
    }
  }

  useEscKey(closeModal, isModalOpen);
  useErrorToast(createError);
  useErrorToast(updateError);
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
        expenses={filteredExpenses}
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

          <Button
            type="button"
            variant="primary"
            onClick={openCreateModal}
            className="flex items-center justify-center gap-2 font-medium"
          >
            <Plus size={18} />
            <span>Nova Despesa</span>
          </Button>
        </div>

        <div className="flex flex-col lg:flex-row lg:items-center justify-between gap-3 mb-6">
          <PaymentCardFilter
            cards={paymentCards}
            selectedCardId={selectedCardId}
            onChange={setSelectedCardId}
          />

          <div className="flex flex-wrap items-center gap-2.5 self-start lg:self-auto">
            {selectedCardId && (
              <div className="h-9 px-3 rounded-lg bg-rose-50 border border-rose-100 text-xs font-semibold text-rose-700 inline-flex items-center whitespace-nowrap">
                Total filtrado: {formatCurrency(filteredTotal)}
              </div>
            )}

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

        {renderMainContent()}

        <Modal
          isOpen={isModalOpen}
          onClose={closeModal}
          title={editingItem ? "Editar Despesa" : "Nova Despesa"}
          description="Preencha as informações da despesa financeira"
          icon={<TrendingDown className="w-5 h-5" />}
        >
          <ExpenseForm
            subcategories={subcategories}
            initialData={editingItem ?? undefined}
            onSubmit={handleSaveExpense}
            isLoading={isFormLoading}
          />
        </Modal>
      </div>
    </AppLayout>
  );
}
