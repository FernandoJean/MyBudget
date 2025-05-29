import { ExpensesTableProps } from "../types";
import {
  formatDate,
  formatCurrency,
  getPaymentStatusClass,
  getPaymentStatusLabel,
} from "../utils";

export function ExpensesTable({ expenses }: Readonly<ExpensesTableProps>) {
  if (expenses.length === 0) {
    return <p className="text-gray-500 italic">Nenhuma despesa encontrada.</p>;
  }

  return (
    <table className="min-w-full border-collapse border border-gray-300">
      <thead className="bg-gray-200">
        <tr>
          <th className="border border-gray-300 px-4 py-2 text-left">Data</th>
          <th className="border border-gray-300 px-4 py-2 text-left">
            Descrição
          </th>
          <th className="border border-gray-300 px-4 py-2 text-left">
            Valor (R$)
          </th>
          <th className="border border-gray-300 px-4 py-2 text-left">Status</th>
        </tr>
      </thead>
      <tbody>
        {expenses.map(({ id, date, description, amount, paymentStatus }) => (
          <tr key={id} className="hover:bg-gray-100">
            <td className="border border-gray-300 px-4 py-2">
              {formatDate(date)}
            </td>
            <td className="border border-gray-300 px-4 py-2">{description}</td>
            <td className="border border-gray-300 px-4 py-2">
              {formatCurrency(amount)}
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
        ))}
      </tbody>
    </table>
  );
}
