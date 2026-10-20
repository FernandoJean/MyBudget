import { useMemo, useState, useEffect } from "react";
import { RefreshCw, Calendar, Pencil, Trash2 } from "lucide-react";
import toast from "react-hot-toast";

import { formatCurrency } from "../../utils";
import { AmountType } from "../../enums";
import { RecurringExpense, Subcategory, Column } from "../../types";
import { useDeleteRecurringExpense } from "../../hooks";
import { Chip, ConfirmModal, ContextualHelp, DataTable } from "..";

interface RecurringExpensesTableProps {
  recurringExpenses: RecurringExpense[];
  subcategories: Subcategory[];
  onMaterialize: () => void;
  onReload: () => void;
  isMaterializing?: boolean;
  onEdit?: (item: RecurringExpense) => void;
}

export function RecurringExpensesTable({
  recurringExpenses,
  subcategories,
  onMaterialize,
  onReload,
  isMaterializing = false,
  onEdit,
}: Readonly<RecurringExpensesTableProps>) {
  const [confirmId, setConfirmId] = useState<string | null>(null);

  const {
    deleteRecurringExpense,
    isLoading: deleting,
    error: deleteError,
  } = useDeleteRecurringExpense();

  useEffect(() => {
    if (deleteError) toast.error(deleteError);
  }, [deleteError]);

  async function confirmDelete() {
    if (!confirmId) return;

    const success = await deleteRecurringExpense(confirmId);

    if (success) {
      toast.success("Conta fixa excluída com sucesso!");
      onReload();
    }

    setConfirmId(null);
  }

  const subcategoryMap = useMemo(() => {
    return new Map(subcategories.map((s) => [s.id, s.name]));
  }, [subcategories]);

  const columns = useMemo<
    (Column<RecurringExpense, keyof RecurringExpense> & { width?: string })[]
  >(
    () => [
      {
        label: "Título",
        accessor: "title",
        width: "25%",
        render: (row) => (
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-indigo-50 text-indigo-600 flex items-center justify-center shrink-0">
              <RefreshCw size={16} />
            </div>
            <div className="flex items-center gap-2 min-w-0">
              <span className="font-semibold text-gray-900 text-sm truncate">
                {row.title}
              </span>
              {row.observation && (
                <ContextualHelp description={row.observation} />
              )}
            </div>
          </div>
        ),
      },
      {
        label: "Valor Base",
        accessor: "baseAmount",
        width: "15%",
        render: (row) => (
          <div className="flex flex-col">
            <span className="font-semibold text-rose-600 text-sm">
              {formatCurrency(row.baseAmount)}
            </span>
            <span className="text-xs text-gray-400">
              {row.amountType === AmountType.Fixed ? "Fixo" : "Variável"}
            </span>
          </div>
        ),
      },
      {
        label: "Dia de Vencimento",
        accessor: "dueDay",
        width: "15%",
        render: (row) => (
          <div className="flex items-center gap-1.5 text-gray-700 text-sm font-medium">
            <Calendar size={15} className="text-gray-400" />
            <span>Dia {row.dueDay}</span>
          </div>
        ),
      },
      {
        label: "Subcategoria",
        accessor: "subCategoryId",
        width: "20%",
        render: (row) => (
          <span className="text-gray-600 text-sm">
            {subcategoryMap.get(row.subCategoryId) ?? "–"}
          </span>
        ),
      },
      {
        label: "Status",
        accessor: "isActive",
        width: "12%",
        render: (row) => (
          <Chip
            label={row.isActive ? "Ativa" : "Inativa"}
            className={
              row.isActive
                ? "bg-emerald-50 text-emerald-700 border-emerald-200"
                : "bg-gray-100 text-gray-600 border-gray-200"
            }
          />
        ),
      },
      {
        label: "Ações",
        accessor: "id",
        width: "13%",
        render: (row) => (
          <div className="flex items-center justify-end gap-1">
            {onEdit && (
              <button
                type="button"
                onClick={() => onEdit(row)}
                className="p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
                title="Editar"
              >
                <Pencil size={17} />
              </button>
            )}
            <button
              type="button"
              onClick={() => setConfirmId(row.id)}
              className="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
              title="Excluir"
            >
              <Trash2 size={17} />
            </button>
          </div>
        ),
      },
    ],
    [subcategoryMap, onEdit],
  );

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center bg-white p-4 rounded-xl border border-gray-100 shadow-sm gap-3">
        <div>
          <h3 className="text-sm font-semibold text-gray-900">
            Regras Automáticas
          </h3>
          <p className="text-xs text-gray-500">
            Gere as despesas na tabela principal para o mês atual com um clique.
          </p>
        </div>
        <button
          type="button"
          onClick={onMaterialize}
          disabled={isMaterializing}
          className="flex items-center gap-2 px-4 py-2 text-xs font-semibold bg-indigo-50 text-indigo-700 border border-indigo-100 rounded-lg hover:bg-indigo-100 transition-all disabled:opacity-60"
        >
          <RefreshCw
            size={14}
            className={isMaterializing ? "animate-spin" : ""}
          />
          {isMaterializing ? "Gerando..." : "Gerar Despesas do Mês"}
        </button>
      </div>

      <DataTable<RecurringExpense, keyof RecurringExpense>
        data={recurringExpenses}
        columns={columns}
        emptyMessage="Nenhuma conta fixa cadastrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir conta fixa"
        message="Esta ação excluirá apenas a regra recorrente. Todas as despesas já geradas anteriormente serão mantidas. Deseja continuar?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Regra"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={deleting}
      />
    </div>
  );
}
