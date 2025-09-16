import { useMemo, useState } from "react";
import { Expense, SortByExpenses, SortDirection } from "../../types";

export function useSortedExpenses(expenses: Expense[]) {
  const [sortByExpenses, setSortByExpenses] = useState<SortByExpenses | null>(
    null
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortByExpenses) {
    if (sortByExpenses === column) {
      setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
    } else {
      setSortByExpenses(column);
      setSortDirection("asc");
    }
  }

  const sortedExpenses = useMemo(() => {
    if (!sortByExpenses) return expenses;

    const sorted = [...expenses].sort((a, b) => {
      let aValue: string | number = a[sortByExpenses] as any;
      let bValue: string | number = b[sortByExpenses] as any;

      if (sortByExpenses === "date") {
        aValue = new Date(aValue).getTime();
        bValue = new Date(bValue).getTime();
      } else if (
        sortByExpenses === "description" ||
        sortByExpenses === "subcategoryName" ||
        sortByExpenses === "paymentStatus"
      ) {
        aValue = String(aValue).toLowerCase();
        bValue = String(bValue).toLowerCase();
      } else if (sortByExpenses === "amount") {
        aValue = Number(aValue);
        bValue = Number(bValue);
      }

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [expenses, sortByExpenses, sortDirection]);

  return { sortByExpenses, sortDirection, handleSort, sortedExpenses };
}
