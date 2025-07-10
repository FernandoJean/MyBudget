import { useState, useEffect } from "react";
import { IncomeForm } from "../components";
import { AppLayout } from "../components/layout/AppLayout";
import { useCreateIncome } from "../hooks";
import toast from "react-hot-toast";
import { Income } from "../types";
import { IncomeTable } from "../components/income/IncomeTable";

export function IncomesPage() {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [incomes, setIncomes] = useState<Income[]>([]);
  const [editingIncome, setEditingIncome] = useState<Income | null>(null);
  const {
    handleCreateIncome,
    loading: creating,
    error: createError,
  } = useCreateIncome();

  async function handleSaveIncome(data: {
    description: string;
    amount: number;
    date: string;
  }) {
    const success = await handleCreateIncome(data);
    if (success) {
      toast.success("Receita salva com sucesso!");
      setIsModalOpen(false);

      setIncomes((prev) => [
        ...prev,
        {
          id: Math.random().toString(36).substring(2, 9),
          ...data,
        },
      ]);
    } else {
      toast.error("Erro ao salvar receita.");
    }
  }

  useEffect(() => {
    function handleEsc(e: KeyboardEvent) {
      if (e.key === "Escape") setIsModalOpen(false);
    }
    if (isModalOpen) document.addEventListener("keydown", handleEsc);
    return () => document.removeEventListener("keydown", handleEsc);
  }, [isModalOpen]);

  return (
    <AppLayout>
      <div className="min-h-screen flex flex-col items-center p-8 max-w-5xl mx-auto">
        {creating && <p className="mb-4 text-gray-500">Salvando receita...</p>}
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
          </div>

          <div className="mt-6 overflow-visible">
            <IncomeTable incomes={incomes} />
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
