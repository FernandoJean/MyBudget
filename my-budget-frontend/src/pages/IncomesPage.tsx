import { useState, useCallback } from "react";
import { IncomeForm, Modal, PeriodFilter } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import {
  useCreateIncome,
  useEscKey,
  useIncomes,
  useUpdateIncome,
} from "../hooks";
import toast from "react-hot-toast";
import { Income, IncomeInput } from "../types";
import { IncomeTable } from "../components/income/IncomeTable";
import { FilterPeriodType } from "../enums";

export function IncomesPage() {
  const {
    handleCreateIncome,
    loading: createLoading,
    error: createError,
  } = useCreateIncome();

  const { handleUpdateIncome } = useUpdateIncome();

  const [periodType, setPeriodType] = useState<FilterPeriodType>(
    FilterPeriodType.Last30Days
  );
  const [startDate, setStartDate] = useState<string>();
  const [endDate, setEndDate] = useState<string>();
  const [reloadTrigger, setReloadTrigger] = useState(0);

  const {
    incomes,
    loading: loadingIncomes,
    error: errorIncomes,
  } = useIncomes({ periodType, startDate, endDate, reloadTrigger });

  const [modal, setModal] = useState<{
    open: boolean;
    income: Income | null;
  }>({
    open: false,
    income: null,
  });

  const openNewIncomeModal = useCallback(() => {
    setModal({ open: true, income: null });
  }, []);

  const openEditModal = useCallback((income: Income) => {
    setModal({ open: true, income });
  }, []);

  const closeModal = useCallback(() => {
    setModal({ open: false, income: null });
  }, []);

  async function handleCreate(income: IncomeInput) {
    const result = await handleCreateIncome(income);

    if (!result) {
      toast.error("Erro ao salvar receita!");
      return;
    }

    toast.success("Receita salva com sucesso!");
  }

  async function handleUpdate(income: IncomeInput) {
    if (!modal.income) return;

    await handleUpdateIncome(modal.income.id, income);
    toast.success("Receita salva com sucesso!");
  }

  async function handleSaveIncome(income: IncomeInput) {
    if (modal.income) {
      await handleUpdate(income);
    } else {
      await handleCreate(income);
    }

    closeModal();
    reloadIncomes();
  }

  const reloadIncomes = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  useEscKey(closeModal, modal.open);

  return (
    <AppLayout>
      <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
        {createLoading && (
          <p className="mb-4 text-gray-500">Salvando receita...</p>
        )}
        {createError && (
          <p className="mb-4 text-red-600">Erro: {createError}</p>
        )}

        <div className="mt-8 w-full bg-white rounded-2xl shadow-md p-6">
          <div className="flex items-center justify-center gap-3 bg-gray-200 rounded-xl shadow-sm p-4 mb-6">
            <h2 className="text-gray-900 text-3xl font-semibold select-none">
              Minhas Receitas
            </h2>
          </div>

          <div className="flex justify-between mb-6 items-center">
            <button
              onClick={openNewIncomeModal}
              className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
            >
              Adicionar Receita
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
            {loadingIncomes && (
              <p className="text-gray-600 italic">Carregando receitas...</p>
            )}
            {errorIncomes && (
              <p className="text-red-600 font-semibold">{errorIncomes}</p>
            )}
            {!loadingIncomes && !errorIncomes && (
              <IncomeTable
                incomes={incomes}
                onReload={reloadIncomes}
                onEdit={openEditModal}
              />
            )}
          </div>

          <Modal
            isOpen={modal.open}
            onClose={closeModal}
            title={modal.income ? "Editar Receita" : "Adicionar Receita"}
          >
            <IncomeForm
              onSubmit={handleSaveIncome}
              initialData={modal.income ?? undefined}
            />
          </Modal>
        </div>
      </div>
    </AppLayout>
  );
}
