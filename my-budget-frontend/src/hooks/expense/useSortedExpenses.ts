import { useMemo, useState } from "react";
import { Expense, SortByExpenses, SortDirection } from "../../types";

export function useSortedExpenses(expenses: Expense[]) {
  const [SortByExpenses, setSortByExpenses] = useState<SortByExpenses | null>(
    null
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortByExpenses) {
    if (SortByExpenses === column) {
      setSortDirection(sortDirection === "asc" ? "desc" : "asc");
    } else {
      setSortByExpenses(column);
      setSortDirection("asc");
    }
  }

  const sortedExpenses = useMemo(() => {
    if (!SortByExpenses) return expenses;

    const sorted = [...expenses].sort((a, b) => {
      let aValue: any = a[SortByExpenses];
      let bValue: any = b[SortByExpenses];

      if (SortByExpenses === "date") {
        aValue = new Date(aValue).getTime();
        bValue = new Date(bValue).getTime();
      } else if (
        SortByExpenses === "description" ||
        SortByExpenses === "subCategoryName" ||
        SortByExpenses === "paymentStatus"
      ) {
        aValue = String(aValue).toLowerCase();
        bValue = String(bValue).toLowerCase();
      } else if (SortByExpenses === "amount") {
        aValue = Number(aValue);
        bValue = Number(bValue);
      }

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [expenses, SortByExpenses, sortDirection]);

  return { SortByExpenses, sortDirection, handleSort, sortedExpenses };
}
