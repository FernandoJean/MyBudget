import { useCallback, useMemo, useState } from "react";
import dayjs from "dayjs";
import { Expense, SortByExpenses, SortDirection } from "../../types";

function compareValues(
  a: Expense[SortByExpenses],
  b: Expense[SortByExpenses],
  key: SortByExpenses,
): number {
  if (a == null && b == null) return 0;
  if (a == null) return 1;
  if (b == null) return -1;

  if (key === "transactionDate" || key === "dueDate") {
    const timeA = dayjs(String(a)).valueOf();
    const timeB = dayjs(String(b)).valueOf();
    return timeA - timeB;
  }

  if (typeof a === "string" && typeof b === "string") {
    return a.localeCompare(b, "pt-BR", { sensitivity: "base" });
  }

  return Number(a) - Number(b);
}

export function useSortedExpenses(expenses: Expense[]) {
  const [sortByExpenses, setSortByExpenses] = useState<SortByExpenses | null>(
    null,
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  // Uso de atualização funcional garante dependências vazias no useCallback
  const handleSort = useCallback((column: SortByExpenses) => {
    setSortByExpenses((currentColumn) => {
      if (currentColumn === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
        return currentColumn;
      }
      setSortDirection("asc");
      return column;
    });
  }, []);

  const sortedExpenses = useMemo(() => {
    if (!sortByExpenses || !expenses.length) return expenses;

    return [...expenses].sort((a, b) => {
      const result = compareValues(
        a[sortByExpenses],
        b[sortByExpenses],
        sortByExpenses,
      );
      return sortDirection === "asc" ? result : -result;
    });
  }, [expenses, sortByExpenses, sortDirection]);

  return { sortByExpenses, sortDirection, handleSort, sortedExpenses };
}
