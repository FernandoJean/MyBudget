import { useState, useMemo, useCallback } from "react";
import {
  ExpensesTableProps,
  Expense,
  SortByExpenses,
  Column,
} from "../../types";
import { formatDate, formatCurrency, getPaymentStatusClass } from "../../utils";
import {
  useDeleteExpense,
  useDueDateHelpers,
  usePatchExpense,
  useSortedExpenses,
} from "../../hooks";
import { Pencil, Trash2 } from "lucide-react";
import { PaymentStatus } from "../../enums";
import {
  Chip,
  ConfirmModal,
  ContextualHelp,
  DataTable,
  DropdownSelect,
} from "..";

export function ExpensesTable({
  expenses,
  onReload,
  onEdit,
}: Readonly<ExpensesTableProps>) {
  const { sortByExpenses, sortDirection, handleSort, sortedExpenses } =
    useSortedExpenses(expenses);

  const { deleteExpense, isLoading: deleting } = useDeleteExpense();
  const { patchExpense, isLoading: updatingStatus } = usePatchExpense();

  const [confirmId, setConfirmId] = useState<string | null>(null);

  const openDeleteModal = useCallback((id: string) => {
    setConfirmId(id);
  }, []);

  async function confirmDelete() {
    if (!confirmId) return;
    await deleteExpense(confirmId);
    setConfirmId(null);
    onReload();
  }

  function cancelDelete() {
    setConfirmId(null);
  }

  const handleStatusChange = useCallback(
    async (
      id: string,
      newStatus: PaymentStatus,
      currentStatus: PaymentStatus,
    ) => {
      if (newStatus === currentStatus) return;

      await patchExpense(id, newStatus);
      onReload();
    },
    [patchExpense, onReload],
  );

  const { getTooltip, getColorClass } = useDueDateHelpers();

  const columns: Column<Expense, SortByExpenses>[] = useMemo(
    () => [
      {
        label: "Data",
        accessor: "transactionDate",
        sortable: true,
        render: (row) => formatDate(row.transactionDate),
      },
      {
        label: "Vencimento",
        accessor: "dueDate",
        sortable: true,
        render: (row) => {
          if (!row.dueDate) {
            return (
              <span className="block text-center w-full text-gray-400">–</span>
            );
          }

          const colorClass = getColorClass(row.dueDate, row.paymentStatus);
          const tooltip = getTooltip(row.dueDate, row.paymentStatus);

          return (
            <Chip
              label={formatDate(row.dueDate)}
              tooltip={tooltip}
              className={colorClass}
            />
          );
        },
      },
      {
        label: "Descrição",
        accessor: "description",
        sortable: true,
        render: (row) => (
          <div className="flex justify-between items-center gap-2">
            <span className="truncate">{row.description}</span>
            {row.observation && (
              <ContextualHelp description={row.observation} />
            )}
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
    [
      updatingStatus,
      deleting,
      onEdit,
      getColorClass,
      getTooltip,
      handleStatusChange,
      openDeleteModal,
    ],
  );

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
        confirmText="Excluir"
        cancelText="Cancelar"
      />
    </>
  );
}
