import { useState, useCallback } from "react";
import { Plus, TrendingUp } from "lucide-react";
import toast from "react-hot-toast";
import { IncomeForm, Modal, PeriodFilter } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { Income, IncomeInput } from "../types";
import { FilterPeriodType } from "../enums";
import {
  useCreateIncome,
  useErrorToast,
  useEscKey,
  useIncomes,
  useUpdateIncome,
} from "../hooks";
import { IncomeTable } from "../components/income/IncomeTable";

type ModalType = "create" | "edit" | null;

interface ModalState {
  type: ModalType;
  income: Income | null;
}

export function IncomesPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days,
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();

  const [modalState, setModalState] = useState<ModalState>({
    type: null,
    income: null,
  });

  const {
    createIncome,
    isLoading: isCreating,
    error: createError,
  } = useCreateIncome();

  const {
    updateIncome,
    isLoading: isUpdating,
    error: updateError,
  } = useUpdateIncome();

  const {
    incomes,
    isLoading: loadingIncomes,
    error: errorIncomes,
  } = useIncomes({ periodType, startDate, endDate, reloadTrigger });

  const reloadIncomes = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  const closeModal = useCallback(() => {
    setModalState({ type: null, income: null });
  }, []);

  const openCreateModal = useCallback(() => {
    setModalState({ type: "create", income: null });
  }, []);

  const openEditModal = useCallback((income: Income) => {
    setModalState({ type: "edit", income });
  }, []);

  async function handleSaveIncome(data: IncomeInput) {
    if (modalState.type === "edit" && modalState.income) {
      const success = await updateIncome(modalState.income.id, data);
      if (success) {
        toast.success("Receita atualizada com sucesso!");
        closeModal();
        reloadIncomes();
      }
    } else if (modalState.type === "create") {
      const result = await createIncome(data);
      if (result) {
        toast.success("Receita cadastrada com sucesso!");
        closeModal();
        reloadIncomes();
      }
    }
  }

  useEscKey(closeModal, modalState.type !== null);
  useErrorToast(createError);
  useErrorToast(updateError);

  const isFormLoading = isCreating || isUpdating;

  const renderMainContent = () => {
    if (loadingIncomes) {
      return (
        <div className="flex flex-col items-center justify-center py-16 bg-white rounded-xl border border-gray-200/80 shadow-sm">
          <div className="w-8 h-8 border-3 border-indigo-600 border-t-transparent rounded-full animate-spin" />
          <p className="text-sm font-medium text-gray-500 mt-3">
            Carregando receitas...
          </p>
        </div>
      );
    }

    if (errorIncomes) {
      return (
        <div className="p-4 rounded-xl bg-red-50 border border-red-200 text-red-700 text-sm font-medium">
          {errorIncomes}
        </div>
      );
    }

    return (
      <IncomeTable
        incomes={incomes}
        onReload={reloadIncomes}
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
              Receitas
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Acompanhe e gerencie todas as suas entradas financeiras.
            </p>
          </div>

          <button
            type="button"
            onClick={openCreateModal}
            className="inline-flex items-center justify-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium px-4 py-2.5 rounded-xl shadow-sm hover:shadow transition-all duration-200 active:scale-[0.98]"
          >
            <Plus className="w-5 h-5" />
            Nova Receita
          </button>
        </div>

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

        {renderMainContent()}

        <Modal
          isOpen={modalState.type === "create" || modalState.type === "edit"}
          onClose={closeModal}
          title={modalState.type === "edit" ? "Editar Receita" : "Nova Receita"}
          description="Preencha as informações da receita financeira"
          icon={<TrendingUp className="w-5 h-5" />}
        >
          <IncomeForm
            onSubmit={handleSaveIncome}
            initialData={modalState.income ?? undefined}
            isLoading={isFormLoading}
          />
        </Modal>
      </div>
    </AppLayout>
  );
}
