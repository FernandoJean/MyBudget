import { useCallback, useMemo, useState } from "react";
import { Expense, SortByExpenses, SortDirection } from "../../types";

export function useSortedExpenses(expenses: Expense[]) {
  const [sortByExpenses, setSortByExpenses] = useState<SortByExpenses | null>(
    null,
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback(
    (column: SortByExpenses) => {
      if (sortByExpenses === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
      } else {
        setSortByExpenses(column);
        setSortDirection("asc");
      }
    },
    [sortByExpenses],
  );

  function compareValues(
    a: Expense[SortByExpenses],
    b: Expense[SortByExpenses],
    key: SortByExpenses,
  ): number {
    if (key === "transactionDate" || key === "dueDate") {
      // 🎯 Limpo e direto: o TypeScript já sabe que 'a' e 'b' são válidos aqui
      const dateA = a ? new Date(a).getTime() : 0;
      const dateB = b ? new Date(b).getTime() : 0;
      return dateA - dateB;
    }

    if (typeof a === "string" && typeof b === "string") {
      return a.toLowerCase().localeCompare(b.toLowerCase());
    }

    return Number(a) - Number(b);
  }

  const sortedExpenses = useMemo(() => {
    if (!sortByExpenses) return expenses;

    const sorted = [...expenses].sort((a, b) => {
      const result = compareValues(
        a[sortByExpenses],
        b[sortByExpenses],
        sortByExpenses,
      );
      return sortDirection === "asc" ? result : -result;
    });

    return sorted;
  }, [expenses, sortByExpenses, sortDirection]);

  return { sortByExpenses, sortDirection, handleSort, sortedExpenses };
}
