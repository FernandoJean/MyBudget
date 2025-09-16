import { useState } from "react";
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

  const { handleDeleteIncome, loading: deleting } = useDeleteIncome();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  function openDeleteModal(id: string) {
    setConfirmId(id);
  }

  function cancelDelete() {
    setConfirmId(null);
  }

  async function confirmDelete() {
    if (!confirmId) return;

    await handleDeleteIncome(confirmId);
    setConfirmId(null);
    onReload?.();
  }

  const columns: Column<Income, SortByIncomes>[] = [
    {
      label: "Data",
      accessor: "date",
      sortable: true,
      render: (row) => formatDate(row.date),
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
        <div className="flex gap-2">
          <button
            onClick={() => onEdit(row)}
            className="text-gray-400 hover:text-yellow-500"
            title="Editar"
          >
            <Pencil size={18} />
          </button>
          <button
            onClick={() => openDeleteModal(row.id)}
            disabled={deleting}
            className="text-gray-400 hover:text-red-500"
            title="Excluir"
          >
            <Trash2 size={18} />
          </button>
        </div>
      ),
    },
  ];

  return (
    <>
      <DataTable<Income, SortByIncomes>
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
        loading={deleting}
      />
    </>
  );
}
