import { useState, useMemo, useCallback } from "react";
import { IncomeTableProps, Income, SortByIncomes, Column } from "../../types";
import { formatCurrency, formatDate } from "../../utils";
import { Pencil, Trash2 } from "lucide-react";
import { ConfirmModal, DataTable } from "..";
import { useDeleteIncome, useSortedIncomes } from "../../hooks";

export function IncomeTable({
  incomes,
  onEdit,
  onReload,
}: Readonly<IncomeTableProps>) {
  const { sortByIncomes, sortDirection, handleSort, sortedIncomes } =
    useSortedIncomes(incomes);

  const { deleteIncome, isLoading: deleting } = useDeleteIncome();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  const openDeleteModal = useCallback((id: string) => {
    setConfirmId(id);
  }, []);

  const cancelDelete = useCallback(() => {
    setConfirmId(null);
  }, []);

  const confirmDelete = useCallback(async () => {
    if (!confirmId) return;

    await deleteIncome(confirmId);
    setConfirmId(null);
    onReload?.();
  }, [confirmId, deleteIncome, onReload]);

  const columns: Column<Income, SortByIncomes>[] = useMemo(
    () => [
      {
        label: "Data",
        accessor: "transactionDate",
        sortable: true,
        render: (row) => formatDate(row.transactionDate),
      },
      {
        label: "Descrição",
        accessor: "description",
        sortable: true,
      },
      {
        label: "Valor (R$)",
        accessor: "amount",
        sortable: true,
        render: (row) => formatCurrency(row.amount),
      },
      {
        label: "Ações",
        accessor: "actions",
        render: (row) => (
          <div className="flex items-center gap-2">
            <button
              type="button"
              onClick={() => onEdit(row)}
              className="text-gray-400 hover:text-yellow-500 transition-colors duration-150 cursor-pointer"
              title="Editar"
            >
              <Pencil size={18} />
            </button>
            <button
              type="button"
              onClick={() => openDeleteModal(row.id)}
              disabled={deleting}
              className="text-gray-400 hover:text-red-500 transition-colors duration-150 cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed"
              title="Excluir"
            >
              <Trash2 size={18} />
            </button>
          </div>
        ),
      },
    ],
    [deleting, onEdit, openDeleteModal],
  );

  return (
    <>
      <DataTable
        data={sortedIncomes}
        columns={columns}
        sortBy={sortByIncomes ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma receita encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Confirmar exclusão"
        message="Tem certeza que deseja excluir esta receita? Esta ação não poderá ser desfeita."
        onConfirm={confirmDelete}
        onCancel={cancelDelete}
        confirmText="Excluir"
        cancelText="Cancelar"
        isLoading={deleting}
      />
    </>
  );
}
