import { useState, useEffect } from "react";
import { IncomeForm } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { useCreateIncome } from "../hooks";
import toast from "react-hot-toast";
import { Income, IncomeInput } from "../types";
import { IncomeTable } from "../components/income/IncomeTable";
import { FilterPeriodType } from "../enums";
import { useIncomes } from "../hooks/income/useGetIncomes";
import { IncomeFilter } from "../components/income/IncomeFilter";
import { useUpdateIncome } from "../hooks/income/useUpdateIncome";

export function IncomesPage() {
  const {
    handleCreateIncome,
    loading: createLoading,
    error: createError,
  } = useCreateIncome();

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

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingIncome, setEditingIncome] = useState<Income | null>(null);
  const { handleUpdateIncome } = useUpdateIncome();

  function openEditModal(income: Income) {
    setEditingIncome(income);
    setIsModalOpen(true);
  }

  async function handleSaveIncome(income: IncomeInput) {
    if (editingIncome) {
      await handleUpdateIncome(editingIncome.id, income);
      toast.success("Receita atualizada com sucesso!");
    } else {
      const result = await handleCreateIncome(income);

      if (!result) {
        toast.error("Erro ao salvar receita!");
        return;
      }
      toast.success("Receita salva com sucesso!");
    }

    setIsModalOpen(false);
    setEditingIncome(null);
    reloadIncomes();
  }

  function reloadIncomes() {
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
              onClick={() => setIsModalOpen(true)}
              className="bg-gray-800 text-white px-4 py-2 rounded hover:bg-gray-700 transition"
            >
              Adicionar Receita
            </button>

            <div className="flex justify-end mb-6">
              <IncomeFilter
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
                  Adicionar Receita
                </h3>

                <IncomeForm
                  onSubmit={handleSaveIncome}
                  initialData={editingIncome ?? undefined}
                />
              </div>
            </div>
          )}
        </div>
      </div>
    </AppLayout>
  );
}
