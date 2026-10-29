import { useState, useEffect, useCallback } from "react";
import toast from "react-hot-toast";
import { Plus } from "lucide-react";

import { AppLayout } from "../components/layout/AppLayout";
import {
  Button,
  Modal,
  RecurringExpenseForm,
  RecurringExpensesTable,
} from "../components";

import {
  useSubcategories,
  useGetRecurringExpenses,
  useCreateRecurringExpense,
  useUpdateRecurringExpense,
  useMaterializeRecurringExpenses,
} from "../hooks";

import { CreateRecurringExpenseDto, RecurringExpense } from "../types";

export function RecurringExpensesPage() {
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<RecurringExpense | null>(null);

  const { subcategories } = useSubcategories({ reloadTrigger });
  const { recurringExpenses, error } = useGetRecurringExpenses({
    reloadTrigger,
  });
  const {
    createRecurringExpense,
    isLoading: isSaving,
    error: createError,
  } = useCreateRecurringExpense();

  const {
    updateRecurringExpense,
    isLoading: isUpdating,
    error: updateError,
  } = useUpdateRecurringExpense();

  const {
    materializeForMonth,
    isLoading: isMaterializing,
    error: materializeError,
  } = useMaterializeRecurringExpenses();

  useEffect(() => {
    if (error) toast.error(error);
    if (createError) toast.error(createError);
    if (updateError) toast.error(updateError);
    if (materializeError) toast.error(materializeError);
  }, [error, createError, updateError, materializeError]);

  const handleReload = useCallback(() => {
    setReloadTrigger((prev) => prev + 1);
  }, []);

  function handleOpenCreateModal() {
    setEditingItem(null);
    setIsModalOpen(true);
  }

  function handleOpenEditModal(item: RecurringExpense) {
    setEditingItem(item);
    setIsModalOpen(true);
  }

  function handleCloseModal() {
    setIsModalOpen(false);
    setEditingItem(null);
  }

  async function handleSubmitForm(
    data: CreateRecurringExpenseDto & { isActive?: boolean },
  ) {
    if (editingItem) {
      const success = await updateRecurringExpense(editingItem.id, data);
      if (success) {
        toast.success("Conta fixa atualizada com sucesso!");
        handleCloseModal();
        handleReload();
      }
    } else {
      const createdId = await createRecurringExpense(data);
      if (createdId) {
        toast.success("Conta fixa cadastrada com sucesso!");
        handleCloseModal();
        handleReload();
      }
    }
  }

  async function handleMaterialize() {
    const today = new Date();
    const currentYear = today.getFullYear();
    const currentMonth = today.getMonth() + 1;

    const success = await materializeForMonth(currentYear, currentMonth);

    if (success) {
      toast.success("Despesas do mês geradas com sucesso!");
      handleReload();
    }
  }

  return (
    <AppLayout>
      <div className="max-w-6xl mx-auto px-4 py-8 sm:px-6 lg:px-8">
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-2xl font-bold text-gray-900 tracking-tight sm:text-3xl">
              Contas Fixas
            </h1>
            <p className="text-sm text-gray-500 mt-1">
              Gerencie suas despesas recorrentes e regras mensais automatizadas.
            </p>
          </div>

          <Button
            type="button"
            variant="primary"
            onClick={handleOpenCreateModal}
            className="flex items-center justify-center gap-2 font-medium"
          >
            <Plus size={18} />
            <span>Nova Conta Fixa</span>
          </Button>
        </div>

        <RecurringExpensesTable
          recurringExpenses={recurringExpenses}
          subcategories={subcategories}
          isMaterializing={isMaterializing}
          onMaterialize={handleMaterialize}
          onReload={handleReload}
          onEdit={handleOpenEditModal}
        />

        <Modal
          isOpen={isModalOpen}
          onClose={handleCloseModal}
          title={editingItem ? "Editar Conta Fixa" : "Nova Conta Fixa"}
        >
          <RecurringExpenseForm
            initialData={editingItem}
            subcategories={subcategories}
            onSubmit={handleSubmitForm}
            isLoading={isSaving || isUpdating}
          />
        </Modal>
      </div>
    </AppLayout>
  );
}
