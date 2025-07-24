import { useState } from "react";
import { IncomeTableProps, SortByIncomes } from "../../types";
import { formatCurrency, formatDate } from "../../utils";
import { Pencil, Trash2 } from "lucide-react";
import { ConfirmModal } from "../ui/ConfirmModal";
import { useSortedIncomes } from "../../hooks/income/useSortedIncomes";
import { useDeleteIncome } from "../../hooks/income/useDeleteIncome";

export function IncomeTable({
  incomes,
  onEdit,
  onReload,
}: Readonly<IncomeTableProps>) {
  const { SortByIncomes, sortDirection, handleSort, sortedIncomes } =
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

  function renderSortIcon(column: SortByIncomes) {
    const isActive = SortByIncomes === column;

    return (
      <span className="flex flex-col text-xs leading-none">
        <span
          className={
            isActive && sortDirection === "asc" ? "text-white" : "text-gray-400"
          }
        >
          ▲
        </span>
        <span
          className={
            isActive && sortDirection === "desc"
              ? "text-white"
              : "text-gray-400"
          }
        >
          ▼
        </span>
      </span>
    );
  }

  if (incomes.length === 0) {
    return <p className="text-gray-500 italic">Nenhuma receita encontrada.</p>;
  }

  return (
    <>
      <table className="min-w-full border-collapse border border-gray-300">
        <thead className="bg-gray-800">
          <tr>
            {[
              { label: "Data", column: "date" },
              { label: "Descrição", column: "description" },
              { label: "Valor (R$)", column: "amount" },
              { label: "Ações", column: "actions" },
            ].map(({ label, column }) => (
              <th
                key={column}
                className="border border-gray-300 px-4 py-2 text-left text-white cursor-pointer select-none"
                onClick={() =>
                  column !== "actions" && handleSort(column as SortByIncomes)
                }
              >
                <div className="flex justify-between items-center">
                  <span>{label}</span>
                  {column !== "actions" &&
                    renderSortIcon(column as SortByIncomes)}
                </div>
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {sortedIncomes.map(({ id, description, amount, date }) => (
            <tr key={id} className="hover:bg-gray-100 group">
              <td className="border border-gray-300 px-4 py-2">
                {formatDate(date)}
              </td>
              <td className="border border-gray-300 px-4 py-2">
                {description}
              </td>
              <td className="border border-gray-300 px-4 py-2">
                {formatCurrency(amount)}
              </td>
              <td className="border border-gray-300 px-4 py-2">
                <div className="flex gap-2">
                  {onEdit && (
                    <button
                      onClick={() => onEdit({ id, description, amount, date })}
                      className="text-gray-400 hover:text-yellow-500 transition-colors"
                      title="Editar"
                    >
                      <Pencil size={18} />
                    </button>
                  )}
                  <button
                    onClick={() => openDeleteModal(id)}
                    disabled={deleting}
                    className="text-gray-400 hover:text-red-500 transition-colors"
                    title="Excluir"
                  >
                    <Trash2 size={18} />
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <ConfirmModal
        isOpen={!!confirmId}
        title="Confirmar exclusão"
        message="Tem certeza que deseja excluir esta receita? Esta ação não poderá ser desfeita."
        onConfirm={confirmDelete}
        onCancel={cancelDelete}
        //loading={deleting}
        confirmText="Excluir"
        cancelText="Cancelar"
      />
    </>
  );
}
