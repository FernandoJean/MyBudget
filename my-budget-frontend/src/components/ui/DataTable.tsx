import { ReactNode } from "react";
import { DataTableProps } from "../../types";

export function DataTable<
  T extends { id: string },
  K extends string | keyof T = keyof T
>({
  data,
  columns,
  sortBy,
  sortDirection,
  onSort,
  emptyMessage = "Nenhum registro encontrado.",
}: Readonly<DataTableProps<T, K>>) {
  if (data.length === 0) {
    return <p className="text-gray-500 italic">{"Nenhum registro encontrado."}</p>;
  }

  function renderSortIcon(column: K) {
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

  return (
    <table className="min-w-full border-collapse border border-gray-300">
      <thead className="bg-gray-800">
        <tr>
          {columns.map(({ label, accessor, sortable }) => (
            <th
              key={String(accessor)}
              className="border border-gray-300 px-4 py-2 text-left text-white cursor-pointer select-none"
              onClick={() =>
                sortable && accessor !== "actions" && onSort?.(accessor)
              }
            >
              <div className="flex justify-between items-center">
                <span>{label}</span>
                {sortable && accessor !== "actions" && renderSortIcon(accessor)}
              </div>
            </th>
          ))}
        </tr>
      </thead>
      <tbody>
        {data.map((row) => (
          <tr key={row.id} className="hover:bg-gray-100 group">
            {columns.map(({ accessor, render }) => (
              <td
                key={String(accessor)}
                className="border border-gray-300 px-4 py-2"
              >
                {render ? render(row) : (row[accessor as keyof T] as ReactNode)}
              </td>
            ))}
          </tr>
        ))}
      </tbody>
    </table>
  );
}
