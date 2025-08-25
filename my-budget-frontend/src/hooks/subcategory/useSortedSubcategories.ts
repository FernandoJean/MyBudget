import { useMemo, useState } from "react";
import { SortBySubcategories, SortDirection, Subcategory } from "../../types";

export function useSortedSubcategories(subcategories: Subcategory[]) {
  const [sortBySubcategories, setSortBySubcategories] =
    useState<SortBySubcategories | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  function handleSort(column: SortBySubcategories) {
    if (sortBySubcategories === column) {
      setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
    } else {
      setSortBySubcategories(column);
      setSortDirection("asc");
    }
  }

  const sortedSubcategories = useMemo(() => {
    if (!sortBySubcategories) return subcategories;

    const sorted = [...subcategories].sort((a, b) => {
      let aValue = a[sortBySubcategories];
      let bValue = b[sortBySubcategories];

      aValue ??= "";
      bValue ??= "";

      aValue = String(aValue).toLowerCase();
      bValue = String(bValue).toLowerCase();

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });

    return sorted;
  }, [subcategories, sortBySubcategories, sortDirection]);

  return {
    sortBySubcategories,
    sortDirection,
    handleSort,
    sortedSubcategories,
  };
}
