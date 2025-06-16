import { useMemo, useState } from "react";
import { Expense, SortBy, SortDirection } from "../../types";

export function useSortedExpenses(expenses: Expense[]) {
  const [sortBy, setSortBy] = useState<SortBy | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortBy) {
    if (sortBy === column) {
      setSortDirection(sortDirection === "asc" ? "desc" : "asc");
    } else {
      setSortBy(column);
      setSortDirection("asc");
    }
  }

  const sortedExpenses = useMemo(() => {
    if (!sortBy) return expenses;

    const sorted = [...expenses].sort((a, b) => {
      let aValue: any = a[sortBy];
      let bValue: any = b[sortBy];

      if (sortBy === "date") {
        aValue = new Date(aValue).getTime();
        bValue = new Date(bValue).getTime();
      } else if (
        sortBy === "description" ||
        sortBy === "subCategoryName" ||
        sortBy === "paymentStatus"
      ) {
        aValue = String(aValue).toLowerCase();
        bValue = String(bValue).toLowerCase();
      } else if (sortBy === "amount") {
        aValue = Number(aValue);
        bValue = Number(bValue);
      }

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [expenses, sortBy, sortDirection]);

  return { sortBy, sortDirection, handleSort, sortedExpenses };
}
