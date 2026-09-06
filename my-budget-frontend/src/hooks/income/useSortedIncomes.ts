import { useCallback, useMemo, useState } from "react";
import dayjs from "dayjs";
import { Income, SortByIncomes, SortDirection } from "../../types";

function compareValues(
  a: Income[SortByIncomes],
  b: Income[SortByIncomes],
  key: SortByIncomes,
): number {
  if (a == null && b == null) return 0;
  if (a == null) return 1;
  if (b == null) return -1;

  const keyStr = key as string;
  if (keyStr === "date" || keyStr === "transactionDate") {
    const timeA = dayjs(String(a)).valueOf();
    const timeB = dayjs(String(b)).valueOf();
    return timeA - timeB;
  }

  if (typeof a === "string" && typeof b === "string") {
    return a.localeCompare(b, "pt-BR", { sensitivity: "base" });
  }

  return Number(a) - Number(b);
}

export function useSortedIncomes(incomes: Income[]) {
  const [sortByIncomes, setSortByIncomes] = useState<SortByIncomes | null>(
    null,
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback((column: SortByIncomes) => {
    setSortByIncomes((currentColumn) => {
      if (currentColumn === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
        return currentColumn;
      }
      setSortDirection("asc");
      return column;
    });
  }, []);

  const sortedIncomes = useMemo(() => {
    if (!sortByIncomes || !incomes.length) return incomes;

    return [...incomes].sort((a, b) => {
      const result = compareValues(
        a[sortByIncomes],
        b[sortByIncomes],
        sortByIncomes,
      );
      return sortDirection === "asc" ? result : -result;
    });
  }, [incomes, sortByIncomes, sortDirection]);

  return { sortByIncomes, sortDirection, handleSort, sortedIncomes };
}
