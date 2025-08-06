import { useMemo, useState } from "react";
import { Category, SortByCategories, SortDirection } from "../../types";

export function useSortedCategories(categories: Category[]) {
  const [sortByCategories, setSortByCategories] =
    useState<SortByCategories | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortByCategories) {
    if (sortByCategories === column) {
      setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
    } else {
      setSortByCategories(column);
      setSortDirection("asc");
    }
  }

  const sortedCategories = useMemo(() => {
    if (!sortByCategories) return categories;

    const sorted = [...categories].sort((a, b) => {
      let aValue = a[sortByCategories];
      let bValue = b[sortByCategories];

      if (aValue ?? aValue === null) aValue = "";
      if (bValue ?? bValue === null) bValue = "";

      aValue = String(aValue).toLowerCase();
      bValue = String(bValue).toLowerCase();

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [categories, sortByCategories, sortDirection]);

  return { sortByCategories, sortDirection, handleSort, sortedCategories };
}
