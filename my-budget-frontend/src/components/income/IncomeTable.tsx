import { useEffect, useState, useMemo } from "react";
import { IncomeTableProps, Income, SortByIncomes, Column } from "../../types";
import { formatCurrency, formatDate } from "../../utils";
import { Pencil, Trash2, TrendingUp } from "lucide-react";
import { ConfirmModal, DataTable } from "..";
import { useDeleteIncome, useSortedIncomes } from "../../hooks";
import toast from "react-hot-toast";

export function IncomeTable({
  incomes,
  onEdit,
  onReload,
}: Readonly<IncomeTableProps>) {
  const { sortByIncomes, sortDirection, handleSort, sortedIncomes } =
    useSortedIncomes(incomes);

  const { deleteIncome, isLoading: deleting, error } = useDeleteIncome();
  const [confirmId, setConfirmId] = useState<string | null>(null);

  useEffect(() => {
    if (error) toast.error(error);
  }, [error]);

  async function confirmDelete() {
    if (!confirmId) return;

    const success = await deleteIncome(confirmId);

    if (success) {
      toast.success("Receita excluída com sucesso!");
      onReload?.();
    }

    setConfirmId(null);
  }

  const columns = useMemo<
    (Column<Income, SortByIncomes> & { width?: string })[]
  >(
    () => [
      {
        label: "Descrição",
        accessor: "description",
        sortable: true,
        width: "40%",
        render: (row) => (
          <div className="flex items-center gap-3">
            <div className="w-8 h-8 rounded-lg bg-emerald-50 text-emerald-600 flex items-center justify-center shrink-0">
              <TrendingUp size={16} />
            </div>
            <span className="font-semibold text-gray-900 text-sm truncate">
              {row.description}
            </span>
          </div>
        ),
      },
      {
        label: "Valor",
        accessor: "amount",
        sortable: true,
        width: "20%",
        render: (row) => (
          <span className="font-semibold text-emerald-600 text-sm">
            {formatCurrency(row.amount)}
          </span>
        ),
      },
      {
        label: "Data",
        accessor: "transactionDate",
        sortable: true,
        width: "20%",
        render: (row) => (
          <span className="text-gray-600 text-sm">
            {formatDate(row.transactionDate)}
          </span>
        ),
      },
      {
        label: "Ações",
        accessor: "id",
        width: "20%",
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
        title="Excluir receita"
        message="Esta ação é irreversível. Tem certeza de que deseja excluir esta receita?"
        onConfirm={confirmDelete}
        onCancel={() => setConfirmId(null)}
        confirmText="Excluir Receita"
        cancelText="Cancelar"
        confirmVariant="danger"
        isLoading={deleting}
      />
    </div>
  );
}
