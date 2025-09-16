import { useMemo, useState } from "react";
import { Income, SortByIncomes, SortDirection } from "../../types";

export function useSortedIncomes(incomes: Income[]) {
  const [sortByIncomes, setSortByIncomes] = useState<SortByIncomes | null>(
    null
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortByIncomes) {
    if (sortByIncomes === column) {
      setSortDirection(sortDirection === "asc" ? "desc" : "asc");
    } else {
      setSortByIncomes(column);
      setSortDirection("asc");
    }
  }

  const sortedIncomes = useMemo(() => {
    if (!sortByIncomes) return incomes;

    const sorted = [...incomes].sort((a, b) => {
      let aValue: any = a[sortByIncomes];
      let bValue: any = b[sortByIncomes];

      if (sortByIncomes === "date") {
        aValue = new Date(aValue).getTime();
        bValue = new Date(bValue).getTime();
      } else if (sortByIncomes === "description") {
        aValue = String(aValue).toLowerCase();
        bValue = String(bValue).toLowerCase();
      } else if (sortByIncomes === "amount") {
        aValue = Number(aValue);
        bValue = Number(bValue);
      }

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [incomes, sortByIncomes, sortDirection]);

  return { sortByIncomes, sortDirection, handleSort, sortedIncomes };
}
