import { ReactNode } from "react";

export type Column<T, K extends keyof T = keyof T> = {
  label: string;
  accessor: K | "actions" | "id";
  sortable?: boolean;
  render?: (row: T) => ReactNode;
};

export interface DataTableProps<
  T extends { id: string },
  K extends keyof T = keyof T,
> {
  data: T[];
  columns: Column<T, K>[];
  sortBy?: K | null;
  sortDirection?: "asc" | "desc";
  onSort?: (column: K) => void;
  emptyMessage?: string;
}
