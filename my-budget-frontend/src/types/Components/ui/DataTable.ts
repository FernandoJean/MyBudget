import { ReactNode } from "react";

export type Column<T, K extends string | keyof T = keyof T> = {
  label: string;
  accessor: K | "actions";
  sortable?: boolean;
  render?: (row: T) => ReactNode;
};

export interface DataTableProps<
  T extends { id: string },
  K extends string | keyof T = keyof T
> {
  data: T[];
  columns: Column<T, K>[];
  sortBy?: K | null;
  sortDirection?: "asc" | "desc";
  onSort?: (column: K) => void;
  emptyMessage?: string;
}
