import { useMemo, useState, useCallback } from "react";
import { Category, SortDirection } from "../../types";

export function useSortedCategories(categories: Category[]) {
  const [sortBy, setSortBy] = useState<keyof Category | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const handleSort = useCallback(
    (column: keyof Category) => {
      if (sortBy === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
      } else {
        setSortBy(column);
        setSortDirection("asc");
      }
    },
    [sortBy]
  );

  const sortedCategories = useMemo(() => {
    if (!sortBy) return categories;

    return [...categories].sort((a, b) => {
      const aValue = String(a[sortBy] ?? "").toLowerCase();
      const bValue = String(b[sortBy] ?? "").toLowerCase();

      if (aValue < bValue) return sortDirection === "asc" ? -1 : 1;
      if (aValue > bValue) return sortDirection === "asc" ? 1 : -1;
      return 0;
    });
  }, [categories, sortBy, sortDirection]);

  return {
    sortByCategories: sortBy,
    sortDirection,
    handleSort,
    sortedCategories,
  };
}
