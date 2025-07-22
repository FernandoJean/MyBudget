import { useMemo, useState } from "react";
import { Income, SortByIncomes, SortDirection } from "../../types";

export function useSortedIncomes(incomes: Income[]) {
  const [SortByIncomes, setSortByIncomes] = useState<SortByIncomes | null>(
    null
  );
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortByIncomes) {
    if (SortByIncomes === column) {
      setSortDirection(sortDirection === "asc" ? "desc" : "asc");
    } else {
      setSortByIncomes(column);
      setSortDirection("asc");
    }
  }

  const sortedIncomes = useMemo(() => {
    if (!SortByIncomes) return incomes;

    const sorted = [...incomes].sort((a, b) => {
      let aValue: any = a[SortByIncomes];
      let bValue: any = b[SortByIncomes];

      if (SortByIncomes === "date") {
        aValue = new Date(aValue).getTime();
        bValue = new Date(bValue).getTime();
      } else if (SortByIncomes === "description") {
        aValue = String(aValue).toLowerCase();
        bValue = String(bValue).toLowerCase();
      } else if (SortByIncomes === "amount") {
        aValue = Number(aValue);
        bValue = Number(bValue);
      }

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [incomes, SortByIncomes, sortDirection]);

  return { SortByIncomes, sortDirection, handleSort, sortedIncomes };
}
