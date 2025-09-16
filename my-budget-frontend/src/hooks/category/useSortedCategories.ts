import { useMemo, useState } from "react";
import { Category, SortByCategories, SortDirection } from "../../types";

export function useSortedCategories(categories: Category[]) {
  const [sortByCategories, setSortByCategories] =
    useState<SortByCategories | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: keyof Category) {
    if (column !== "name") return;
    const typedColumn = column;

    if (sortByCategories === typedColumn) {
      setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
    } else {
      setSortByCategories(typedColumn);
      setSortDirection("asc");
    }
  }

  const sortedCategories = useMemo(() => {
    if (!sortByCategories) return categories;

    const sorted = [...categories].sort((a, b) => {
      let aValue = a[sortByCategories];
      let bValue = b[sortByCategories];

      aValue ??= "";
      bValue ??= "";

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
