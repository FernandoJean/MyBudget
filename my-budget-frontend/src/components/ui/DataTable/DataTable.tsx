import { ReactNode } from "react";
import { ArrowDown, ArrowUp, ArrowUpDown, FolderOpen } from "lucide-react";
import { DataTableProps, Column } from "../../../types";

type TableColumn<
  T extends { id: string },
  K extends keyof T = keyof T,
> = Column<T, K> & {
  width?: string;
};

interface ExtendedDataTableProps<
  T extends { id: string },
  K extends keyof T = keyof T,
> extends Omit<DataTableProps<T, K>, "columns"> {
  columns: TableColumn<T, K>[];
}

export function DataTable<
  T extends { id: string },
  K extends keyof T = keyof T,
>({
  data,
  columns,
  sortBy,
  sortDirection,
  onSort,
  emptyMessage = "Nenhum registro encontrado.",
}: Readonly<ExtendedDataTableProps<T, K>>) {
  if (data.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center py-12 px-4 text-center rounded-xl border border-dashed border-gray-200 bg-gray-50">
        <div className="w-12 h-12 rounded-full bg-gray-100 text-gray-400 flex items-center justify-center mb-3">
          <FolderOpen size={22} />
        </div>
        <p className="text-sm font-medium text-gray-600">{emptyMessage}</p>
      </div>
    );
  }

  function renderSortIcon(column: K) {
    if (sortBy !== column) {
      return (
        <span className="inline-flex w-4 h-4 items-center justify-center shrink-0">
          <ArrowUpDown
            size={14}
            className="text-gray-400 opacity-0 group-hover/btn:opacity-100 transition-opacity"
          />
        </span>
      );
    }

    const Icon = sortDirection === "asc" ? ArrowUp : ArrowDown;

    return (
      <span className="inline-flex w-4 h-4 items-center justify-center shrink-0">
        <Icon size={14} className="text-indigo-600" />
      </span>
    );
  }

  return (
    <div className="overflow-hidden rounded-xl border border-gray-200 shadow-sm bg-white">
      <table className="w-full text-left border-collapse table-fixed">
        <thead className="bg-gray-50 border-b border-gray-200">
          <tr>
            {columns.map(({ label, accessor, sortable, width }) => (
              <th
                key={String(accessor)}
                style={width ? { width } : undefined}
                className="py-3.5 px-4 text-xs font-semibold uppercase tracking-wider text-gray-500 select-none bg-gray-50"
              >
                {sortable ? (
                  <button
                    type="button"
                    onClick={() => onSort?.(accessor as K)}
                    className="group/btn inline-flex items-center gap-1.5 text-gray-500 hover:text-gray-900 transition-colors focus:outline-none cursor-pointer"
                  >
                    <span>{label}</span>
                    {renderSortIcon(accessor as K)}
                  </button>
                ) : (
                  <span>{label}</span>
                )}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="bg-white">
          {data.map((row, rowIndex) => (
            <tr key={row.id} className="hover:bg-slate-50/60 transition-colors">
              {columns.map(({ accessor, render }) => (
                <td
                  key={String(accessor)}
                  className={`py-4 px-4 text-sm text-gray-700 align-middle ${
                    rowIndex < data.length - 1 ? "border-b border-gray-100" : ""
                  }`}
                >
                  {render
                    ? render(row)
                    : (row[accessor as keyof T] as ReactNode)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
