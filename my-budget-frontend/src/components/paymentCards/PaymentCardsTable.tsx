import { useState, useMemo, useEffect } from "react";
import {
  PaymentCardsTableProps,
  PaymentCard,
  SortByPaymentCards,
  Column,
} from "../../types";
import { useDeletePaymentCard, useSortedPaymentCards } from "../../hooks";
import { Pencil, Trash2, CreditCard } from "lucide-react";
import toast from "react-hot-toast";
import { ConfirmModal, DataTable, Chip } from "..";

export function PaymentCardsTable({
  paymentCards,
  onReload,
  onEdit,
}: Readonly<PaymentCardsTableProps>) {
  const { sortByPaymentCards, sortDirection, handleSort, sortedPaymentCards } =
    useSortedPaymentCards(paymentCards);

  const {
    deletePaymentCard,
    isLoading: deleting,
    error,
  } = useDeletePaymentCard();

  const [confirmId, setConfirmId] = useState<string | null>(null);

  useEffect(() => {
    if (error) toast.error(error);
  }, [error]);

  async function confirmDelete() {
    if (!confirmId) return;

    const success = await deletePaymentCard(confirmId);

    if (success) {
      toast.success("Cartão excluído com sucesso!");
      onReload();
    }

    setConfirmId(null);
  }

  const columns = useMemo<
    (Column<PaymentCard, SortByPaymentCards> & { width?: string })[]
  >(
    () => [
      {
        label: "Nome do Cartão",
        accessor: "name",
        sortable: true,
        width: "45%",
        render: (row) => (
          <div className="flex items-center gap-3">
            <div
              className="w-9 h-9 rounded-xl flex items-center justify-center shrink-0 shadow-sm border border-black/5 text-white"
              style={{ backgroundColor: row.color }}
              title={`Cor: ${row.color}`}
            >
              <CreditCard size={18} />
            </div>
            <div className="flex items-center gap-2 min-w-0">
              <span className="font-semibold text-gray-900 text-sm truncate">
                {row.name}
              </span>
            </div>
          </div>
        ),
      },
      {
        label: "Cor (Hex)",
        accessor: "color",
        sortable: true,
        width: "20%",
        render: (row) => (
          <div className="flex items-center gap-2">
            <span
              className="w-3.5 h-3.5 rounded-full border border-gray-200 inline-block shrink-0"
              style={{ backgroundColor: row.color }}
            />
            <span className="text-gray-600 text-sm font-mono uppercase">
              {row.color}
            </span>
          </div>
        ),
      },
      {
        label: "Status",
        accessor: "isActive",
        sortable: true,
        width: "20%",
        render: (row) => (
          <Chip
            label={row.isActive ? "Ativo" : "Inativo"}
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
        width: "15%",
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
    [onEdit],
  );

  return (
    <div className="space-y-6">
      <DataTable<PaymentCard, SortByPaymentCards>
        data={sortedPaymentCards}
        columns={columns}
        sortBy={sortByPaymentCards ?? undefined}
        sortDirection={sortDirection}
        onSort={handleSort}
        emptyMessage="Nenhum cartão cadastrado."
      />

      <ConfirmModal
        isOpen={!!confirmId}
        title="Excluir cartão"
        message="Esta ação é irreversível. Tem certeza de que deseja excluir este cartão de pagamento?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Cartão"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={deleting}
      />
    </div>
  );
}
