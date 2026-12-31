import { useState, useMemo, useCallback, useEffect } from "react";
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
  usePaymentCards,
} from "../../hooks";
import { Pencil, Trash2, TrendingDown } from "lucide-react";
import { PaymentStatus } from "../../enums";
import toast from "react-hot-toast";
import {
  Chip,
  ConfirmModal,
  ContextualHelp,
  DataTable,
  DropdownSelect,
} from "..";

const PaymentMethodLabels: Record<string, string> = {
  Pix: "Pix",
  CreditCard: "Cartão Crédito",
  DebitCard: "Cartão Débito",
  Cash: "Dinheiro",
  BankTransfer: "Transferência",
  BankSlip: "Carnê",
  Financing: "Financiamento",
};

export function ExpensesTable({
  expenses,
  onReload,
  onEdit,
}: Readonly<ExpensesTableProps>) {
  const { sortByExpenses, sortDirection, handleSort, sortedExpenses } =
    useSortedExpenses(expenses);

  const {
    deleteExpense,
    isLoading: deleting,
    error: deleteError,
  } = useDeleteExpense();
  const {
    patchExpense,
    isLoading: updatingStatus,
    error: patchError,
  } = usePatchExpense();
  const { paymentCards } = usePaymentCards();

  const [confirmId, setConfirmId] = useState<string | null>(null);

  useEffect(() => {
    if (deleteError) toast.error(deleteError);
  }, [deleteError]);

  useEffect(() => {
    if (patchError) toast.error(patchError);
  }, [patchError]);

  async function confirmDelete() {
    if (!confirmId) return;

    const success = await deleteExpense(confirmId);

    if (success) {
      toast.success("Despesa excluída com sucesso!");
      onReload();
    }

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

  const cardsMap = useMemo(() => {
    const map = new Map<string, { name: string; color: string }>();
    paymentCards.forEach((card) => {
      map.set(card.id, { name: card.name, color: card.color || "#8A05BE" });
    });
    return map;
  }, [paymentCards]);

  const { getTooltip, getColorClass } = useDueDateHelpers();

  const columns = useMemo<
    (Column<Expense, SortByExpenses> & { width?: string })[]
  >(
    () => [
      {
        label: "Descrição",
        accessor: "description",
        sortable: true,
        width: "19%",
        render: (row) => (
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-rose-50 text-rose-600 flex items-center justify-center shrink-0">
              <TrendingDown size={16} />
            </div>
            <div className="flex items-center gap-2 min-w-0">
              <span className="font-semibold text-gray-900 text-sm truncate">
                {row.description}
              </span>
              {row.observation && (
                <ContextualHelp description={row.observation} />
              )}
            </div>
          </div>
        ),
      },
      {
        label: "Valor",
        accessor: "amount",
        sortable: true,
        width: "10%",
        render: (row) => (
          <span className="font-semibold text-rose-600 text-sm">
            {formatCurrency(row.amount)}
          </span>
        ),
      },
      {
        label: "Subcategoria",
        accessor: "subcategoryName",
        sortable: true,
        width: "12%",
      },
      {
        label: "Pagamento",
        accessor: "paymentMethod",
        sortable: true,
        width: "14%",
        render: (row) => {
          const paymentLabel =
            PaymentMethodLabels[row.paymentMethod] || row.paymentMethod;

          const cardInfo = row.paymentCardId
            ? cardsMap.get(row.paymentCardId)
            : null;

          return (
            <div className="flex items-center gap-2">
              <span className="text-gray-600 text-sm font-medium">
                {paymentLabel}
              </span>
              {cardInfo && (
                <ContextualHelp
                  description={`Cartão: ${cardInfo.name}`}
                  color={cardInfo.color}
                />
              )}
            </div>
          );
        },
      },
      {
        label: "Data",
        accessor: "transactionDate",
        sortable: true,
        width: "10%",
        render: (row) => (
          <span className="text-gray-600 text-sm">
            {formatDate(row.transactionDate)}
          </span>
        ),
      },
      {
        label: "Vencimento",
        accessor: "dueDate",
        sortable: true,
        width: "11%",
        render: (row) => {
          if (!row.dueDate) {
            return <span className="text-gray-400 text-sm">–</span>;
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
        label: "Status",
        accessor: "paymentStatus",
        sortable: true,
        width: "14%",
        render: (row) => (
          <div className="whitespace-nowrap">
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
          </div>
        ),
      },
      {
        label: "Ações",
        accessor: "id",
        width: "8%",
        render: (row) => (
          <div className="flex items-center justify-end gap-1">
            <button
              type="button"
              onClick={() => onEdit(row)}
              className="p-2 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors"
              title="Editar"
            >
              <Pencil size={17} />
            </button>
            {!row.installmentPurchaseId && (
              <button
                type="button"
                onClick={() => setConfirmId(row.id)}
                className="p-2 text-gray-400 hover:text-red-600 hover:bg-red-50 rounded-lg transition-colors"
                title="Excluir"
              >
                <Trash2 size={17} />
              </button>
            )}
          </div>
        ),
      },
    ],
    [
      updatingStatus,
      onEdit,
      getColorClass,
      getTooltip,
      handleStatusChange,
      cardsMap,
    ],
  );

  return (
    <div className="space-y-6">
      <DataTable<Expense, SortByExpenses>
        data={sortedExpenses}
        columns={columns}
        sortBy={sortByExpenses ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhuma despesa encontrada."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir despesa"
        message="Esta ação é irreversível. Tem certeza de que deseja excluir esta despesa?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Despesa"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={deleting}
      />
    </div>
  );
}
