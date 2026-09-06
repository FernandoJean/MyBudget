import { useMemo, useState, useCallback } from "react";
import { Category, SortDirection } from "../../types";

export function useSortedCategories(categories: Category[] = []) {
  const [sortBy, setSortBy] = useState<keyof Category | null>(null);
  const [sortDirection, setSortDirection] = useState<SortDirection>("asc");

  const toggleSort = useCallback(
    (column: keyof Category) => {
      if (sortBy === column) {
        setSortDirection((prev) => (prev === "asc" ? "desc" : "asc"));
      } else {
        setSortBy(column);
        setSortDirection("asc");
      }
    },
    [sortBy],
  );

  const sortedCategories = useMemo(() => {
    if (!sortBy || !categories.length) return categories;

    return [...categories].sort((a, b) => {
      const aValue = a[sortBy];
      const bValue = b[sortBy];

      if (aValue === bValue) return 0;
      if (aValue === null || aValue === undefined) return 1;
      if (bValue === null || bValue === undefined) return -1;

      const comparison = String(aValue).localeCompare(String(bValue), "pt-BR", {
        numeric: true,
        sensitivity: "base",
      });

      return sortDirection === "asc" ? comparison : -comparison;
    });
  }, [categories, sortBy, sortDirection]);

  return {
    sortBy,
    sortDirection,
    toggleSort,
    sortedCategories,
  };
}
