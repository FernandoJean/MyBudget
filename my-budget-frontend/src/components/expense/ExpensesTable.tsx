import { ExpensesTableProps, Expense, SortByExpenses, Column } from "../../types";
import { formatDate, formatCurrency, getPaymentStatusClass } from "../../utils";
import {
  useDeleteExpense,
  usePatchExpense,
  useSortedExpenses,
} from "../../hooks";
import { Pencil, Trash2 } from "lucide-react";
import { useState } from "react";
import { PaymentStatus } from "../../enums";
import { ConfirmModal, ContextualHelp, DataTable, DropdownSelect } from "..";

export function ExpensesTable({
  expenses,
  onReload,
  onEdit,
}: Readonly<ExpensesTableProps>) {
  const { sortByExpenses, sortDirection, handleSort, sortedExpenses } =
    useSortedExpenses(expenses);

  const { handleDeleteExpense, loading: deleting } = useDeleteExpense();
  const { handlePatchExpense, loading: updatingStatus } = usePatchExpense();

  const [confirmId, setConfirmId] = useState<string | null>(null);

  function openDeleteModal(id: string) {
    setConfirmId(id);
  }

  async function confirmDelete() {
    if (!confirmId) return;
    await handleDeleteExpense(confirmId);
    setConfirmId(null);
    onReload();
  }

  function cancelDelete() {
    setConfirmId(null);
  }

  async function handleStatusChange(
    id: string,
    newStatus: PaymentStatus,
    currentStatus: PaymentStatus
  ) {
    if (newStatus === currentStatus) return;

    await handlePatchExpense(id, newStatus);
    onReload();
  }

  const columns: Column<Expense, SortByExpenses>[] = [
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
      render: (row) => (
        <div className="flex justify-between items-center">
          <span>{row.description}</span>
          {row.observation && <ContextualHelp description={row.observation} />}
        </div>
      ),
    },
    {
      label: "Valor (R$)",
      accessor: "amount",
      sortable: true,
      render: (row) => formatCurrency(row.amount),
    },
    {
      label: "Subcategoria",
      accessor: "subcategoryName",
      sortable: true,
    },
    {
      label: "Status",
      accessor: "paymentStatus",
      sortable: true,
      render: (row) => (
        <DropdownSelect
          disabled={updatingStatus}
          value={row.paymentStatus}
          onChange={(newStatus) =>
            handleStatusChange(row.id, newStatus, row.paymentStatus)
          }
          options={[
            { value: PaymentStatus.Unpaid, label: "Não pago" },
            { value: PaymentStatus.Paid, label: "Pago" },
          ]}
          className={getPaymentStatusClass(row.paymentStatus)}
        />
      ),
    },
    {
      label: "Ações",
      accessor: "actions",
      render: (row) => (
        <div className="flex items-center gap-2">
          <button
            onClick={() => onEdit(row)}
            className="text-gray-400 hover:text-yellow-500 transition-colors duration-150 cursor-pointer"
            title="Editar"
          >
            <Pencil size={18} />
          </button>
          <button
            onClick={() => openDeleteModal(row.id)}
            disabled={deleting}
            className="text-gray-400 hover:text-red-500 transition-colors duration-150 cursor-pointer"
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
      <DataTable
        data={sortedExpenses}
        columns={columns}
        sortBy={sortByExpenses ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma despesa encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Confirmar exclusão"
        message="Tem certeza que deseja excluir esta despesa? Esta ação não poderá ser desfeita."
        onConfirm={confirmDelete}
        onCancel={cancelDelete}
        loading={deleting}
        confirmText="Excluir"
        cancelText="Cancelar"
      />
    </>
  );
}
