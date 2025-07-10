import { IncomeTableProps } from "../../types";
import { formatCurrency } from "../../utils";
import { Pencil, Trash2 } from "lucide-react";

export function IncomeTable({
  incomes,
  onEdit,
  onDelete,
}: Readonly<IncomeTableProps>) {
  if (incomes.length === 0) {
    return <p className="text-gray-500 italic">Nenhuma receita encontrada.</p>;
  }

  return (
    <table className="min-w-full border-collapse border border-gray-300">
      <thead className="bg-gray-800">
        <tr>
          <th className="border border-gray-300 px-4 py-2 text-left text-white select-none">
            Descrição
          </th>
          <th className="border border-gray-300 px-4 py-2 text-left text-white select-none">
            Valor (R$)
          </th>
          <th className="border border-gray-300 px-4 py-2 text-left text-white select-none">
            Data
          </th>
          {(onEdit || onDelete) && (
            <th className="border border-gray-300 px-4 py-2 text-left text-white select-none">
              Ações
            </th>
          )}
        </tr>
      </thead>
      <tbody>
        {incomes.map((income) => (
          <tr key={income.id} className="hover:bg-gray-100 cursor-default">
            <td className="border border-gray-300 px-4 py-2">
              {income.description}
            </td>
            <td className="border border-gray-300 px-4 py-2">
              {formatCurrency(income.amount)}
            </td>
            <td className="border border-gray-300 px-4 py-2">
              {new Date(income.date).toLocaleDateString()}
            </td>
            {(onEdit || onDelete) && (
              <td className="border border-gray-300 px-4 py-2">
                <div className="flex gap-2">
                  {onEdit && (
                    <button
                      onClick={() => onEdit(income)}
                      className="text-gray-400 hover:text-yellow-500 transition-colors"
                      title="Editar"
                    >
                      <Pencil size={18} />
                    </button>
                  )}
                  {onDelete && (
                    <button
                      onClick={() => onDelete(income.id)}
                      className="text-gray-400 hover:text-red-500 transition-colors"
                      title="Excluir"
                    >
                      <Trash2 size={18} />
                    </button>
                  )}
                </div>
              </td>
            )}
          </tr>
        ))}
      </tbody>
    </table>
  );
}
