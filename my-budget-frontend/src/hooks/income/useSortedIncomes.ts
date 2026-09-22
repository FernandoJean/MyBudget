import { useCallback, useMemo, useState } from "react";
import dayjs from "dayjs";
import { Income, SortByIncomes, SortDirection } from "../../types";

type SortState = {
  column: SortByIncomes | null;
  direction: SortDirection;
};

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

    if (Number.isNaN(timeA) || Number.isNaN(timeB)) return 0;

    return timeA - timeB;
  }

  if (typeof a === "string" && typeof b === "string") {
    return a.localeCompare(b, "pt-BR", { sensitivity: "base" });
  }

  return Number(a) - Number(b);
}

export function useSortedIncomes(incomes: Income[] = []) {
  const [sortState, setSortState] = useState<SortState>({
    column: null,
    direction: "asc",
  });

  const handleSort = useCallback((column: SortByIncomes) => {
    setSortState((prev) => {
      if (prev.column === column) {
        return {
          column,
          direction: prev.direction === "asc" ? "desc" : "asc",
        };
      }
      return { column, direction: "asc" };
    });
  }, []);

  const sortedIncomes = useMemo(() => {
    const { column, direction } = sortState;
    if (!column || !incomes?.length) return incomes;

    return [...incomes].sort((a, b) => {
      const result = compareValues(a[column], b[column], column);
      return direction === "asc" ? result : -result;
    });
  }, [incomes, sortState]);

  return {
    sortByIncomes: sortState.column,
    sortDirection: sortState.direction,
    handleSort,
    sortedIncomes,
  };
}
