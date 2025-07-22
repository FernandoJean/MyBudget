import { ExpensesTableProps, SortByExpenses } from "../../types";
import { formatDate, formatCurrency, getPaymentStatusClass } from "../../utils";
import { useSortedExpenses } from "../../hooks";
import { ContextualHelp } from "../ui/ContextualHelp";
import { Pencil, Trash2 } from "lucide-react";
import { useDeleteExpense } from "../../hooks/expense/useDeleteExpense";
import { ConfirmModal } from "../ui/ConfirmModal";
import { useState } from "react";
import { PaymentStatus } from "../../enums";
import { DropdownSelect } from "../ui/DropdownSelect";
import { usePatchExpense } from "../../hooks/expense/usePatchExpense";

export function ExpensesTable({
  expenses,
  onReload,
  onEdit,
}: Readonly<ExpensesTableProps>) {
  const { SortByExpenses, sortDirection, handleSort, sortedExpenses } =
    useSortedExpenses(expenses);
  const { handleDeleteExpense, loading: deleting } = useDeleteExpense();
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

  function renderSortIcon(column: SortByExpenses) {
    const isActive = SortByExpenses === column;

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

  const { handlePatchExpense, loading: updatingStatus } = usePatchExpense();

  if (expenses.length === 0) {
    return <p className="text-gray-500 italic">Nenhuma despesa encontrada.</p>;
  }

  async function handleStatusChange(
    id: string,
    newStatus: PaymentStatus,
    currentStatus: PaymentStatus
  ) {
    if (newStatus === currentStatus) {
      return;
    }

    await handlePatchExpense(id, newStatus);
    onReload();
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
              { label: "Subcategoria", column: "subCategoryName" },
              { label: "Status", column: "paymentStatus" },
              { label: "Ações", column: "actions" },
            ].map(({ label, column }) => (
              <th
                key={column}
                className="border border-gray-300 px-4 py-2 text-left text-white cursor-pointer select-none"
                onClick={() => handleSort(column as SortByExpenses)}
              >
                <div className="flex justify-between items-center">
                  <span>{label}</span>
                  {column !== "actions" &&
                    renderSortIcon(column as SortByExpenses)}
                </div>
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {sortedExpenses.map(
            ({
              id,
              date,
              description,
              amount,
              paymentStatus,
              subCategoryName,
              subCategoryId,
              observation,
            }) => (
              <tr key={id} className="hover:bg-gray-100 group">
                <td className="border border-gray-300 px-4 py-2">
                  {formatDate(date)}
                </td>
                <td className="border border-gray-300 px-4 py-2">
                  <div className="flex justify-between items-center">
                    <span>{description}</span>
                    {observation && (
                      <ContextualHelp description={observation} />
                    )}
                  </div>
                </td>
                <td className="border border-gray-300 px-4 py-2">
                  {formatCurrency(amount)}
                </td>
                <td className="border border-gray-300 px-4 py-2">
                  {subCategoryName}
                </td>
                <td className="border border-gray-300 px-0 py-0">
                  <DropdownSelect
                    disabled={updatingStatus}
                    value={paymentStatus}
                    onChange={(newStatus) =>
                      handleStatusChange(id, newStatus, paymentStatus)
                    }
                    options={[
                      { value: PaymentStatus.Unpaid, label: "Não pago" },
                      { value: PaymentStatus.Paid, label: "Pago" },
                    ]}
                    className={getPaymentStatusClass(paymentStatus)}
                  />
                </td>

                <td className="border border-gray-300 px-4 py-2">
                  <div className="flex items-center gap-2">
                    <button
                      onClick={() =>
                        onEdit({
                          id,
                          date,
                          description,
                          amount,
                          paymentStatus,
                          subCategoryId,
                          subCategoryName,
                          observation,
                        })
                      }
                      className="text-gray-400 hover:text-yellow-500 transition-colors duration-150 cursor-pointer"
                      title="Editar"
                    >
                      <Pencil size={18} />
                    </button>
                    <button
                      onClick={() => openDeleteModal(id)}
                      disabled={deleting}
                      className="text-gray-400 hover:text-red-500 transition-colors duration-150 cursor-pointer"
                      title="Excluir"
                    >
                      <Trash2 size={18} />
                    </button>
                  </div>
                </td>
              </tr>
            )
          )}
        </tbody>
      </table>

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
