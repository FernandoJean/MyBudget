import { useCallback, useMemo, useState } from "react";
import { Income, SortByIncomes, SortDirection } from "../../types";

export function useSortedIncomes(incomes: Income[]) {
  const [sortByIncomes, setSortByIncomes] = useState<SortByIncomes | null>(
    null
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback(
    (column: SortByIncomes) => {
      if (sortByIncomes === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
      } else {
        setSortByIncomes(column);
        setSortDirection("asc");
      }
    },
    [sortByIncomes]
  );

  function compareValues(a: any, b: any, key: SortByIncomes) {
    if (key === "date") return new Date(a).getTime() - new Date(b).getTime();
    if (typeof a === "string" && typeof b === "string")
      return a.toLowerCase().localeCompare(b.toLowerCase());
    return Number(a) - Number(b);
  }

  const sortedIncomes = useMemo(() => {
    if (!sortByIncomes) return incomes;

    const sorted = [...incomes].sort((a, b) => {
      const result = compareValues(
        a[sortByIncomes],
        b[sortByIncomes],
        sortByIncomes
      );
      return sortDirection === "asc" ? result : -result;
    });

    return sorted;
  }, [incomes, sortByIncomes, sortDirection]);

  return { sortByIncomes, sortDirection, handleSort, sortedIncomes };
}
