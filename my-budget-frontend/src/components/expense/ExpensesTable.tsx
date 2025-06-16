import { ExpensesTableProps, SortBy } from "../../types";
import {
  formatDate,
  formatCurrency,
  getPaymentStatusClass,
  getPaymentStatusLabel,
} from "../../utils";
import { useSortedExpenses } from "../../hooks";
import { ContextualHelp } from "../ui/ContextualHelp";

export function ExpensesTable({ expenses }: Readonly<ExpensesTableProps>) {
  const { sortBy, sortDirection, handleSort, sortedExpenses } =
    useSortedExpenses(expenses);

  function renderSortIcon(column: SortBy) {
    const isActive = sortBy === column;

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

  if (expenses.length === 0) {
    return <p className="text-gray-500 italic">Nenhuma despesa encontrada.</p>;
  }

  return (
    <table className="min-w-full border-collapse border border-gray-300">
      <thead className="bg-gray-800">
        <tr>
          {[
            { label: "Data", column: "date" },
            { label: "Descrição", column: "description" },
            { label: "Valor (R$)", column: "amount" },
            { label: "Subcategoria", column: "subCategoryName" },
            { label: "Status", column: "paymentStatus" },
          ].map(({ label, column }) => (
            <th
              key={column}
              className="border border-gray-300 px-4 py-2 text-left text-white cursor-pointer select-none"
              onClick={() => handleSort(column as SortBy)}
            >
              <div className="flex justify-between items-center">
                <span>{label}</span>
                {renderSortIcon(column as SortBy)}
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
            observation,
          }) => (
            <tr key={id} className="hover:bg-gray-100">
              <td className="border border-gray-300 px-4 py-2">
                {formatDate(date)}
              </td>
              <td className="border border-gray-300 px-4 py-2">
                <div className="flex justify-between items-center">
                  <span>{description}</span>
                  {observation && (
                    <ContextualHelp title="Observação">
                      {observation}
                    </ContextualHelp>
                  )}
                </div>
              </td>
              <td className="border border-gray-300 px-4 py-2">
                {formatCurrency(amount)}
              </td>
              <td className="border border-gray-300 px-4 py-2">
                {subCategoryName}
              </td>
              <td
                className={`border border-gray-300 px-4 py-2 ${getPaymentStatusClass(
                  paymentStatus
                )}`}
              >
                <span className="font-semibold">
                  {getPaymentStatusLabel(paymentStatus)}
                </span>
              </td>
            </tr>
          )
        )}
      </tbody>
    </table>
  );
}
