import { useCallback, useMemo, useState } from "react";
import { SortBySubcategories, SortDirection, Subcategory } from "../../types";

export function useSortedSubcategories(subcategories: Subcategory[]) {
  const [sortBySubcategories, setSortBySubcategories] =
    useState<SortBySubcategories | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback(
    (column: SortBySubcategories) => {
      if (sortBySubcategories === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
      } else {
        setSortBySubcategories(column);
        setSortDirection("asc");
      }
    },
    [sortBySubcategories]
  );

  function compareValues(a: any, b: any) {
    const aStr = String(a ?? "").toLowerCase();
    const bStr = String(b ?? "").toLowerCase();
    if (aStr < bStr) return -1;
    if (aStr > bStr) return 1;
    return 0;
  }

  const sortedSubcategories = useMemo(() => {
    if (!sortBySubcategories) return subcategories;

    const sorted = [...subcategories].sort((a, b) => {
      const result = compareValues(
        a[sortBySubcategories],
        b[sortBySubcategories]
      );
      return sortDirection === "asc" ? result : -result;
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
